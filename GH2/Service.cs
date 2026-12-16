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
 bool active=c?.Document?.Objects.Forwards.Any(o=>o is Translate)==true;
 if(active)hover??=new Hover(JsonSerializer.Deserialize<string[][]>(typeof(Service).Assembly.GetManifestResourceStream("AtlasTranslate.atlas.json")));
 hover?.Update(active);
 }catch(Exception ex){timer.Stop();hover?.Dispose();Rhino.RhinoApp.WriteLine("Atlas Translate: "+ex.Message);}
 };
 timer.Start();
 }
}
