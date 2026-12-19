using Grasshopper;
using Grasshopper.Kernel;
using Grasshopper.GUI;
using Grasshopper.GUI.Canvas;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
namespace AtlasGH1;
public sealed class Translate: GH_Component {
 public Translate():base("翻譯蒟蒻 Tooltip Translate","蒟蒻","Rhino GH1 & GH2 電池註釋翻譯蒟蒻電池。拖入啟用，移除停用。","Display","Translate"){}
 internal int Language {get;private set;}
 protected override void AppendAdditionalComponentMenuItems(System.Windows.Forms.ToolStripDropDown menu){
  base.AppendAdditionalComponentMenuItems(menu);
  var choice=new System.Windows.Forms.ToolStripMenuItem("語系 / Language");
  for(int i=0;i<AtlasLanguage.Labels.Length;i++){
   int index=i;
   choice.DropDownItems.Add(new System.Windows.Forms.ToolStripMenuItem(AtlasLanguage.Labels[i],null,(_,_)=>{
    RecordUndoEvent("Atlas Language");Language=AtlasLanguage.Values[index];
   }){Checked=Language==AtlasLanguage.Values[i]});
  }
  menu.Items.Add(choice);

 }
 public override bool Write(GH_IO.Serialization.GH_IWriter writer){writer.SetInt32("AtlasLanguage",Language);return base.Write(writer);}
 public override bool Read(GH_IO.Serialization.GH_IReader reader){
  if(reader.ItemExists("AtlasLanguage"))Language=AtlasLanguage.Restore(reader.GetInt32("AtlasLanguage"));
  return base.Read(reader);
 }
 public override Guid ComponentGuid=>new("65da67b8-d412-4684-af71-7284fb09752a");
 protected override void RegisterInputParams(GH_InputParamManager p){}
 protected override void RegisterOutputParams(GH_OutputParamManager p){}
 protected override void SolveInstance(IGH_DataAccess da){}
 protected override Bitmap Icon{
 get{
 // 蒟蒻：與 GH2 的 32px SVG 同一張圖，縮成 24px
 var b=new Bitmap(24,24);using var g=Graphics.FromImage(b);
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 g.ScaleTransform(0.75f,0.75f);
 static System.Drawing.Drawing2D.GraphicsPath Round(float x,float y,float w,float h,float r){
  var p=new System.Drawing.Drawing2D.GraphicsPath();float d=r*2;
  p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
 }
 var outline=Color.FromArgb(74,67,82);var inkColor=Color.FromArgb(43,37,48);
 using var body=Round(3,4,26,25,6);using var face=Round(3.75f,4.75f,24.5f,20.25f,5.25f);
 using(var br=new SolidBrush(Color.FromArgb(133,125,144)))g.FillPath(br,body);
 using(var pen=new Pen(outline,1.5f))g.DrawPath(pen,body);
 using(var br=new SolidBrush(Color.FromArgb(163,155,173)))g.FillPath(br,face);
 void Dots(Color c,float r,params (float x,float y)[] at){using var br=new SolidBrush(c);foreach(var (x,y) in at)g.FillEllipse(br,x-r,y-r,r*2,r*2);}
 Dots(outline,.9f,(20,8.5f),(7,12.5f),(25,13),(8,21.5f),(24,21.5f));
 Dots(inkColor,1.8f,(11.5f,15.5f),(20.5f,15.5f));
 using(var blush=new SolidBrush(Color.FromArgb(240,154,168))){g.FillEllipse(blush,7.2f,17.9f,3.6f,2.2f);g.FillEllipse(blush,21.2f,17.9f,3.6f,2.2f);}
 using(var pen=new Pen(inkColor,1.5f){StartCap=System.Drawing.Drawing2D.LineCap.Round,EndCap=System.Drawing.Drawing2D.LineCap.Round})
  g.DrawBezier(pen,13.5f,19f,15.17f,20.67f,16.83f,20.67f,18.5f,19f);
 return b;
 }}
 public override void AddedToDocument(GH_Document doc){base.AddedToDocument(doc);Hook.Start();}
}
internal static class Hook{
 const BindingFlags Members=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static GH_TooltipComponent source,ribbonSource;
 static readonly System.Collections.Generic.Dictionary<Type,FieldInfo> RibbonFocusFields=new();
 static Translate Active(GH_Document doc)=>doc?.Objects.OfType<Translate>()
   .Where(t=>!t.Locked).OrderBy(t=>t.InstanceGuid).FirstOrDefault();
 static readonly System.Windows.Forms.Timer timer=new(){Interval=120};
 static T Read<T>(string name)=>JsonSerializer.Deserialize<T>(typeof(Hook).Assembly.GetManifestResourceStream("AtlasGH1."+name+".json"));
 static readonly string[][] entries=Read<string[][]>("entries");
 static readonly Dictionary<string,string> names=Read<Dictionary<string,string>>("ports");
 static Hook(){
  timer.Tick+=(_,_)=>{
   try{Bind();}
   catch(Exception ex){RestoreRhinoTooltip();System.Diagnostics.Debug.WriteLine(ex);}
  };
  Rhino.RhinoApp.Closing+=(_,_)=>{timer.Stop();RestoreRhinoTooltip();};
 }
 public static void Start(){Bind();timer.Start();}
 static void Bind(){
 var canvas=Instances.ActiveCanvas;
 var next=canvas?.GetType().GetProperty("Tooltip",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)?.GetValue(canvas) as GH_TooltipComponent;
 if(next!=source){
  if(source!=null)source.PopulateTooltip-=Populate;
  source=next;
  if(source!=null)source.PopulateTooltip+=Populate;
 }
 var ribbon=Instances.DocumentEditor==null?null:typeof(GH_DocumentEditor).GetProperty("Ribbon",Members)?.GetValue(Instances.DocumentEditor);
 var nextRibbon=ribbon?.GetType().GetProperty("GH_Tooltip",Members)?.GetValue(ribbon) as GH_TooltipComponent;
 RefreshFlyoutsAndRhino(ribbon as System.Windows.Forms.Control);
 if(nextRibbon==ribbonSource)return;
 if(ribbonSource!=null)ribbonSource.PopulateTooltip-=PopulateRibbon;
 ribbonSource=nextRibbon;
 if(ribbonSource!=null)ribbonSource.PopulateTooltip+=PopulateRibbon;
 }
 static bool restoreRhinoTooltip;
 static readonly Dictionary<System.Windows.Forms.Control,(System.Windows.Forms.ToolTip Tip,string Original)> FlyoutTips=new();
 static void RestoreRhinoTooltip(){
  if(!restoreRhinoTooltip)return;
  restoreRhinoTooltip=false;
  Rhino.ApplicationSettings.CursorTooltipSettings.TooltipsEnabled=true;
 }
 static bool PointerInside(System.Windows.Forms.Control control){
  return control!=null&&control.Visible&&control.ClientRectangle.Contains(
   control.PointToClient(System.Windows.Forms.Cursor.Position));
 }
 static IEnumerable<System.Windows.Forms.Control> Descendants(System.Windows.Forms.Control root){
  foreach(System.Windows.Forms.Control child in root.Controls){
   yield return child;
   foreach(var nested in Descendants(child))yield return nested;
  }
 }
 static void RefreshFlyoutsAndRhino(System.Windows.Forms.Control ribbon){
  var active=Active(Instances.ActiveCanvas?.Document);
  bool suppress=active!=null&&PointerInside(ribbon);
  foreach(var control in FlyoutTips.Keys.ToArray()){
   if(control.IsDisposed){FlyoutTips.Remove(control);continue;}
   if(active!=null&&control.Visible)continue;
   var state=FlyoutTips[control];
   state.Tip.SetToolTip(control,state.Original);
   FlyoutTips.Remove(control);
  }
  if(active!=null){
   foreach(var dialog in System.Windows.Forms.Application.OpenForms.OfType<Grasshopper.GUI.Ribbon.GH_RibbonDropdown>().ToArray()){
    if(!dialog.Visible)continue;
    suppress|=PointerInside(dialog);
    var tip=dialog.GetType().GetProperty("FlyoutTooltip",Members)?.GetValue(dialog) as System.Windows.Forms.ToolTip;
    if(tip==null)continue;
    foreach(var label in Descendants(dialog).OfType<Grasshopper.GUI.GH_Label>()){
     var proxy=label.Tag as IGH_ObjectProxy;
     var row=FindRow(proxy?.Desc?.Name??label.Text.Trim(),proxy?.Desc?.Category,proxy?.Desc?.SubCategory,proxy?.Desc?.Description);
     var summary=Summary(row,active.Language);
     if(string.IsNullOrWhiteSpace(summary))continue;
     var title=active.Language==0?row[4]+" · "+row[0]:row[0];
     var translated=title+Environment.NewLine+summary;
     var existing=tip.GetToolTip(label);
     if(existing==translated)continue;
     if(!FlyoutTips.ContainsKey(label))FlyoutTips[label]=(tip,existing);
     tip.SetToolTip(label,translated);
    }
   }
  }
  if(suppress){
   if(Rhino.ApplicationSettings.CursorTooltipSettings.TooltipsEnabled){
    Rhino.ApplicationSettings.CursorTooltipSettings.TooltipsEnabled=false;
    restoreRhinoTooltip=true;
   }
  }else RestoreRhinoTooltip();
 }
 static void PopulateRibbon(object sender,GH_TooltipDisplayEventArgs e){
  try{
   var config=Active(Instances.ActiveCanvas?.Document);
   var ribbon=Instances.DocumentEditor==null?null:typeof(GH_DocumentEditor).GetProperty("Ribbon",Members)?.GetValue(Instances.DocumentEditor);
   if(config==null||ribbon==null)return;
   var type=ribbon.GetType();
   if(!RibbonFocusFields.TryGetValue(type,out var focus)){
    focus=type.GetField("m_focus_item",Members);
    RibbonFocusFields[type]=focus;
   }
   var item=focus?.GetValue(ribbon) as Grasshopper.GUI.Ribbon.GH_RibbonItem;
   var description=item?.Proxy?.Desc;
   var row=FindRow(description?.Name??e.Title,description?.Category,description?.SubCategory,description?.Description??e.Description);
   if(row==null)return;
   var summary=Summary(row,config.Language);
   if(string.IsNullOrWhiteSpace(summary))return;
   if(config.Language==0)e.Title=row[4]+" · "+row[0];
   e.Description=summary+(string.IsNullOrWhiteSpace(e.Description)?"":"\n\n"+e.Description);
  }catch(Exception ex){System.Diagnostics.Debug.WriteLine(ex);}
 }
 static void Populate(object sender,GH_TooltipDisplayEventArgs e){
 try{
 var c=Instances.ActiveCanvas;
 if(Active(c?.Document)==null)return;
 Apply(c.Document,c.CursorCanvasPosition,e);
 }catch(Exception ex){System.Diagnostics.Debug.WriteLine(ex);}
 }
 static string Port(string component,IGH_Param p,bool input){
 string key=p.Name;var zh=names.GetValueOrDefault(key,key);
 string detail=(component,key) switch{
 ("Area","Geometry")=>"接入封閉平面曲線、曲面或實體",
 ("Area","Area")=>"模型單位平方的面積值",
 ("Area","Centroid")=>"形體的面積重心位置",
 ("Divide Curve","Count")=>"要分成的段數",
 ("Divide Curve","Curve")=>"接入待等分的曲線",
 ("Divide Curve","Kinks")=>"是否在折點分開處理",
 ("Divide Curve","Points")=>"曲線上的等分點",
 ("Divide Curve","Tangents")=>"各分點的切線方向",
 ("Divide Curve","Parameters")=>"各分點對應的曲線參數 t",
 ("Move","Motion")=>"向量方向與長度決定位移",
 ("Move","Geometry")=>input?"要移動的物件":"移動後的物件",
 ("Series","Count")=>"數列要產生幾項",
 ("Series","Step")=>"相鄰兩項的差值",
 ("Series","Start")=>"數列的第一個值",
 _=>(input?"接入":"取得")+(p.Access==GH_ParamAccess.list?"一組":p.Access==GH_ParamAccess.tree?"資料樹形式的":"")+zh};
 return key+(zh==key?"":" / "+zh)+" · "+detail+(input&&p.Optional?"（選填）":"");
 }
 static readonly Dictionary<string,string[]> Locales=Read<Dictionary<string,string[]>>("locales");
 static bool Same(string left,string right)=>
  string.Equals(left?.Trim(),right?.Trim(),StringComparison.OrdinalIgnoreCase);

