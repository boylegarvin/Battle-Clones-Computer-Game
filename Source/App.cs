using System;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Linq;
using System.Collections.Generic;

namespace BattleClones {
 public partial class Table : FrameworkElement {
  Game game;
  Operation O{get{return game.Op;}}
  Scenario D{get{return game.spec;}}
  bool Scene{get{return O.screen!="";}}
  int bio;
  WatchRules Dossier{get{return game.rules;}}
  Tour T{get{return S.tour;}}
  State S{get{return game.s;}}
  Board B{get{return game.b;}}
  Unit U{get{return game.Selected;}}
  bool deploy{get{return S.phase=="deploy";}}
  bool ours{get{return S.phase=="squad";}}
  bool over{get{return S.phase=="won"||S.phase=="lost";}}
  string mode="",modal="",notice="",tip="",slot="";
  bool grid=true,fast,drag,testing;
  double zoom,cx,cy,scale,W,H,bw,bh,dx,dy,cell;
  int hover=-1,scroll;
  Point pointer=new Point(-100,-100),down,prev;
  Order pending,flash;
  Routes paths;
  DateTime noticeEnd,flashEnd,next;
  List<Tuple<Rect,Action,string>> buttons=new List<Tuple<Rect,Action,string>>();
  Dictionary<string,BitmapSource> art=new Dictionary<string,BitmapSource>();
  DispatcherTimer timer=new DispatcherTimer();
  public Table(bool check){
   testing=check;Focusable=true;ClipToBounds=true;
   var m=Files.Read<Mission>(Path.Combine(Files.Root,"Content","pack.json"));
   var k=Files.Read<Kit>(Path.Combine(Files.Root,"Content","kit.json"));
   game=new Game(m,k,new State());
   game.Configure(Files.Read<Scenario>(Path.Combine(Files.Root,"Content","dust.json")),m,Files.Read<Mission>(Path.Combine(Files.Root,"Content","vault.json")));
   game.rules=Files.Read<WatchRules>(Path.Combine(Files.Root,"Content","watch.json"));
   foreach(var name in Directory.GetFiles(Path.Combine(Files.Root,"Assets")).Where(f=>!f.EndsWith(".ico")).Select(f=>Path.GetFileName(f))){
    var img=new BitmapImage();img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;if(name=="APC.png"||name=="ShockTank.png")img.DecodePixelWidth=384;
    img.UriSource=new Uri(Path.Combine(Files.Root,"Assets",name));img.EndInit();img.Freeze();art[name]=img;
   }
   LoadFrames();MetalArt();
   var atlas=art["research.png"];
   int aw=atlas.PixelWidth/2,ah=atlas.PixelHeight/4;
   for(int j=0;j<8;j++){
    var piece=new CroppedBitmap(atlas,new Int32Rect(j%2*aw,j/2*ah,aw,ah));
    piece.Freeze();labArt[j]=piece;
   }
   var sheet=art["field-kit.png"];
   int sw=sheet.PixelWidth/3,sh=sheet.PixelHeight/2;
   for(int i=0;i<6;i++){
    var crop=new CroppedBitmap(sheet,new Int32Rect(i%3*sw,i/3*sh,sw,sh));
    crop.Freeze();
    var icon=new TransformedBitmap(crop,new ScaleTransform(96.0/sw,96.0/sh));icon.Freeze();fieldPieces[i]=icon;
   }
   RenderOptions.SetBitmapScalingMode(this,BitmapScalingMode.HighQuality);
   TextOptions.SetTextFormattingMode(this,TextFormattingMode.Display);
   New();
   timer.Interval=TimeSpan.FromMilliseconds(32);
   timer.Tick+=(o,e)=>Tick();if(!testing)timer.Start();
  }
  void New(int seed=0){
   suitTrials=metalTrial=false;game.alerts.Clear();Files.Tutorial(false);focusName=-1;fast=paused=false;game.Fresh(seed==0?new Random().Next(1,100000000):seed);game.AttachTour();bio=0;page=ledgerPage=0;
   modal="";flash=null;notice="";Home();Select(0);
  }
  void Home(){banner=null;zoom=game.Field?.54:game.Inside?.835:game.ReturnDrop?.80:.88;cx=game.Inside?16:18;cy=game.Field?13.4:game.Inside?10.65:game.ReturnDrop?14.75:15.52;InvalidateVisual();}
  void Select(int i){
   S.selected=i;pending=null;paths=null;
   mode=ours&&U.Ready&&U.ap>0?(U.prone?"Stand":game.Engaged(U)?"Burst":"Move"):"";
   if(ours&&U.Mounted&&U.ap>0){
    mode=U.station=="Driver"?"Drive":U.station=="Gunner"?"Cannon":"Exit";
    if(mode=="Drive")paths=B.Paths(game.APC,game.Stride(game.APC));
   }
   if(mode=="Burst"&&!kitBurst())mode=AutoFire();
   if(ours&&mode=="Move")paths=B.Paths(U,game.Stride(U),true);
   InvalidateVisual();
  }
  void Notify(string text){notice=text;noticeEnd=DateTime.UtcNow.AddSeconds(2.5);InvalidateVisual();}
  bool CanRecord{get{return Files.Checkpoint(S);}}
  void Save(string key){
   if(!CanRecord){if(key=="manual")Notify("Checkpoint only • finish this map");return;}
   try{Files.Commit(S);if(key=="manual")Notify("Checkpoint saved");}
   catch(Exception e){modal="saveError";notice="";saveError=e.Message;InvalidateVisual();}
  }
  string saveError="";
  void LoadRecord(){
   if(!CanRecord)return;
   try{
    var state=Files.Resume(slot,game.m);
    if(state.op==null)throw new InvalidDataException();
    var g=new Game(state.op.vault?game.vault:game.yard,game.kit,state);g.Configure(D,game.yard,game.vault);g.rules=Dossier;g.UpgradeRecord();bio=0;page=ledgerPage=0;
    foreach(var z in state.units){g.Role(z);if(!z.enemy&&z.Gun==null)throw new InvalidDataException();}
    game=g;confirmation="";fast=paused=false;modal="";flash=null;Home();Select(S.selected);if(slot!="watch")Save("auto");if(modal=="")Notify(slot=="watch"?"Checkpoint restored":"Imported to your Frontier Patrol watch");
   }catch{modal="";Notify("No valid checkpoint • use a ship or after-action record");}
  }
  bool noiseView;
  bool ContactGate(){
   if(!game.Field||!game.J.initiativePending)return false;
   game.J.initiativePending=false;
   if(S.phase!="pack")return false;
   fast=paused=false;TrackTurn();modal="initiative";flash=null;Select(S.selected);return true;
  }
  void Deploy(){
   fast=paused=false;game.Deploy();Select(S.selected);TrackTurn();
   if(S.phase=="pack")modal="initiative";else Notify(game.Inserting?"Covert landing • Sneak to stay quiet • N previews noise":"UCMC wins initiative • your squad acts first");
   next=DateTime.UtcNow.AddMilliseconds(660);
  }
  void End(){
   if(!ours)return;pending=null;modal="";TrackTurn();game.End();ContactGate();ShowVolley();if(O.paid||game.BossStage&&deploy)Save("auto");Select(S.selected);next=DateTime.UtcNow.AddMilliseconds(300);
  }
  void AskEnd(){
   if(!ours)return;
   if(game.Squad.Any(x=>x.ap>0||(!x.dead&&!x.Ready)))modal="end";else End();
  }
  bool unknownHit;
  void Tick(){
   var now=DateTime.UtcNow;
   if(notice!=""&&now>noticeEnd){notice="";InvalidateVisual();}
   if(!Scene&&(game.alerts.Count>0||banner!=null||B.activeFire>0||S.units.Any(u=>u.burn>0&&u.Ready&&!u.unseen)))InvalidateVisual();
   if(flash!=null){if(now>flashEnd)flash=null;InvalidateVisual();}
   if(paused||Scene||modal!=""||S.phase!="pack"||now<next)return;
   EnemyStep();next=now.AddMilliseconds(fast?120:unknownHit?1250:flash==null?320:flash.weapon==null?duration+70:1280);
  }
  void EnemyStep(){
   if(modal=="initiative"||paused)return;
   unknownHit=false;var hp=game.Squad.Concat(S.units.Where(v=>!v.enemy&&v.Vehicle)).ToDictionary(v=>v,v=>v.hp);Order o=null;
   for(int i=0;i<128&&S.phase=="pack"&&o==null;i++){
    o=game.Enemy();if(ContactGate())return;
    if(o==null&&hp.Any(a=>a.Key.hp<a.Value)){readout="Unseen attack  /  "+string.Join(", ",hp.Where(a=>a.Key.hp<a.Value).Select(a=>a.Key.name+" −"+(a.Value-a.Key.hp)+" HP"));unknownHit=true;Notify(readout);break;}
   }
   if(o!=null){
    var hits=hp.Where(x=>x.Key.hp<x.Value).Select(x=>x.Key.name+" −"+(x.Value-x.Key.hp)+(x.Key.Vehicle?" Hull":" HP "+x.Key.Status));
    readout=o.actor.name+"   •   "+o.key+(o.weapon==null?"":"   /   "+(hits.Any()?string.Join(", ",hits):"No squad damage"));
   }if(o==null)ShowVolley();
   if(o!=null){Animate(o);Effects(o);}
   if(S.phase!="pack"){fast=false;Recap();Select(S.selected);if(O.paid||game.BossStage&&deploy)Save("auto");}
   InvalidateVisual();
  }
  Order[] tracers=new Order[0];
  void ShowVolley(){
   if(game.volley.Count>0){var shot=game.volley.Last();Animate(shot);tracers=game.volley.ToArray();Effects(shot);game.volley.Clear();}
  }
  void Animate(Order o){
   tracers=new Order[0];if(fast)return;
   flash=o;
   bool distant=o.actor.enemy&&o.weapon==null&&game.Field&&game.Squad.Where(v=>v.Ready).All(v=>game.Distance(v,o.actor)>8);
   duration=o.actor.enemy?(o.weapon==null?(distant?270:660):1060):o.weapon=="rail"||o.weapon=="pods"||o.weapon=="rack"?790:o.key=="Jet"?730:o.weapon=="flamer"?740:o.weapon=="psycho"&&o.ammo>1?540:400;flashEnd=DateTime.UtcNow.AddMilliseconds(duration);
   if(o.actor.enemy&&!new Rect(15,75,bw-30,bh-22).Contains(Center(o.cell))){
    cx=o.cell%B.W+.5;cy=o.cell/B.W+.5;
   }
  }
  void Cycle(){
   if(!ours&&!deploy)return;
   int n=game.Squad.Count();for(int i=1;i<=n;i++){int j=(S.selected+i)%n;if(S.units[j].ap>0){Select(j);break;}}
  }
  void Choose(string key){
   if(!ours||!U.Ready){Notify("Select an active clone");return;}
   if(U.Mounted&&!Game.CrewAction(key)){Notify("Exit the hull first");return;}
   notice="";pending=null;mode=key;paths=key=="Drive"?B.Paths(game.APC,game.Stride(game.APC)):Game.Walk(key)?B.Paths(U,key=="Sneak"?game.SneakRange(U):game.Stride(U),true):null;
   if(Game.Immediate(key)||(game.Special(key)&&key!="Strike")){
    var o=game.Preview(U,key,U.pos);if(o.Valid)pending=o;else {Notify(o.error);Select(S.selected);}
   }
  }
  void Commit(){
   if(!ours||pending==null)return;
   var o=pending;pending=null;
   if(!game.Act(o)){Notify("Order is no longer legal");return;}
   if(ContactGate())return;
   if(o.key=="Salvage"&&game.Field&&O.job.patrol.cut)Notify("ORDERS INTERCEPTED   /   PATROL CANCELLED");
   if(o.key=="Drive"&&game.APC.pos==o.cell)o.actor=game.APC;
   if(!(Game.Walk(o.key)||o.key=="Drive"||o.key=="Jet")||o.actor.pos==o.cell){Animate(o);Effects(o);}int index=S.selected;
   if(U.ap==0||!U.Ready){int i=S.units.FindIndex(x=>x.ap>0&&!x.enemy&&x.Ready);if(i>=0)index=i;}
   Select(index);
   if(ours&&U==o.actor&&U.ap>0&&game.Menu(U).Contains(o.key)&&new[]{"Salvo","Cannon","Burst","Fire","Knife","Plasma"}.Contains(o.key))Choose(o.key);
   if(O.paid||game.BossStage&&deploy)Save("auto");
  }
  void ShowModal(string key){modal=key;scroll=0;InvalidateVisual();}
  void RequestLoad(string key){
   if(!CanRecord){Notify("Checkpoint only • finish this map");return;}
   slot=key;if(key=="watch"?Files.HasSave:File.Exists(Files.Slot(key)))ShowModal("load");else Notify("No checkpoint yet");
  }
  void Cancel(){
   if(modal=="saveError"||modal=="initiative")return;
   if(modal!="")modal="";
   else if(O.screen=="muster"||O.screen=="decisions")O.screen=T.ending==""?"bay":"ending";
   else if(pending!=null)pending=null;
   else Select(S.selected);
   InvalidateVisual();
  }
  void Tap(int p){
   if(p<0)return;
   var v=game.SeenAt(p);
   if(pending!=null&&pending.cell==p){Commit();return;}
   bool ally=mode=="Dispense"||mode=="Stabilize"||mode=="Stimgel"||mode=="Assist"||mode=="Rally";
   if(ours&&(v==null||v==U)&&mode=="Move"&&game.PlansHere(U)&&p==game.J.data){Choose("Plans");return;}
   if(ours&&(v==null||v==U)&&mode=="Move"&&game.AtCache(U)&&p==O.job.cache){Choose("Salvage");return;}
   if(ours&&(v==null||v==U)&&mode=="Move"&&game.NearWork(U)&&p==game.J.points[game.J.progress]){Choose("Work");return;}
   if(ours&&mode=="Move"&&B.title[p]=="Vault terminal"&&!O.triggered){Choose("Download");return;}
   if(ours&&mode=="Move"&&p==O.core&&B.D(U.pos,p)<=1){Choose("Recover");return;}
   if(ours&&mode=="Move"&&game.ReturnDrop&&game.NearRelay(U)>=0&&p==game.Relay(game.NearRelay(U))){Choose("Disable");return;}
   if(ours&&mode=="Move"&&!game.Field&&!game.ReturnDrop&&!game.Inside&&p==game.ConsolePos&&!O.cache){Choose("Salvage");return;}
   if(v!=null&&v.Sentry&&mode!="Smoke"&&!game.ConeOrder(U,mode)&&!Game.Explosive(mode)&&mode!="Pack up"){
    if(ours&&U.id==v.owner&&B.D(U.pos,p)==1)Choose("Pack up");
    else {Notify(v.name+" • "+v.hp+" HP • "+v.Gun.rounds+" rounds • range 12");return;}
   }
   if(v!=null&&!v.enemy&&v.Vehicle&&!ally&&mode!="Drive"&&!Game.Explosive(mode)&&mode!="Smoke"&&!game.ConeOrder(U,mode)){
    if(!v.Ready){Notify("Disabled hull • wreck blocks movement");return;}
    if(ours&&game.Menu(U).Contains("Board")){Choose("Board");return;}
    var driver=game.Crew("Driver")??game.Crew("Gunner");
    if(ours&&driver!=null)Select(S.units.IndexOf(driver));else Notify("Vehicle • select a clone beside the hull to board");
    return;
   }
   if(v!=null&&!v.enemy&&!v.Vehicle&&!v.Sentry&&!ally&&!(v==U&&mode=="Sneak")&&mode!="Smoke"&&!game.ConeOrder(U,mode)&&!Game.Explosive(mode)&&S.phase!="pack"){Select(S.units.IndexOf(v));return;}
   if(ours&&game.Special(mode)&&mode!="Strike"){Choose(mode);return;}
   if(deploy){if(!game.Place(U,p))Notify("Place a clone in the highlighted landing zone");return;}
   if(!ours||U.ap==0){if(ours)Notify("Select a ready clone or end the turn");return;}
   if(v!=null&&v.enemy&&(Game.Walk(mode)||mode==""||mode=="Stand"))Choose(AutoFire());
   if(mode==""||Game.Immediate(mode)){Notify("Select an order below");return;}
   var order=game.Preview(U,mode,p,paths);
   if(!order.Valid){pending=null;Notify(order.error);return;}
   pending=order;
  }
  string AutoFire(){return U.Gun.id=="grenadier"?"Launch":game.kit.weapons[U.Gun.id].aimOnly?"Aim":kitBurst()?"Burst":"Fire";}
  bool kitBurst(){return game.kit.weapons[U.Gun.id].burst>0&&U.Gun.rounds>=game.kit.weapons[U.Gun.id].burst;}
  void ChangeZoom(double ratio){
   double x=(pointer.X-bw/2)/cell,y=(pointer.Y-58-bh/2)/cell;
   double old=zoom;zoom=Math.Max(.53,Math.Min(2.6,zoom*ratio));
   cx+=x*(1-old/zoom);cy+=y*(1-old/zoom);InvalidateVisual();
  }
  Point AtMouse(MouseEventArgs e){var p=e.GetPosition(this);return new Point(p.X/scale,p.Y/scale);}
  bool OnBoard(Point p){return p.X>=0&&p.X<bw&&p.Y>=58&&p.Y<58+bh;}
  int Square(Point p){
   if(!OnBoard(p))return -1;
   int q=B.P((int)Math.Floor((p.X-dx)/cell),(int)Math.Floor((p.Y-dy)/cell));
   if(q<0||game.SeenAt(q)!=null||Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))return q;
   return q;
  }
  protected override void OnMouseMove(MouseEventArgs e){
   pointer=AtMouse(e);
   if(IsMouseCaptured&&(drag||(pointer-down).Length>5)){
    drag=true;cx-=(pointer.X-prev.X)/cell;cy-=(pointer.Y-prev.Y)/cell;
   }
   prev=pointer;InvalidateVisual();
  }
  protected override void OnMouseDown(MouseButtonEventArgs e){
   Focus();pointer=AtMouse(e);
   if(e.ChangedButton==MouseButton.Right){Cancel();return;}
   if(e.ChangedButton!=MouseButton.Left&&e.ChangedButton!=MouseButton.Middle)return;
   var button=buttons.LastOrDefault(t=>t.Item1.Contains(pointer));
   if(button!=null){button.Item2();InvalidateVisual();return;}
   if(!Scene&&modal==""&&OnBoard(pointer)){down=prev=pointer;drag=false;CaptureMouse();}
  }
  protected override void OnMouseUp(MouseButtonEventArgs e){
   if(!IsMouseCaptured)return;
   ReleaseMouseCapture();pointer=AtMouse(e);
   if(!drag&&e.ChangedButton==MouseButton.Left&&modal=="")Tap(Square(pointer));
   drag=false;InvalidateVisual();
  }
  protected override void OnMouseWheel(MouseWheelEventArgs e){
   pointer=AtMouse(e);
   if(modal=="log"){scroll=Math.Max(0,Math.Min(Math.Max(0,S.events.Count-1),scroll+Math.Sign(e.Delta)*4));InvalidateVisual();}
   else if(!Scene&&modal==""&&OnBoard(pointer))ChangeZoom(Math.Pow(1.13,e.Delta/120.0));
  }
  protected override void OnKeyDown(KeyEventArgs e){
   var k=e.Key;e.Handled=true;
   if(O.screen=="builder"&&modal==""){NameKey(e);return;}
   if(k==Key.Enter&&modal=="initiative"&&!e.IsRepeat)Acknowledge();
   else if(k==Key.Escape)Cancel();
   else if(Scene&&modal==""){
    if(k==Key.F9&&O.screen!="ship")RequestLoad("watch");
    if(k==Key.F5&&O.screen!="ship")Save("manual");
    if(k==Key.Enter&&!e.IsRepeat)Proceed();
   }
   else if(modal==""){
    if(k==Key.G)grid=!grid;
    if(k==Key.N&&game.Field)noiseView=!noiseView;
    if(k==Key.Home||k==Key.C)Home();
    if(k==Key.O){Home();zoom=.54;}
    if(k==Key.L)ShowModal("log");
    if(k==Key.F1)ShowModal("help");
    if(k==Key.F5||k==Key.F9||k==Key.R)Notify("Checkpoints only • finish this map");
    if(k==Key.Space&&S.phase=="pack")fast=!fast;
    if(k==Key.P&&S.phase=="pack")paused=!paused;
    if(k==Key.S)audioOn=!audioOn;
    if(k==Key.Enter&&!e.IsRepeat){if(deploy)Deploy();else if(pending!=null)Commit();else if(ours)AskEnd();}
    if((ours||deploy)&&k>=Key.D1&&k<=Key.D6&&(int)(k-Key.D1)<game.Squad.Count())Select(k-Key.D1);
    if(k==Key.Tab)Cycle();
    if(ours&&U.ap>0){
     string action=k==Key.B?"Burst":k==Key.M?"Move":k==Key.F?"Fire":k==Key.A?"Aim":k==Key.T&&U.kit.frags>0?"Throw":"";
     if(game.Menu(U).Contains(action))Choose(action);
    }
   }
   InvalidateVisual();
  }
 }
 class App {
  [STAThread] public static int Main(string[] args){
   bool metal=args.Length==1&&args[0]=="--metal-trials";
   bool trials=args.Length==1&&args[0]=="--suit-trials";
   bool verify=args.Length==2&&args[0]=="--verify";
   try{
    if(verify){Files.Profile=Path.Combine(args[1],"sandbox");Directory.CreateDirectory(args[1]);}
    if(metal)Files.Profile=Path.Combine(Files.Profile,"Heavy trials");
    if(trials)Files.Profile=Path.Combine(Files.Profile,"Suit trials");
    var app=new Application();
    var table=new Table(verify);var window=new Window{Title="Battle Clones 2    /    Frontier Patrol",Background=Brushes.Black,Content=table,
     MinWidth=960,MinHeight=585,Width=1366,Height=768,WindowStartupLocation=WindowStartupLocation.CenterScreen};
    if(metal){window.Title+="    /    HEAVY TRIALS";table.MetalTrials();}
    if(trials){window.Title+="    /    SUIT TRIALS";table.SuitTrials();}
    if(!verify)window.WindowState=WindowState.Maximized;
    window.ContentRendered+=(o,e)=>{
     table.Focus();
     if(verify){
      try{table.Verify(args[1]);}
      catch(Exception err){File.WriteAllText(Path.Combine(args[1],"error.txt"),err.ToString());Environment.ExitCode=1;}
      window.Close();
     }
    };
    app.Run(window);return Environment.ExitCode;
   }catch(Exception e){
    if(verify)File.WriteAllText(Path.Combine(args[1],"error.txt"),e.ToString());
    else MessageBox.Show(e.Message,"Battle Clones 2");
    return 1;
   }
  }
 }
}
