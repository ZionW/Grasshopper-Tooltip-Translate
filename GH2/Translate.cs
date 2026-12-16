using Grasshopper2.Components;
using Grasshopper2.UI;
using Grasshopper2.UI.Icon;
using Grasshopper2.UI.Icon.Vector;
using GrasshopperIO;
using System.Runtime.InteropServices;
[assembly:Guid("81178D68-426E-4B88-8D22-62453F42F746")]
namespace AtlasTranslate;
public sealed class AtlasPlugin:Grasshopper2.Framework.Plugin{
 public override string Name=>"Atlas Translate";
 public override string Info=>"繁體中文電池與接點翻譯";
 public override IIcon Icon=>Translate.Glyph;
 public override void OnLoaded(){base.OnLoaded();Service.Start();}
}
[IoId("f57cd6ec-2eaa-4053-9c29-b27ae8093fd7")]
public sealed class Translate:Component,IContextMenuAware{
 internal static readonly IIcon Glyph=SvgIcon.FromXml("""
 <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 32 32">
   <path fill="#E7F3EF" stroke="#253A40" stroke-width="2" d="M5 5H23L27 9V23L23 27H5Z"/>
   <path fill="none" stroke="#187C6D" stroke-width="2.2" d="M9 11H20V19H9Z M14.5 8V23"/>
   <path fill="none" stroke="#253A40" stroke-width="2" d="M2 16H5 M27 16H30"/>
   <circle fill="#E99B39" stroke="#253A40" stroke-width="1" cx="29" cy="16" r="2"/>
 </svg>
 """);
 protected override IIcon IconInternal=>Glyph;
 public Translate():base(new Nomen("Atlas Translate","中文懸停翻譯 · 放入畫布即啟用，移除即停用。","Display","Atlas",0,Rank.Important,"Atlas Translate")){}
 internal int Language {get;private set;}
 public Translate(IReader reader):base(reader){
  if(reader.HasItem("AtlasLanguage")&&int.TryParse(reader.String("AtlasLanguage"),out int value))Language=Math.Clamp(value,0,3);
 }
 public override void Store(IWriter writer){base.Store(writer);writer.String("AtlasLanguage",Language.ToString());}
 public void AppendToMenu(Eto.Forms.ContextMenu menu){
  var group=new Eto.Forms.ButtonMenuItem{Text="語系 / Language"};
  for(int i=0;i<4;i++){
   int index=i;
   var item=new Eto.Forms.CheckMenuItem{Text=AtlasLanguage.Labels[i],Checked=i==Language};
   item.Click+=(_,_)=>Language=index;
   group.Items.Add(item);
  }
  menu.Items.Add(group);
 }
 protected override void AddInputs(InputAdder a){}
 protected override void AddOutputs(OutputAdder a){}
 protected override void Process(IDataAccess da){}
}
