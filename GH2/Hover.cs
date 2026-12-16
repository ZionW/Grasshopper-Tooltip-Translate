using Eto.Forms;
using System.Text.Json;
using Eto.Drawing;
using Grasshopper2.UI;
using Grasshopper2.UI.Flex;
using Canvas=Grasshopper2.UI.Canvas.Canvas;
namespace AtlasTranslate;
internal sealed class Hover : IDisposable {
 readonly string[][] rows;
 int language;
 internal int Language{
  get=>language;
  set{if(language!=value){language=value;Hide();}}
 }
 static readonly Dictionary<string,JsonElement[]> Locales=AtlasLanguage.Read<Dictionary<string,JsonElement[]>>("locales");
 Canvas canvas;
 string displayed;
 readonly Form tip;
 PointF anchor;
 bool pending, rightClick, pinned;
 PointF? rightDown;
 long since;
 public Hover(string[][] rows){
 this.rows=rows;
 tip=new Form{WindowStyle=WindowStyle.None,ShowActivated=false,ShowInTaskbar=false,Resizable=false,Padding=0};
 }
 void Hide(){pending=false;pinned=false;if(tip.Visible)tip.Visible=false;}
 void Leave(object s,EventArgs e){if(!tip.Visible)Hide();}
 void Down(object s,MouseEventArgs e){
  Hide();
  rightDown=rightClick&&e.Buttons==MouseButtons.Alternate?Mouse.Position:null;
 }
 void Up(object s,MouseEventArgs e){
  if(rightDown is not PointF start)return;
  rightDown=null;
  var point=Mouse.Position;
  if(Math.Abs(point.X-start.X)>5||Math.Abs(point.Y-start.Y)>5)return;
  anchor=point;since=Environment.TickCount64-350;pending=true;pinned=true;
 }
 void Move(object s,MouseEventArgs e){
 if(rightClick||pinned)return;
 if(e.Buttons!=MouseButtons.None){Hide();return;}
 var p=Mouse.Position;
 if(tip.Visible){
  var bounds=tip.Bounds;
  var currentDistance=DistanceTo(bounds,p);
  if(currentDistance<=Math.Max(12,DistanceTo(bounds,anchor)-2))return;
 }
 if((pending||tip.Visible)&&Math.Abs(p.X-anchor.X)<4&&Math.Abs(p.Y-anchor.Y)<4)return;
 Hide();anchor=p;since=Environment.TickCount64;pending=true;
 }
 static float DistanceTo(Rectangle rect,PointF p){
  float x=Math.Max(0,Math.Max(rect.Left-p.X,p.X-rect.Right));
  float y=Math.Max(0,Math.Max(rect.Top-p.Y,p.Y-rect.Bottom));
  return MathF.Sqrt(x*x+y*y);
 }
 public string Lookup(PointF p){
 var c=Editor.Instance.Canvas;
 var r=c.ResolvePick(p,true,true,false,false,true);
 var list=c.Document.Objects;
 bool input=r.InletUnderPick!=Guid.Empty;
 var pin=input?r.InletUnderPick:r.OutletUnderPick;
 var obj=pin!=Guid.Empty?list.FindParameter(pin):list.Find(r.ObjectUnderPick);
 if(obj==null)return null;
 var root=obj.FoundingObject??obj;
 if(root is Translate && Language>=2)return Language==2?"Tooltip Translate · 翻訳を有効にしています":"Tooltip Translate · 번역 사용 중";
 if(root is Translate)return "中文翻譯已啟用  ·  Tooltip Translate\n停在電池上查看用途與輸入、輸出。停在接點上查看細節。移除本電池可停用翻譯。";
 var name=root.Nomen.Name.ToString();
 var matches=rows.Where(x=>x[1].Equals(name,StringComparison.OrdinalIgnoreCase)).ToArray();
 var row=matches.Length==1?matches[0]:matches.FirstOrDefault(x=>x[3]==root.Nomen.Chapter.ToString()&&x[4]==root.Nomen.Section.ToString());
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
 public void Update(bool enabled,bool useRightClick){
 if(rightClick!=useRightClick){Hide();rightDown=null;rightClick=useRightClick;}
 var c=Editor.Instance?.Canvas;
 if(!enabled)c=null;
 if(c!=canvas){
 if(canvas!=null){canvas.MouseMove-=Move;canvas.MouseLeave-=Leave;canvas.MouseDown-=Down;canvas.MouseUp-=Up;}
 Hide();canvas=c;
 if(c!=null){c.MouseMove+=Move;c.MouseLeave+=Leave;c.MouseDown+=Down;c.MouseUp+=Up;}
 }
 if(!enabled||c?.Document==null||!c.Visible||c.ViewportDragging||!Editor.Instance.Visible){Hide();return;}
 if(tip.Visible&&!pending){
  var mouse=Mouse.Position;
  var rect=tip.Bounds;
  // Keep the pointer corridor between the canvas target and the explanation open.
  if(!pinned&&(mouse.X<Math.Min(anchor.X-10,rect.Left-10)||mouse.X>Math.Max(anchor.X+10,rect.Right+10)
   ||mouse.Y<Math.Min(anchor.Y-10,rect.Top-10)||mouse.Y>Math.Max(anchor.Y+10,rect.Bottom+10)))Hide();
  if(tip.Visible&&Grasshopper2.UI.Tooltip.Frame.Visible)Grasshopper2.UI.Tooltip.Frame.Hide();
  return;
 }
 if(!pending)return;
 if(Environment.TickCount64-since<350)return;
 var p=c.PointFromScreen(anchor);
 if((p.X<0||p.Y<0||p.X>=c.Width||p.Y>=c.Height)){Hide();return;}
 var msg=Lookup(c.Map(p,CoordinateSystem.Control,CoordinateSystem.Content));
 if(msg==null){Hide();return;}
 pending=false;
 if(Grasshopper2.UI.Tooltip.Frame.Visible)Grasshopper2.UI.Tooltip.Frame.Hide();
 if(tip.Visible&&displayed==msg)return;
 displayed=msg;
 var area=Screen.FromPoint(anchor).WorkingArea;
 int width=Math.Min(432,(int)area.Width-24);
 var content=new StackLayout{Orientation=Orientation.Vertical,HorizontalContentAlignment=HorizontalAlignment.Stretch,Padding=12,Spacing=4,BackgroundColor=Color.FromArgb(247,250,252)};
 var lines=msg.Split('\n');
 for(int i=0;i<lines.Length;i++){
  var line=lines[i];
  bool input=line.StartsWith("< "),output=line.StartsWith(" >");
  bool heading=input||output;
  bool outputName=line.StartsWith("[out]",StringComparison.Ordinal);
  var color=i==0?Color.FromArgb(19,36,54):input?Color.FromArgb(0,95,90):output?Color.FromArgb(126,67,23):Color.FromArgb(42,55,67);
  var text=new Label{Text=heading?line[2..]:outputName?line[5..]:line.TrimStart(),Wrap=WrapMode.Word,
   Width=width-34,TextColor=color,Font=i==0?SystemFonts.Bold(17):heading||outputName?SystemFonts.Bold(13):SystemFonts.Default(13)};
  if(heading)content.Items.Add(new Panel{Padding=new Padding(8,5),BackgroundColor=input?Color.FromArgb(219,244,239):Color.FromArgb(255,236,216),Content=text});
  else content.Items.Add(text);
 }
 int h=Math.Min((int)area.Height-22,(int)Math.Ceiling(content.GetPreferredSize(new SizeF(width,-1)).Height)+44);
 var scroll=new Scrollable{Border=BorderType.None,Content=content,ExpandContentWidth=true};
 var close=new Button{Text="×",ToolTip="關閉說明",Width=28,Height=26,Font=SystemFonts.Bold(16)};
 close.Click+=(_,_)=>Hide();
 var layout=new DynamicLayout();
 layout.AddRow(null,close);
 layout.Add(scroll,true,true);
 tip.Content=layout;
 tip.ClientSize=new Size(width,h);
 int x=(int)anchor.X+18,y=(int)anchor.Y+22;
 if(x+width>area.Right)x=(int)anchor.X-width-18;
 if(y+h>area.Bottom)y=Math.Max((int)area.Top,(int)area.Bottom-h-6);
 tip.Location=new Point(Math.Max(x,(int)area.Left),Math.Max(y,(int)area.Top));
 if(!tip.Visible){tip.Owner=Editor.Instance;tip.Show();}
 }
 public void Dispose(){
 if(canvas!=null){canvas.MouseMove-=Move;canvas.MouseLeave-=Leave;canvas.MouseDown-=Down;canvas.MouseUp-=Up;}
 tip.Dispose();
 }
}
