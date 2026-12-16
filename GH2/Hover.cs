using Eto.Forms;
using Eto.Drawing;
using Grasshopper2.UI;
using Grasshopper2.UI.Flex;
using Canvas=Grasshopper2.UI.Canvas.Canvas;
namespace AtlasTranslate;
internal sealed class Hover : IDisposable {
 readonly string[][] rows;
 Canvas canvas;
 readonly Label label=new(){Width=354,Wrap=WrapMode.Word,Font=SystemFonts.Default(13)};
 readonly Form tip;
 PointF anchor;
 bool pending;
 long since;
 public Hover(string[][] rows){
 this.rows=rows;
 tip=new Form{WindowStyle=WindowStyle.None,ShowActivated=false,ShowInTaskbar=false,Resizable=false,Padding=12,Content=label};
 }
 void Hide(){pending=false;if(tip.Visible)tip.Visible=false;}
 void Leave(object s,EventArgs e)=>Hide();
 void Move(object s,MouseEventArgs e){
 if(e.Buttons!=MouseButtons.None){Hide();return;}
 var p=Mouse.Position;
 if((pending||tip.Visible)&&Math.Abs(p.X-anchor.X)<4&&Math.Abs(p.Y-anchor.Y)<4)return;
 Hide();anchor=p;since=Environment.TickCount64;pending=true;
 }
 public string Lookup(PointF p){
 var c=Editor.Instance.Canvas;
 var r=c.ResolvePick(p,true,true,false,false,true);
 var list=c.Document.Objects;
 bool input=r.InletUnderPick!=Guid.Empty;
 var pin=input?r.InletUnderPick:r.OutletUnderPick;
 var obj=pin!=Guid.Empty?list.FindParameter(pin):list.Find(r.ObjectUnderPick);
 if(obj==null)return null;
 var root=obj.FoundingObject??obj;
 if(root is Translate)return "中文翻譯已啟用  ·  Atlas Translate\n停在電池上查看用途與輸入、輸出。停在接點上查看細節。移除本電池可停用翻譯。";
 var name=root.Nomen.Name.ToString();
 var matches=rows.Where(x=>x[1].Equals(name,StringComparison.OrdinalIgnoreCase)).ToArray();
 var row=matches.Length==1?matches[0]:matches.FirstOrDefault(x=>x[3]==root.Nomen.Chapter.ToString()&&x[4]==root.Nomen.Section.ToString());
 if(row==null)return null;
 string head=row[2]+"   ·   "+name;
 string Port(Grasshopper2.Doc.IDocumentObject port,bool left,bool full){
 string side=left?"輸入":"輸出";
 string key=port.Nomen.Name.ToString();
 var lines=row[5].Split("\n\n").FirstOrDefault(x=>x.StartsWith(side+"  /"))?.Split('\n').Skip(1);
 string line=lines?.FirstOrDefault(x=>x.StartsWith(key+"  ",StringComparison.OrdinalIgnoreCase))??key;
 string desc=Detail.Describe(name,key,left,port.Nomen.Info?.ToString()??"");
 if(desc.Length==0||!desc.Any(ch=>ch>0x3400&&ch<0x9fff)){
 var fields=line.Split("  ·  ");
 var label=fields[0].Split("  ").Last().Trim();
 string spec=fields.Length>1?fields[1]:"";
 string usage=left?(spec.Contains("清單")?"接入一組":spec.Contains("資料樹")?"依分支接入":spec.Contains("單項")?"逐項傳入":"接入"):(spec.Contains("清單")?"傳回一組":spec.Contains("資料樹")?"按分支輸出":"傳回");
 desc=usage+label+(left?"，供「"+row[2]+"」使用。":"，可接到下一顆電池。")+(full&&desc.Length>0?"\n"+desc:"");
 }
 return (full?side+"   ":"  ")+line+(desc.Length>0?(full?"\n":"  —  ")+desc:"");
 }
 if(obj!=root)return head+"\n"+Port(obj,pin!=Guid.Empty?input:root.Connectivity.Inputs.Contains(obj.InstanceId),true);
 string body=row[5].Split("\n\n")[0];
 var parts=new List<string>{head,body};
 foreach(bool left in new[]{true,false}){
 var ids=(left?root.Connectivity.Inputs:root.Connectivity.Outputs).ToArray();
 if(ids.Length==0)continue;
 parts.Add((left?"▸ 輸入":"◂ 輸出")+"   /   "+ids.Length);
 foreach(var id in ids.Take(5)){
 var port=list.FindParameter(id);
 if(port!=null)parts.Add(Port(port,left,false));
 }
 if(ids.Length>5)parts.Add("其餘 "+(ids.Length-5)+" 個接點請個別懸停查看");
 }
 return string.Join("\n",parts);
 }
 public void Update(bool enabled){
 var c=Editor.Instance?.Canvas;
 if(!enabled)c=null;
 if(c!=canvas){
 if(canvas!=null){canvas.MouseMove-=Move;canvas.MouseLeave-=Leave;canvas.MouseDown-=Leave;canvas.MouseWheel-=Leave;}
 Hide();canvas=c;
 if(c!=null){c.MouseMove+=Move;c.MouseLeave+=Leave;c.MouseDown+=Leave;c.MouseWheel+=Leave;}
 }
 if(!enabled||c?.Document==null||!c.Visible||c.ViewportDragging||!Editor.Instance.Visible){Hide();return;}
 if(!pending&&!tip.Visible)return;
 if(Environment.TickCount64-since<350)return;
 var p=c.PointFromScreen(anchor);
 if((p.X<0||p.Y<0||p.X>=c.Width||p.Y>=c.Height)){Hide();return;}
 var msg=Lookup(c.Map(p,CoordinateSystem.Control,CoordinateSystem.Content));
 if(msg==null){Hide();return;}
 pending=false;
 if(Grasshopper2.UI.Tooltip.Frame.Visible)Grasshopper2.UI.Tooltip.Frame.Hide();
 if(tip.Visible&&label.Text==msg)return;
 label.Text=msg;
 var area=Screen.FromPoint(anchor).WorkingArea;
 int h=Math.Min((int)area.Height-22,36+21*msg.Split('\n').Sum(line=>Math.Max(1,(int)Math.Ceiling(line.Sum(ch=>ch>255?14.0:7.6)/344))));
 tip.ClientSize=new Size(384,h);
 int x=(int)anchor.X+18,y=(int)anchor.Y+22;
 if(x+384>area.Right)x=(int)anchor.X-402;
 if(y+h>area.Bottom)y=Math.Max((int)area.Top,(int)area.Bottom-h-6);
 tip.Location=new Point(Math.Max(x,(int)area.Left),Math.Max(y,(int)area.Top));
 if(!tip.Visible){tip.Owner=Editor.Instance;tip.Show();}
 }
 public void Dispose(){
 if(canvas!=null){canvas.MouseMove-=Move;canvas.MouseLeave-=Leave;canvas.MouseDown-=Leave;canvas.MouseWheel-=Leave;}
 tip.Dispose();
 }
}
