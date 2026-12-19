using Grasshopper2.Components;
using Grasshopper2.UI;
using Grasshopper2.UI.Icon;
using Grasshopper2.UI.Icon.Vector;
using GrasshopperIO;
using System.Runtime.InteropServices;
[assembly:Guid("81178D68-426E-4B88-8D22-62453F42F746")]
namespace AtlasTranslate;
public sealed class AtlasPlugin:Grasshopper2.Framework.Plugin{
 public override string Name=>"翻譯蒟蒻 Tooltip Translate";
 public override string Info=>"Rhino GH1 & GH2 電池註釋翻譯蒟蒻電池";
 public override IIcon Icon=>Translate.Glyph;
 public override void OnLoaded(){base.OnLoaded();Service.Start();}
}
[IoId("f57cd6ec-2eaa-4053-9c29-b27ae8093fd7")]
public sealed class Translate:Component,IContextMenuAware{
 internal static readonly IIcon Glyph=SvgIcon.FromXml("""
 <svg xmlns="http://www.w3.org/2000/svg" width="32" height="32" viewBox="0 0 32 32">
   <path fill="#857D90" stroke="#4A4352" stroke-width="1.5" d="M9 4H23C26.31 4 29 6.69 29 10V23C29 26.31 26.31 29 23 29H9C5.69 29 3 26.31 3 23V10C3 6.69 5.69 4 9 4Z"/>
   <path fill="#A39BAD" d="M9 4.75H23C25.9 4.75 28.25 7.1 28.25 10V19.75C28.25 22.65 25.9 25 23 25H9C6.1 25 3.75 22.65 3.75 19.75V10C3.75 7.1 6.1 4.75 9 4.75Z"/>
   <g fill="#4A4352"><circle cx="20" cy="8.5" r=".9"/><circle cx="7" cy="12.5" r=".9"/><circle cx="25" cy="13" r=".9"/><circle cx="8" cy="21.5" r=".9"/><circle cx="24" cy="21.5" r=".9"/></g>
   <circle fill="#2B2530" cx="11.5" cy="15.5" r="1.8"/><circle fill="#2B2530" cx="20.5" cy="15.5" r="1.8"/>
   <ellipse fill="#F09AA8" cx="9" cy="19" rx="1.8" ry="1.1"/><ellipse fill="#F09AA8" cx="23" cy="19" rx="1.8" ry="1.1"/>
   <path fill="none" stroke="#2B2530" stroke-width="1.5" stroke-linecap="round" d="M13.5 19Q16 21.5 18.5 19"/>
 </svg>
 """);
 protected override IIcon IconInternal=>Glyph;
 public Translate():base(new Nomen("翻譯蒟蒻 Tooltip Translate","吃下蒟蒻，電池註釋就懂中文。放入畫布即啟用。開啟電池的輸入面板可直接選擇語系。","Display","Translate",0,Rank.Important,"Tooltip Translate")){}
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
  panel.BeginCategory("翻譯蒟蒻 Tooltip Translate");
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
