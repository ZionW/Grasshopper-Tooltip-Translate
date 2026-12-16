namespace AtlasTranslate;
internal static class Detail{
 internal static string Describe(string n,string k,bool input,string original){
 string zh=(n,k) switch{
 ("Area","Shape")=>"接上要測量面積的幾何物件，例如封閉平面曲線或曲面。",
 ("Area","Area")=>"回傳形體面積，單位為模型長度單位的平方。",
 ("Churn","List")=>"接上要隨機打亂的原始清單。",
 ("Churn","Vigour")=>"控制打亂程度，0 保留原順序，1 完全隨機排列。",
 ("Churn","Random")=>"提供亂數引擎，用來決定項目重新排列的順序。",
 ("Churn","Result")=>"輸出重新排列後的項目。",
 ("Sort","List")=>"接上要依數值或項目本身順序排序的清單。",
 ("Sort","Sorted List")=>"回傳排序後的項目，原始清單不會被修改。",
 ("Graph Mapper","Parameter")=>"輸入要代入映射函數的數值 x。",
 ("Graph Mapper",_) when !input=>"輸出對應函數在 x 位置的計算結果。",
 ("Divide By Count","Count")=>"指定曲線要分成幾段，例如 5 代表五等分。",
 ("Divide By Count","Curve")=>"接上要沿長度等分的曲線。",
 (_, "Index Map")=>"記錄項目重新排列前後的索引對應，可用來同步排列其他清單。",
 (_, "Points") when n.StartsWith("Divide By")=>"各分段交界處的三維座標。",
 (_, "Tangents") when n.StartsWith("Divide By")=>"各分點沿曲線前進方向的切向量。",
 (_, "Loci") when n.StartsWith("Divide By")=>"記錄各分點在原曲線上的位置。",
 (_, "Radius") when input=>"設定圓或弧的半徑，以模型長度單位計。",
 (_, "Plane") when input=>"指定參考平面，決定原點和局部座標軸方向。",
 _=>""};
 return zh.Length>0?zh:original;
 }
}
