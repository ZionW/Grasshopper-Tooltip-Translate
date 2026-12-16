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
public sealed class Translate:Component{
 internal static readonly IIcon Glyph=SvgIcon.FromXml("""<svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 32 32"><path fill="#104450" d="M2 3H29V24H16L8 30V24H2Z"/><path fill="#12877D" d="M4 5H27V22H14L10 25V22H4Z"/><path fill="none" stroke="#FFFFFF" stroke-width="2.3" d="M8 10H22V17H8Z M15 6V21"/><circle cx="27" cy="21" r="4" fill="#FFAE42" stroke="#104450" stroke-width="1.5"/></svg>""");
 protected override IIcon IconInternal=>Glyph;
 public Translate():base(new Nomen("Atlas Translate","中文懸停翻譯 · 放入畫布即啟用，移除即停用。","Display","Atlas",0,Rank.Important,"Atlas Translate")){}
 public Translate(IReader reader):base(reader){}
 protected override void AddInputs(InputAdder a){}
 protected override void AddOutputs(OutputAdder a){}
 protected override void Process(IDataAccess da){}
}
