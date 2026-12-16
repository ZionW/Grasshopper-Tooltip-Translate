using Grasshopper;
using Grasshopper.Kernel;
using Grasshopper.GUI;
using Grasshopper.GUI.Canvas;
using System.Drawing;
using System.Reflection;
using System.Text.Json;
namespace AtlasGH1;
public sealed class Translate: GH_Component {
 public Translate():base("Tooltip Translate","Translate","中文懸停翻譯，拖入啟用，移除停用。","Display","Translate"){}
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
 var b=new Bitmap(24,24);using var g=Graphics.FromImage(b);
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using var rear=new SolidBrush(Color.FromArgb(38,73,113));
 using var front=new SolidBrush(Color.FromArgb(15,128,117));
 g.FillPolygon(rear,new Point[]{new(8,3),new(23,3),new(23,15),new(20,15),new(20,19),new(15,15),new(8,15)});
 g.FillPolygon(front,new Point[]{new(1,7),new(17,7),new(17,19),new(8,19),new(4,23),new(4,19),new(1,19)});
 using var pen=new Pen(Color.White,1.6f);
 g.DrawLines(pen,new Point[]{new(5,13),new(13,13),new(10,10)});
 g.DrawLines(pen,new Point[]{new(13,16),new(5,16),new(8,19)});
 return b;
 }}
 public override void AddedToDocument(GH_Document doc){base.AddedToDocument(doc);Hook.Start();}
}
internal static class Hook{
 static GH_TooltipComponent source;
 static Translate Active(GH_Document doc)=>doc?.Objects.OfType<Translate>()
   .Where(t=>!t.Locked).OrderBy(t=>t.InstanceGuid).FirstOrDefault();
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
 var candidates=entries.Where(x=>string.Equals(x[0],root.Name,StringComparison.OrdinalIgnoreCase)).ToArray();
 var categoryMatches=candidates.Where(x=>string.Equals(x[2],root.Category,StringComparison.OrdinalIgnoreCase)).ToArray();
 var row=categoryMatches.FirstOrDefault(x=>string.Equals(x[3],root.SubCategory,StringComparison.OrdinalIgnoreCase))
  ?? (categoryMatches.Length==1?categoryMatches[0]:null)
  ?? (candidates.Length==1?candidates[0]:null);
 var locale=row==null?null:Locales.GetValueOrDefault(string.Join("|",row[0],row[2],row[3]));
 var summary=row==null?null:lang==0?row[5]:locale?[lang-2];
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
