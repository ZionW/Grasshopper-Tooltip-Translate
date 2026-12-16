using System.Text.Json;
using System.Text.RegularExpressions;
internal static class AtlasLanguage {
 internal static readonly string[] Labels={"繁體中文","日本語","한국어"};
 internal static readonly int[] Values={0,2,3};
 internal static int Restore(int value)=>value is 2 or 3?value:0;
 internal static string Input(int lang,bool input)=>lang switch{
 2=>input?"入力":"出力",3=>input?"입력":"출력",_=>input?"輸入":"輸出"};
 internal static T Read<T>(string name){
 var a=typeof(AtlasLanguage).Assembly;
 using var stream=a.GetManifestResourceStream(a.GetName().Name+"."+name+".json");
 return JsonSerializer.Deserialize<T>(stream);
 }
 static readonly Dictionary<string,string[]> Words=Read<Dictionary<string,string[]>>("words");
 internal static string Port(string name,int lang){
 if(lang<2)return name;
 return Regex.Replace(name,@"[A-Za-z]+",m=>Words.TryGetValue(m.Value.ToLowerInvariant(),out var w)?w[lang-2]:m.Value);
 }
 internal static string More(int lang)=>lang switch{2=>"残りの端子は個別に確認できます。",3=>"나머지 포트에 마우스를 올려 확인하세요.",_=>"其餘接點請個別懸停查看"};
}
