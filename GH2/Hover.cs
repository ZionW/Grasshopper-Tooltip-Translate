using System.Reflection;
using Grasshopper2.UI.TabbedPanel;
using Eto.Forms;
using System.Text.Json;
using Eto.Drawing;
using Grasshopper2.UI;
using Grasshopper2.UI.Flex;
using Canvas=Grasshopper2.UI.Canvas.Canvas;
namespace AtlasTranslate;
internal sealed class Hover : IDisposable {
 readonly string[][] rows;
 internal int Language{get;set;}
 static readonly Dictionary<string,JsonElement[]> Locales=AtlasLanguage.Read<Dictionary<string,JsonElement[]>>("locales");
 Canvas canvas;
 bool rightClick;
 PointF? rightDown;

 public Hover(string[][] rows){this.rows=rows;}

 void Down(object sender,MouseEventArgs e){
  rightDown=rightClick&&e.Buttons==MouseButtons.Alternate?Mouse.Position:null;
 }

 void Up(object sender,MouseEventArgs e){
  if(rightDown is not PointF start)return;
  rightDown=null;
  var point=Mouse.Position;
  if(Math.Abs(point.X-start.X)>5||Math.Abs(point.Y-start.Y)>5)return;
  var local=canvas.PointFromScreen(point);
  ShowCanvasTooltip(canvas.Map(local,CoordinateSystem.Control,CoordinateSystem.Content));
 }

 string Lookup(PointF p,out Grasshopper2.UI.Icon.IIcon icon){
 icon=null;
 var c=Editor.Instance.Canvas;
 var r=c.ResolvePick(p,true,true,false,false,true);
 var list=c.Document.Objects;
 bool input=r.InletUnderPick!=Guid.Empty;
 var pin=input?r.InletUnderPick:r.OutletUnderPick;
 var obj=pin!=Guid.Empty?list.FindParameter(pin):list.Find(r.ObjectUnderPick);
 if(obj==null)return null;
 var root=obj.FoundingObject??obj;
 icon=root.Icon;
 if(root is Translate && Language>=2)return Language==2?"Tooltip Translate · 翻訳を有効にしています":"Tooltip Translate · 번역 사용 중";
 if(root is Translate)return "中文翻譯已啟用  ·  Tooltip Translate\n停在電池上查看用途與輸入、輸出。停在接點上查看細節。移除本電池可停用翻譯。";
 var name=root.Nomen.Name.ToString();
 var row=FindRow(name,root.Nomen.Chapter.ToString(),root.Nomen.Section.ToString());
 if(row==null)return null;
 var loc=Locales.GetValueOrDefault(row[0]);
 string head=(Language>=2?loc?[2][Language-2].GetString()??name:row[2])+"   ·   "+name;
 string Port(Grasshopper2.Doc.IDocumentObject port,bool left,bool full){
 string side=left?"輸入":"輸出";
 string key=port.Nomen.Name.ToString();
 if(Language>=2)return (left?"  ":"[out]")+AtlasLanguage.Port(key,Language)+(full?"\n"+port.Nomen.Info:"");
 var lines=row[5].Split("\n\n").FirstOrDefault(x=>x.StartsWith(side+"  /"))?.Split('\n').Skip(1);
 string line=lines?.FirstOrDefault(x=>x.StartsWith(key+"  ",StringComparison.OrdinalIgnoreCase))??key;
 string desc=Detail.Describe(name,key,left,port.Nomen.Info?.ToString()??"");
 if(desc.Length==0||!desc.Any(ch=>ch>0x3400&&ch<0x9fff)){
 var fields=line.Split("  ·  ");
 var label=fields[0].Split("  ").Last().Trim();
 string spec=fields.Length>1?fields[1]:"";
 string usage=left?(spec.Contains("清單")?"接入一組":spec.Contains("資料樹")?"依分支接入":spec.Contains("單項")?"逐項傳入":"接入"):(spec.Contains("清單")?"傳回一組":spec.Contains("資料樹")?"按分支輸出":"傳回");
 desc=usage+label+(left?"，供「"+row[2]+"」使用。":"，可接到下一顆電池。")+(full&&desc.Length>0?"\n"+desc:"");
 }
 var fieldsForDisplay=line.Split("  ·  ",2);
 return (left?"  ":"[out]")+fieldsForDisplay[0]
  +(fieldsForDisplay.Length>1?"\n  "+fieldsForDisplay[1]:"")
  +(desc.Length>0?"\n  "+desc:"");
 }
 if(obj!=root){
 bool left=pin!=Guid.Empty?input:root.Connectivity.Inputs.Contains(obj.InstanceId);
 return head+"\n"+(left?"< ":" >")+AtlasLanguage.Input(Language,left)+"\n"+Port(obj,left,true);
 }
 string body=row[5].Split("\n\n")[0];
 if(Language>=2){
 body=loc?[1][Language-2].GetString();
 if(string.IsNullOrWhiteSpace(body))body=Language==2?"この項目の翻訳はありません。":"이 항목의 번역은 없습니다.";
 }
 var parts=new List<string>{head};
 if(!string.IsNullOrWhiteSpace(body))parts.Add(body);
 foreach(bool left in new[]{true,false}){
 var ids=(left?root.Connectivity.Inputs:root.Connectivity.Outputs).ToArray();
 if(ids.Length==0)continue;
 parts.Add((left?"< ":" >")+AtlasLanguage.Input(Language,left)+"   /   "+ids.Length);
 foreach(var id in ids){
 var port=list.FindParameter(id);
 if(port!=null)parts.Add(Port(port,left,false));
 }

 }
 return string.Join("\n",parts);
 }
 const BindingFlags PrivateInstance=BindingFlags.Instance|BindingFlags.NonPublic;
 static readonly FieldInfo RibbonDropdown=typeof(Grasshopper2.UI.TabbedPanel.TabControl).GetField("_dropdown",PrivateInstance);
 static readonly MethodInfo RibbonHit=typeof(Grasshopper2.UI.TabbedPanel.TabControl).GetMethod("ObjectUnderPoint",PrivateInstance);
 static readonly Type DropdownContentType=typeof(TabPanel).Assembly.GetType("Grasshopper2.UI.TabbedPanel.DropDownContent");
 static readonly MethodInfo DropdownHit=DropdownContentType?.GetMethod("ItemUnderPoint",PrivateInstance);
 static readonly PropertyInfo DropdownItem=DropdownHit?.ReturnType.GetProperty("Item");

