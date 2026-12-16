using Eto.Forms;
using Grasshopper2.UI;
using System.Text.Json;
namespace AtlasTranslate;
internal static class Service{
 static UITimer timer;
 static Hover hover;
 internal static void Start(){
 if(timer!=null)return;
 timer=new UITimer{Interval=.08};
 timer.Elapsed+=(_,_)=>{
 try{
 var c=Editor.Instance?.Canvas;
 var node=c?.Document?.Objects.Forwards.OfType<Translate>().OrderByDescending(o=>o.LastLanguageChange).ThenBy(o=>o.InstanceId).FirstOrDefault();
 bool active=node!=null;
 if(active)hover??=new Hover(JsonSerializer.Deserialize<string[][]>(typeof(Service).Assembly.GetManifestResourceStream("AtlasTranslate.atlas.json")));
 if(hover!=null){hover.Language=node?.Language??0;hover.Update(active,node?.RightClick==true); }
 }catch(Exception ex){timer.Stop();hover?.Dispose();Rhino.RhinoApp.WriteLine("Tooltip Translate: "+ex.Message);}
 };
 timer.Start();
 }
}
