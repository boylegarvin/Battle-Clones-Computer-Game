// Interface-only runner. Build separately with playcheck.cmd.
// All player actions below use rendered controls or square taps. No edits to combat state.
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
namespace BattleClones {
 class InterfaceRun {
  [STAThread] public static int Main(string[] args){
   string folder=Path.GetFullPath(args[0]);Directory.CreateDirectory(folder);
   Files.Profile=Path.Combine(folder,"profile-"+Guid.NewGuid().ToString("N"));
   var app=new Application();int status=1;
   var table=new Table(true);var w=new Window{Content=table,Width=1366,Height=768,Title="Battle Clones • UI replay",ShowActivated=false};
   w.ContentRendered+=(o,e)=>{
    using(var log=new StreamWriter(Path.Combine(folder,"play.txt"))){
     try{table.Play(folder,log,int.Parse(args[1]),args[2]);status=0;}
     catch(Exception ex){log.WriteLine(ex);table.CaptureEnd(folder);}
    }
    w.Close();
   };
   app.Run(w);return status;
  }
 }
 public partial class Table {
  string runFolder;
  StreamWriter report;
  int clicks;
  void Paint(){
   flash=null;pointer=new Point(-10,-10);
   using(var canvas=new DrawingVisual().RenderOpen())Draw(canvas,1366,768);
  }
  public void CaptureEnd(string dir){Capture(Path.Combine(dir,"Last"));}
  void Snap(string name){Paint();Capture(Path.Combine(runFolder,name));}
  void Press(double x,double y){
   Paint();ClickAt(x,y);clicks++;
  }
  void BoardPress(int p){
   Paint();var at=Center(p);
   Require(OnBoard(at)&&!buttons.Any(a=>a.Item1.Contains(at))&&Square(at)==p,"Obscured square "+B.Label(p));
   Tap(Square(at));clicks++;
  }
  void AcknowledgeAndWait(){
   int limit=0;
   while(!Scene&&S.phase=="pack"&&limit++<300){
    if(modal=="initiative"){Snap("Initiative");Press(W/2,H/2+80);continue;}
    Require(modal=="","blocked "+modal);
    // Elapse the animation delay only. Use the desktop enemy-turn timer.
    Paint();next=DateTime.MinValue;Tick();
   }
   Require(limit<300,"Enemy phase stalled");
  }
  void Pick(int i){
   Press(bw+100,118+(i-1)*(game.Squad.Count()>4?55:82));Require(S.selected==i-1,"portrait "+i);
  }
  void OrderClick(string key,int target=-1){
   var menu=game.Menu(U);int k=Array.IndexOf(menu,key);
   if(key=="Work"||key=="Salvage")Press(bw+80,H-95);
   else if(key=="Plans")Press(bw+140,595);
   else{
    Require(k>=0,"No control "+key+" for "+U.name);
    int columns=(menu.Length+1)/2;
    double width=(bw-222)/columns;if(U.Mounted)width=Math.Min(width,176);
    Press(208+(k%columns+.5)*width,H-95+(k/columns)*54);
   }
   if(target>=0)BoardPress(target);
   Require(pending!=null&&pending.key==key,key+" not pending "+notice+" "+mode);
   report.WriteLine("  "+U.name+"  "+key+" "+(target<0?"":B.Label(target)));
   if((key=="Cannon"||key=="Rockets"||key=="Breech"||key=="Coax"||key=="Missile"||key=="Cloak"||key=="Shield"||key=="Dispense"||key=="Drive"||key=="Salvo"||key=="LATW"||key=="Exit"||key=="Aim")&&S.round<=2)Snap(key);
   int logs=S.events.Count;Press(bw-64,H-141);Require(S.events.Count>logs&&pending==null,"Still pending");
   AcknowledgeAndWait();
  }
  void EndPlayerTurn(){
   Press(W-144,H-38);
   if(modal=="end")Press(W/2+162,H/2+77);
   AcknowledgeAndWait();
  }
  void Depart(){
   Press(W-78,H-95);Require(modal=="lift","no lift");Snap("Lift");Press(W/2+210,H/2+126);
  }
  void Describe(){
   report.WriteLine("  "+O.screen+" "+modal+" "+S.phase+" R"+S.round+"  "+game.ProgressText+"   "+game.WaveSummary());
   report.WriteLine("  "+string.Join(" | ",game.Squad.Select(v=>v.role+" "+B.Label(v.pos)+" "+v.hp+"hp "+v.ap+"ap "+v.Status)));
   report.WriteLine("  Contacts in view "+string.Join(", ",game.Visible.Select(v=>v.name+" "+B.Label(v.pos)+" "+v.hp)));
   if(game.FindPlans()>=0)report.WriteLine("  Data "+B.Label(game.J.data));
  }
  void Go(int goal,bool stealth=false,bool exact=false){
   var routes=B.Paths(U,B.N*2,true);
   var dest=Enumerable.Range(0,B.N).Where(p=>routes.cost[p]<int.MaxValue&&B.D(p,goal)<=(exact?0:1)&&B.Sight(p,goal)>=0)
    .OrderBy(p=>routes.cost[p]).ThenBy(p=>B.D(p,goal)).DefaultIfEmpty(-1).First();
   if(dest<0||dest==U.pos)return;
   var path=routes.Path(dest);int end=path.TakeWhile(p=>routes.cost[p]<=(stealth?game.SneakRange(U):game.Stride(U))).DefaultIfEmpty(-1).Last();
   Require(end>=0,"no movement");OrderClick(stealth?"Sneak":game.Engaged(U)?"Break":"Move",end);
  }
  // React to failures and pursuit using the actions actually offered on screen.
  void RescueRun(int i){
   var runner=game.Squad.ElementAt(i-1);
   for(int turn=0;turn<10&&ours&&!Scene;turn++){
    if(!runner.Ready)break;
    Pick(i);
    for(int step=0;step<3&&runner.ap>0&&ours&&U==runner;step++){
     if(runner.prone){OrderClick("Stand");continue;}
     if(O.carrier==runner.id){
      if(game.Aboard(runner))return;
      var cost=B.Paths(U,B.N*2,true).cost;
      Go(Enumerable.Range(0,B.N).Where(p=>B.zone[p]&&game.SeenAt(p)==null).OrderBy(p=>cost[p]).First(),false,true);
     }else if(game.NearWork(runner))OrderClick("Work");
     else Go(game.J.points[0]);
    }
    Describe();
    if(O.carrier==runner.id&&game.Aboard(runner))return;
    if(ours&&!Scene)Fight();
    if(ours&&!Scene)EndPlayerTurn();
   }
  }
  void Fight(){
   foreach(var v in game.Squad.ToList()){
    if(!ours||Scene||!v.Ready||v.ap==0)continue;
    Pick(S.units.IndexOf(v)+1);
    for(int i=0;i<4&&ours&&!Scene&&U==v&&v.ap>0;i++){
     if(v.prone){OrderClick("Stand");continue;}
     var attacks=from z in game.Visible.OrderByDescending(z=>z.tier==2&&(v.Gun.id=="amr"||v.Mounted)).ThenBy(z=>game.Distance(v,z)).ThenBy(z=>z.hp)
      from key in new[]{"Salvo","Cannon","Coax","Spread","Burst","Fire","Aim","Plasma","Knife"}
      let intent=game.Preview(v,key,z.pos) where intent.Valid&&!intent.cone.Any(p=>game.Squad.Any(f=>f.pos==p)) select new{z,key};
     var attack=attacks.FirstOrDefault();
     if(attack!=null){OrderClick(attack.key,attack.z.pos);continue;}
     if(v.Mounted&&game.Preview(v,"Breech",v.pos).Valid){OrderClick("Breech");continue;}
     if(v.Gun.rounds==0&&game.Preview(v,"Reload",v.pos).Valid){OrderClick("Reload");continue;}
     if(v.burn>0){OrderClick("Extinguish");continue;}
     if(i==0&&game.Menu(v).Contains("Scan"))OrderClick("Scan");
     else if(i==0&&game.Menu(v).Contains("Search"))OrderClick("Search");
     else break;
    }
   }
  }
  public void Play(string dir,StreamWriter log,int seed,string script){
   runFolder=dir;report=log;New(seed);Paint();
   bool recover=script.Contains(",3-Plans,");
   bool heavy=script.StartsWith("heavy,");if(heavy)script=script.Substring(6);
   bool trial=script.StartsWith("suits,")||script.StartsWith("stealth,");
   bool metal=script.StartsWith("metal");
   if(metal){
    MetalTrials();int type=int.Parse(script.Substring(5,1)),enemy=int.Parse(script.Substring(6,1));
    script=script.Substring(8);Snap("HeavyManifest");Press(W-776,108);
    for(int f=0;f<(enemy+5)%8;f++)Press(W/2+489,H/2+269);
    Snap("MotorPool");Press(W/2-400+266*type,H/2+186);
    Require(O.asset==Game.Assets[type]&&game.J.heavy==Game.Adversaries[enemy],"trial choices");
    report.WriteLine(O.asset+" vs "+Game.ContactName(game.J.heavy)+" • "+game.Price+" LP");
   }else if(trial){
    SuitTrials();Snap("TrialStart");bool second=script.StartsWith("stealth,");
    script=script.Substring(script.IndexOf(',')+1);
    Press(W-260,370);Snap("Frames");Press(W/2+(second?114:-140),H/2);
    Press(120,288);Press(W-260,370);Press(W/2+(second?-400:380),H/2);
    Require(game.Suits==2&&O.frames[0]==(second?Rig.Shadow:Rig.Hammer)&&O.frames[1]==(second?Rig.Grunt:Rig.Medic),"frame pair");
    report.WriteLine("Suit trials • "+Rig.Name[O.frames[0]]+" + "+Rig.Name[O.frames[1]]+" • "+game.Price+" LP");
   }else{
   Press(132,H-82);if(heavy)Snap("Builder");Press(heavy?466:W-440,H-55);Press(W-450,H-55);Press(W-161,H-57);
   Require(O.screen=="brief","briefing");Snap("Briefing");report.WriteLine("Watch "+S.seed+" • "+game.Assignment+" • "+game.m.name);
   Press(W-445,H-60);Require(O.screen=="kit","manifest");
   if(heavy){Require(game.J.tank>=0&&game.Primary(3)=="amr"&&O.extra[2]==3,"mission issue");Press(124,425);Press(W-320,283);Snap("Armoury");Press(W/2+304,H/2-260);}else{
   Press(W-736,363);Press(W/2,H/2+104);
   Require(O.extra[2]==5,"tracker");}
   if(heavy&&script.StartsWith("six,")){
    script=script.Substring(4);
    Press(W-550,510);Press(W-550,585);
    Require(O.chosen.All(z=>z),"six selected");
    Press(124,510);Press(W-320,283);Press(W/2,H/2+161);
    Require(game.Primary(4)=="amr"&&game.Price==5,"second AMR and full team cost");
   }
   if(script.StartsWith("steel,")){
    script=script.Substring(6);
    Press(124,210);
    Press(W-320,283);Snap("Armoury");Press(W/2,H/2+77);
    Require(game.Primary(0)=="flamer","flamer primary");
    Press(124,285);
    Press(W-320,283);Press(W/2,H/2+1);
    Require(game.Primary(1)=="shotgun","shotgun primary");
   }
   }
   Snap("Manifest");
   Press(W-165,H-55);if(heavy||metal)Snap("Drop");Press(W-438,H-55);Require(deploy&&!Scene,"deployment");
   if(heavy)Snap("Deploy");Press(W-162,H-46);AcknowledgeAndWait();Snap("Landing");Describe();
   foreach(string token in script.Split(',')){
    if(token=="")continue;
    report.WriteLine(">"+token);
    if(token[0]=='#'){Snap(token.Substring(1));continue;}
    if(Scene)break;
    if(token=="fight")Fight();
    else if(token=="end")EndPlayerTurn();
    else if(token=="depart")Depart();
    else{
     var args=token.Split('-');Pick(int.Parse(args[0]));
     if(args[1]=="rocket"){
      var targets=from p in Enumerable.Range(0,B.N)
        where game.Preview(U,"Missile",p).Valid&&OnBoard(Center(p))
        let hits=game.Blast(p,3).Where(z=>!z.unseen).ToList()
        where hits.All(z=>z.enemy)
        orderby hits.Count descending,B.D(p,B.P(10,11)) select p;
      OrderClick("Missile",targets.First());
     }
     else if(args[1]=="rescue")RescueRun(int.Parse(args[0]));
     else if(args[1]=="goal")Go(game.J.points[game.J.progress]);
     else if(args[1]=="sneak")Go(game.J.data,true);
     else if(args[1]=="plans")Go(game.J.data);
     else if(args[1]=="cache")Go(game.J.cache);
     else if(args[1]=="home"){
      var cost=B.Paths(U,B.N*2,true).cost;
      Go(Enumerable.Range(0,B.N).Where(p=>B.zone[p]&&game.SeenAt(p)==null).OrderBy(p=>cost[p]).First(),false,true);
     }
     else OrderClick(args[1],args.Length==4?B.P(int.Parse(args[2])-1,int.Parse(args[3])-1):-1);
    }
    Describe();
   }
   if(trial&&script.EndsWith(",depart"))Require(O.screen=="report"&&S.phase=="won"&&O.evac.Count==4&&T.research==9,"trial rescue and evacuation");
   if(recover&&script.EndsWith(",depart"))Require(O.screen=="report"&&O.delivered&&T.research==(seed==2?2:O.discoveriesMade),"research recovery");
   if(O.screen=="report"){
    int research=T.research;report.WriteLine("Research projects online "+research+" / gained "+O.discoveriesMade);
    Snap("Debrief");report.WriteLine(O.result+" / "+O.evac.Count+" extracted / "+O.remaining+" enemies left");
    Press(W-402,H-60);Require(O.screen=="bay","return to ship");Snap("Crew");
    Press(W-336,106);Require(O.screen=="muster","service record access");Snap("Service");
    Press(W-133,H-55);Require(O.screen=="bay","records exit");
    if(game.Incident>=0){
     var card=Game.Deck[game.Incident];
     Press(W-132,100);Require(modal=="incident","incident open");Snap("Offer");
     Press(W/2-80,H/2+209);Require(modal==""&&game.Incident>=0,"incident defer");
     Press(W-132,100);
     int pick=game.Refusal(card.choices[0])==""?0:1;
     if(game.Recovery(card.choices[pick])=="No recovery needed"&&game.Refusal(card.choices[1-pick])=="")pick=1-pick;
     Press(W/2+129,H/2-20+91*pick);Snap("Order");
     Press(W/2+325,H/2+209);Require(T.decisions.Count==1&&game.Incident<0,"response");
     Snap("Signed");Press(W/2+325,H/2+209);research=T.research;
     string saved=Files.Json.Serialize(T.decisions);
     Press(W-176,32);Press(W/2+161,H/2+77);
     Require(saved==Files.Json.Serialize(T.decisions)&&game.Incident<0,"incident reload");
     Press(W-132,100);Require(O.screen=="decisions","orders");
     Snap("Logbook");Press(W-133,H-55);
     report.WriteLine("Ship order / "+card.title+" / "+T.decisions[0].order+" / "+T.decisions[0].effects);
    }
    Press(109,H-62);Require(O.screen=="archive","memory wall");
    Press(456,H-62);Require(modal=="recollection","past report");Snap("AfterAction");
    Press(W/2+227,H/2+178);Press(W-131,H-61);Require(O.screen=="bay","crew after report");
    if(T.archive.Count>0){
     Press(552,H-65);Require(O.screen=="contacts","contact file");Snap("Intel");
     var seen=Game.Families.SelectMany(f=>f).Where(T.archive.ContainsKey).ToList();int n=seen.FindIndex(id=>game.kit.roles[id].tier==2);if(n>=0){Press(98+n/13*236,113+n%13*43);Require(contact==n,"tank dossier");Snap(seen[n]);}
     Press(124,H-51);Require(O.screen=="bay","return to crew");
    }
    Press(340,H-57);Require(O.screen=="technology","technology page");Snap("Research");Press(99,H-58);
    Press(W-176,32);Require(modal=="load","resume");Press(W/2+161,H/2+77);
    Require(modal==""&&O.screen=="bay"&&O.number==2&&T.research==research,"checkpoint");report.WriteLine("Post-mission load returned to assignment 2.");
   }
   CaptureEnd(dir);report.WriteLine(clicks+" interface clicks");
   File.WriteAllLines(Path.Combine(dir,"log.txt"),T.journal.Any()?T.journal.First().log:S.events);
  }
 }
}
