using Grasshopper2.Components;
using Grasshopper2.UI;
using Grasshopper2.UI.Icon;
using Grasshopper2.UI.Icon.Vector;
using GrasshopperIO;
using System.Runtime.InteropServices;
[assembly:Guid("81178D68-426E-4B88-8D22-62453F42F746")]
namespace AtlasTranslate;
public sealed class AtlasPlugin:Grasshopper2.Framework.Plugin{
 public override string Name=>"Tooltip Translate";
 public override string Info=>"繁體中文電池與接點翻譯";
 public override IIcon Icon=>Translate.Glyph;
 public override void OnLoaded(){base.OnLoaded();Service.Start();}
}
[IoId("f57cd6ec-2eaa-4053-9c29-b27ae8093fd7")]
public sealed class Translate:Component,IContextMenuAware{
 internal static readonly IIcon Glyph=SvgIcon.FromXml("""
 <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 32 32">
   <path fill="#264971" d="M10 3H30V19H26V24L20 19H10Z"/>
   <path fill="#0F8075" stroke="#F5FBFA" stroke-width="1.2" d="M2 9H23V25H12L6 30V25H2Z"/>
   <path fill="none" stroke="#FFFFFF" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" d="M6 15H18L15 12M18 20H6L9 23"/>
 </svg>
 """);
 protected override IIcon IconInternal=>Glyph;
 public Translate():base(new Nomen("Tooltip Translate","放入畫布即啟用。開啟電池的輸入面板可直接選擇語系。","Display","Translate",0,Rank.Important,"Tooltip Translate")){}
 internal bool RightClick {get;private set;}
 static long sequence;
 internal long LastLanguageChange {get;private set;}
 internal int Language {get;private set;}
 public Translate(IReader reader):base(reader){
  RightClick=reader.HasItem("AtlasRightClick")&&reader.String("AtlasRightClick")=="1";
  if(reader.HasItem("AtlasLanguage")&&int.TryParse(reader.String("AtlasLanguage"),out int value))Language=AtlasLanguage.Restore(value);
 }
 public override void Store(IWriter writer){base.Store(writer);writer.String("AtlasRightClick",RightClick?"1":"0");writer.String("AtlasLanguage",Language.ToString());}
 public void AppendToMenu(Eto.Forms.ContextMenu menu){
  var mode=new Eto.Forms.ButtonMenuItem{Text="說明顯示方式"};
  foreach(bool right in new[]{false,true}){
   var item=new Eto.Forms.CheckMenuItem{Text=right?"右鍵查看":"懸停顯示",Checked=RightClick==right};
   item.Click+=(_,_)=>RightClick=right;
   mode.Items.Add(item);
  }
  menu.Items.Add(mode);
 }
 public override void AppendToInputPanel(Grasshopper2.UI.InputPanel.InputPanel panel){
  base.AppendToInputPanel(panel);
  panel.BeginCategory("Tooltip Translate");
  panel.AddLabel("語系 / Language",true,null);
  var selector=new Eto.Forms.DropDown{DataStore=AtlasLanguage.Labels,SelectedIndex=Array.IndexOf(AtlasLanguage.Values,Language)};
  selector.SelectedIndexChanged+=(_,_)=>{
   if(selector.SelectedIndex<0)return;
   Language=AtlasLanguage.Values[selector.SelectedIndex];
   LastLanguageChange=System.Threading.Interlocked.Increment(ref sequence);
  };
  panel.Add(selector);
 }
 protected override void AddInputs(InputAdder a){}
 protected override void AddOutputs(OutputAdder a){}
 protected override void Process(IDataAccess da){}
}