 static string[] FindRow(string name,string category,string section,string description){
  name=name?.Trim();
  if(Same(category,"Vector")&&Same(section,"Point")&&Same(name,"Deconstruct Point"))name="Deconstruct";
  if(Same(category,"Surface")&&Same(section,"Util")&&Same(name,"Join Brep"))name="Brep Join";
  var matches=entries.Where(x=>Same(x[0],name)).ToArray();
  var categories=matches.Where(x=>Same(x[2],category)).ToArray();
  var exact=categories.Where(x=>Same(x[3],section)).ToArray();
  if(exact.Length==2&&Same(name,"Fillet")&&Same(category,"Curve")&&
     description?.Contains("corner",StringComparison.OrdinalIgnoreCase)==true)return exact[1];
  if(exact.Length>0)return exact[0];
  if(categories.Length==1)return categories[0];
  if(matches.Length==1)return matches[0];
  var nicknames=entries.Where(x=>Same(x[1],name)&&Same(x[2],category)&&Same(x[3],section)).Take(2).ToArray();
  return nicknames.Length==1?nicknames[0]:null;
 }
 static string Summary(string[] row,int lang)=>row==null?null:lang==0?row[5]:
  (Locales.GetValueOrDefault(string.Join("|",row[0],row[2],row[3],row[4]))
   ??Locales.GetValueOrDefault(string.Join("|",row[0],row[2],row[3])))?[lang-2];
 public static void Apply(GH_Document doc,PointF point,GH_TooltipDisplayEventArgs e){
 var description=Describe(doc,point,e.Description);
 if(description!=null)e.Description=description;
 }
 static string Describe(GH_Document doc,PointF point,string original){
 int lang=Active(doc)?.Language??0;
 var attr=doc.FindAttribute(point,false)??doc.FindAttributeByGrip(point,true,5);
 if(attr==null)return null;
 var root=attr.GetTopLevel.DocObject;
 if(root is Translate)return "右鍵點這顆電池可切換語系。";
 var row=FindRow(root.Name,root.Category,root.SubCategory,root.Description);
 var summary=Summary(row,lang);
 var lines=new List<string>{lang==0&&row!=null?row[4]+"  ·  "+root.Name:AtlasLanguage.Port(root.Name,lang)};
 if(row==null&&lang!=1){
  lines.Add(lang switch{2=>"図鑑未収録 · Grasshopper の説明",3=>"도감 미수록 · Grasshopper 설명",_=>"圖鑑未收錄 · 以下保留 Grasshopper 原文"});
 }
 if(!string.IsNullOrWhiteSpace(summary))lines.Add(summary);
 string Format(IGH_Param port,bool input)=>lang==0?Port(root.Name,port,input):AtlasLanguage.Port(port.Name,lang)+"  ·  "+port.TypeName+(port.Optional?(lang==2?"（任意）":" (선택)"):"");
 if(root is IGH_Component comp){
 if(attr.DocObject is IGH_Param port){
 bool left=comp.Params.Input.Contains(port);
 lines.Add(AtlasLanguage.Input(lang,left)+"  "+Format(port,left));
 }else foreach(bool input in new[]{true,false}){
 var ports=input?comp.Params.Input:comp.Params.Output;
 if(ports.Count==0)continue;
 lines.Add(AtlasLanguage.Input(lang,input)+"  /  "+ports.Count);
 foreach(var p in ports.Take(5))lines.Add(Format(p,input));
 if(ports.Count>5)lines.Add(AtlasLanguage.More(lang));
 }}
 if(!string.IsNullOrWhiteSpace(original))lines.Add(original);
 return string.Join("\n",lines);
 }
}
