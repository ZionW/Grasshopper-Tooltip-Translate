using Grasshopper;
using Grasshopper.Kernel;
using Grasshopper.GUI;
using Grasshopper.GUI.Canvas;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
namespace AtlasGH1;
public sealed class Translate: GH_Component {
 public Translate():base("Atlas Translate","中","中文懸停翻譯，拖入啟用，移除停用。","Display","Atlas"){}
 public override Guid ComponentGuid=>new("65da67b8-d412-4684-af71-7284fb09752a");
 protected override void RegisterInputParams(GH_InputParamManager p){}
 protected override void RegisterOutputParams(GH_OutputParamManager p){}
 protected override void SolveInstance(IGH_DataAccess da){}
 protected override Bitmap Icon{
 get{
 var b=new Bitmap(24,24);using var g=Graphics.FromImage(b);
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using var bg=new SolidBrush(Color.FromArgb(16,68,80));
 using var fg=new SolidBrush(Color.FromArgb(18,135,125));
 g.FillPolygon(bg,new Point[]{new(1,2),new(22,2),new(22,18),new(12,18),new(6,23),new(6,18),new(1,18)});
 g.FillRectangle(fg,3,4,17,12);
 using var p=new Pen(Color.White,1.7f);
 g.DrawRectangle(p,6,8,10,5);g.DrawLine(p,11,5,11,16);
 g.FillEllipse(Brushes.Orange,17,13,6,6);return b;
 }}
 public override void AddedToDocument(GH_Document doc){base.AddedToDocument(doc);Hook.Start();}
}
internal static class Hook{
 static GH_TooltipComponent source;
 static readonly System.Windows.Forms.Timer timer=new(){Interval=450};
 static T Read<T>(string name)=>JsonSerializer.Deserialize<T>(typeof(Hook).Assembly.GetManifestResourceStream("AtlasGH1."+name+".json"));
 static readonly string[][] entries=Read<string[][]>("entries");
 static readonly Dictionary<string,string> names=Read<Dictionary<string,string>>("ports");
 static Hook(){timer.Tick+=(_,_)=>Bind();}
 public static void Start(){Bind();timer.Start();}
 static void Bind(){
 var canvas=Instances.ActiveCanvas;
 var next=canvas?.GetType().GetProperty("Tooltip",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)?.GetValue(canvas) as GH_TooltipComponent;
 if(next==source)return;
 if(source!=null)source.PopulateTooltip-=Populate;
 source=next;if(source!=null)source.PopulateTooltip+=Populate;
 }
 static void Populate(object sender,GH_TooltipDisplayEventArgs e){
 try{
 var c=Instances.ActiveCanvas;
 if(c?.Document==null||!c.Document.Objects.Any(x=>x is Translate t&&!t.Locked))return;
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
 return key+" · "+detail+(input&&p.Optional?"（選填）":"");
 }
 public static void Apply(GH_Document doc,PointF point,GH_TooltipDisplayEventArgs e){
 var attr=doc.FindAttribute(point,false)??doc.FindAttributeByGrip(point,true,5);
 if(attr==null)return;
 var root=attr.GetTopLevel.DocObject;
 if(root is Translate){e.Description="翻譯已啟用。移除或停用這顆電池即可還原原生說明。";return;}
 var candidates=entries.Where(x=>x[0]==root.Name).ToArray();
 var row=candidates.FirstOrDefault(x=>x[2]==root.Category&&x[3]==root.SubCategory)??candidates.FirstOrDefault(x=>x[2]==root.Category);
 if(row==null)return;
 var lines=new List<string>{row[4]+"  ·  "+root.Name,row[5]};
 if(root is IGH_Component comp){
 if(attr.DocObject is IGH_Param port){
 bool left=comp.Params.Input.Contains(port);
 lines.Add((left?"輸入  ":"輸出  ")+Port(root.Name,port,left));
 }else foreach(bool input in new[]{true,false}){
 var ports=input?comp.Params.Input:comp.Params.Output;
 if(ports.Count==0)continue;
 lines.Add((input?"輸入":"輸出")+"  /  "+ports.Count);
 foreach(var p in ports.Take(5))lines.Add(Port(root.Name,p,input));
 if(ports.Count>5)lines.Add("其餘接點請個別懸停查看");
 }}
 if(!string.IsNullOrWhiteSpace(e.Description))lines.Add(e.Description);
 e.Description=string.Join("\n",lines);
 }
}