 sealed class DwellBinding{
  FlexControl control;
  EventHandler<MouseDwellEventArgs> original,translated;

  public void Bind(FlexControl next,Func<FlexControl,MouseDwellEventArgs,bool> show){
   if(next==control)return;
   if(control!=null){
    control.MouseDwell-=translated;
    control.MouseDwell+=original;
   }
   control=null;
   var method=next?.GetType().GetMethod("MouseDwellHandler",PrivateInstance);
   if(method==null)return;
   var fallback=(EventHandler<MouseDwellEventArgs>)method.CreateDelegate(typeof(EventHandler<MouseDwellEventArgs>),next);
   original=fallback;
   translated=(sender,e)=>{if(!show(next,e))fallback(sender,e);};
   next.MouseDwell-=original;
   next.MouseDwell+=translated;
   control=next;
  }
 }

 readonly DwellBinding canvasDwell=new(),ribbonDwell=new(),dropdownDwell=new();

 static bool ShowNative(Grasshopper2.UI.Icon.IIcon icon,string text){
  if(string.IsNullOrWhiteSpace(text))return false;
  var parts=text.Split('\n',2);
  var body=parts.Length==2?parts[1].Replace("< ","").Replace(" >","").Replace("[out]",""):"";
  Grasshopper2.UI.Tooltip.Frame.Show(icon,parts[0],body,false,false);
  return true;
 }

 bool ShowCanvasTooltip(PointF point){
  var text=Lookup(point,out var icon);
  return ShowNative(icon,text);
 }

 bool ShowRibbonTooltip(CompositionItem item)=>
  item!=null&&ShowNative(item.Icon,RibbonDescription(item));

 static bool Same(string left,string right)=>
  string.Equals(left?.Trim(),right?.Trim(),StringComparison.OrdinalIgnoreCase);

 string[] FindRow(string name,string chapter,string section,Guid id=default){
  if(id!=Guid.Empty){
   var identified=rows.FirstOrDefault(x=>Guid.TryParse(x[0],out var rowId)&&rowId==id);
   if(identified!=null)return identified;
  }
  var matches=rows.Where(x=>Same(x[1],name)).ToArray();
  var chapterMatches=matches.Where(x=>Same(x[3],chapter)).ToArray();
  return chapterMatches.FirstOrDefault(x=>Same(x[4],section))
   ??(chapterMatches.Length==1?chapterMatches[0]:null)
   ??(matches.Length==1?matches[0]:null);
 }

 string RibbonDescription(CompositionItem item){
  string name=item.Nomen.Name.ToString();
  var row=FindRow(name,item.Nomen.Chapter.ToString(),item.Nomen.Section.ToString(),item.Id);
  if(row==null)return null;
  var locale=Locales.GetValueOrDefault(row[0]);
  string title=Language==0?row[2]:locale?[2][Language-2].GetString();
  string summary=Language==0?row[5].Split("\n\n")[0]:locale?[1][Language-2].GetString();
  if(string.IsNullOrWhiteSpace(summary))return null;
  return (string.IsNullOrWhiteSpace(title)?name:title+" · "+name)+"\n"+summary;
 }
 public void Update(bool enabled,bool useRightClick){
  rightClick=useRightClick;
  var editor=Editor.Instance;
  var current=editor?.Canvas;
  bool active=enabled&&editor.Visible&&current?.Document!=null&&current.Visible&&!current.ViewportDragging;
  var next=active?current:null;
  if(next!=canvas){
   if(canvas!=null){canvas.MouseDown-=Down;canvas.MouseUp-=Up;}
   rightDown=null;
   canvas=next;
   if(canvas!=null){canvas.MouseDown+=Down;canvas.MouseUp+=Up;}
  }
  canvasDwell.Bind(canvas,(_,e)=>!rightClick&&ShowCanvasTooltip(e.ContentPoint));

  var tabs=active?editor.Tabs:null;
  ribbonDwell.Bind(RibbonHit==null?null:tabs,(control,e)=>
   ShowRibbonTooltip((RibbonHit.Invoke(control,new object[]{e.ContentPoint}) as TabItem)?.Content));

  var popup=tabs==null?null:RibbonDropdown?.GetValue(tabs) as Form;
  var dropdown=popup?.Visible==true?popup.Content as FlexControl:null;
  dropdownDwell.Bind(DropdownItem!=null&&DropdownContentType?.IsInstanceOfType(dropdown)==true?dropdown:null,
   (control,e)=>{
    var hit=DropdownHit.Invoke(control,new object[]{e.ControlPoint});
    return hit!=null&&ShowRibbonTooltip(DropdownItem.GetValue(hit) as CompositionItem);
   });
 }

 public void Dispose(){
  Update(false,false);
 }
}
