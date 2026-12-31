using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
namespace BattleClones {
 public partial class Table {
  void Capture(string file,int width=1366,int height=768,bool keepFlash=false){
   if(!keepFlash)flash=null;notice="";
   var scene=new DrawingVisual();RenderOptions.SetBitmapScalingMode(scene,BitmapScalingMode.HighQuality);using(var dc=scene.RenderOpen())Draw(dc,width,height);
   var bmp=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
   bmp.Render(scene);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bmp));
   using(var stream=File.Create(file+".png"))encoder.Save(stream);
  }
  // Static release illustration. This only runs during the desktop checks.
  void SurveySheet(string dir){
   const int width=1800,height=1512;
   var scene=new DrawingVisual();RenderOptions.SetBitmapScalingMode(scene,BitmapScalingMode.HighQuality);
   var previous=d;
   using(var dc=scene.RenderOpen()){
    d=dc;Box(0,0,width,height,"0C1217");
    for(int i=0;i<9;i++){
     var site=game.maps[9+i];int x=i%3*600+12,y=i/3*504+12;
     Image(site.floor,x,y,576,432);
     Txt((i+10).ToString(),x,y+443,23,amber,"mono");
     Txt(site.name.ToUpperInvariant(),x+53,y+443,22,white,"title");
     Txt(game.front.interiors.Contains(i+9)?"INTERIOR":"SURFACE",x+477,y+446,18,mint,"mono");
    }
    d=previous;
   }
   var bmp=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);
   bmp.Render(scene);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
   using(var f=File.Create(dir+"New-Frontiers.png"))png.Save(f);
  }
  void Require(bool ok,string message){if(!ok)throw new Exception(message);}
  void ClickAt(double x,double y){
   var t=buttons.LastOrDefault(b=>b.Item1.Contains(new Point(x,y)));
   Require(t!=null,"button "+x+" "+y);t.Item2();
  }
  void ConfirmNew(){
   if(modal=="fresh"){Capture(testFolder+"NewWatch");ClickAt(W/2+160,H/2+82);}
   Require(modal=="","watch confirmation "+modal+" "+saveError);
  }
  string testFolder;
  void CheckInitiative(){
   if(S.phase!="pack")return;
   Require(modal=="initiative","mandatory initiative");var prior=Files.Json.Serialize(S);
   Cancel();EnemyStep();Require(Files.Same(prior,S)&&modal=="initiative","initiative interlock");
   if(!File.Exists(testFolder+"Initiative.png")){Capture(testFolder+"Initiative");ClickAt(W/2,H/2+80);}else Acknowledge();
   Require(modal=="","acknowledge");
  }
  void Locked(){
   Require(!CanRecord,"not locked "+O.screen);
   string saved=File.ReadAllText(Files.Slot("watch")),live=Files.Json.Serialize(S);
   Save("manual");RequestLoad("watch");LoadRecord();
   Require(modal==""&&saved==File.ReadAllText(Files.Slot("watch"))&&Files.Same(live,S),"checkpoint bypass");
  }
  void Restore(){
   var before=Files.Json.Serialize(S);RequestLoad("watch");Require(modal=="load","restore dialog "+modal+" "+saveError);LoadRecord();
   Require(modal==""&&Files.Same(before,S),"checkpoint mismatch "+O.screen+" "+saveError);
  }
  void VerifySteel(string dir){
   Proceed();Require(T.archive.Count==0,"fresh files");
   O.number=5;
   foreach(string key in Game.Families.SelectMany(f=>f))T.archive[key]=new[]{1,0,0};
   Capture(dir+"Shipboard");ClickAt(W-122,104);Require(modal=="incident","incident entry");Capture(dir+"Incident");Cancel();
   Capture(dir+"Shipboard");ClickAt(558,H-64);Require(O.screen=="contacts","archive entry");
   for(int i=0;i<36;i++){
    contact=i;var surface=new DrawingVisual();using(var context=surface.RenderOpen())Draw(context,1366,768);
   }
   contact=35;Capture(dir+"Hostiles");ClickAt(108,H-53);
   T.research=5;Lab();Capture(dir+"MidTour");ClickAt(155,397);Capture(dir+"Psycho");
   Require(game.Online(Game.Incendiaries),"incendiary unlock");Cancel();O.screen="kit";bio=0;
   Capture(dir+"Kit");ClickAt(W-312,283);Capture(dir+"Armoury");ClickAt(W/2,H/2+162);
   Require(game.Primary(0)=="psycho","shotgun choice");
   O.special[1]="flamer";O.special[2]="shotgun";O.chosen=new[]{true,true,true,true,false,false};
   Require(game.Prepare(),"deploy new weapons");O.screen="";O.job.landing="Contested";Home();game.Deploy();
   S.phase="squad";S.round=1;modal="";game.alerts.Clear();banner=null;
   foreach(var v in game.Squad)v.ap=2;
   var a=S.units[1];var z=game.Pack.First();
   var cells=Enumerable.Range(0,B.N).Where(q=>q%B.W>=5&&q%B.W<26&&q/B.W>=7&&q/B.W<=17);
   int start=cells.First(q=>Enumerable.Range(0,7).All(k=>!B.Solid(q+k)&&game.At(q+k)==null&&B.Physical(q,q+k)>=0)&&!B.Solid(q+6+B.W)&&game.At(q+6+B.W)==null&&B.Physical(q,q+6+B.W)>=0);
   a.pos=start;z.pos=start+4;z.hidden=false;z.buried=0;z.hp=60;z.max=60;z.stats["Control"]=0;
   S.units[2].pos=start+6+B.W;B.Index(S);game.UpdateSight();Select(1);zoom=1.17;cx=start%B.W+3;cy=start/B.W+1;
   Choose("Fire");Tap(z.pos);Require(pending!=null&&pending.info.Contains("DANGER"),"danger");
   Capture(dir+"Cone");Commit();Require(a.Gun.rounds==9&&flash!=null&&flash.weapon=="flamer","flame action");
   flashEnd=DateTime.UtcNow.AddMilliseconds(duration*.48);Capture(dir+"Flame",1366,768,true);
   Select(2);Choose("Spread");Tap(z.pos);Require(pending!=null,"spread control");Capture(dir+"Spread");Cancel();
   game.Suit(a);a.ap=2;Select(1);Choose("Jet");zoom=.52;cx=18;cy=13;
   int land=Enumerable.Range(0,B.N).First(p=>B.D(start,p)==12&&game.At(p)==null&&game.Preview(a,"Jet",p).Valid);
   Tap(land);Capture(dir+"Jump");Commit();Require(a.pos==land&&a.jet,"jump landing");
   flashEnd=DateTime.UtcNow.AddMilliseconds(duration*.51);Capture(dir+"Flight",1366,768,true);
   a.burn=1;a.ap=1;Select(1);Choose("Extinguish");Capture(dir+"Burn");Require(pending!=null,"extinguish control");Commit();
   banner=null;game.alerts.Clear();O.job.distress=new Wave{enabled=true};game.StopSignal();Capture(dir+"Silenced");
   Require(banner!=null&&banner[0].Contains("SILENCED"),"link announcement");
   banner=null;O.job.response=new Wave{enabled=true,round=2};game.PatrolEnd();Capture(dir+"Alarm");
   Require(banner!=null&&banner[0].Contains("RESPONSE"),"alarm announcement");
   foreach(string name in new[]{"flame","jets","buck","psycho","volley"}){
    PlayCue(name);var bytes=sounds[name];Require(bytes.Length>4000&&BitConverter.ToInt32(bytes,40)==bytes.Length-44,"audio "+name);
   }
  }
  void VerifyResearch(string dir){
   New(2);BeginWatch("patrol");ConfirmNew();Capture(dir+"Quick");ClickAt(W-460,H-57);Proceed();
   T.research=5;O.screen="kit";bio=0;int initial=game.Price;
   Capture(dir+"Equipment");ClickAt(W-280,327);Capture(dir+"Sidearms");ClickAt(W/2,H/2-36);
   Capture(dir+"Pistol");ClickAt(W-280,460);Capture(dir+"Grenades");ClickAt(W/2,H/2-106);
   Require(O.grenadier[0]&&O.incendiary[0]&&!O.incendiary[1]&&game.Price==initial+2,"pistol and incendiary issue");
   Capture(dir+"FireKit");Proceed();Require(O.screen=="drop","incendiary drop");Restore();Proceed();
   O.job.landing="Contested";Home();game.Deploy();S.phase="squad";S.packFirst=false;S.round=1;modal="";game.alerts.Clear();banner=null;
   var a=S.units[0];a.ap=2;
   Require(a.kit.incendiary&&a.kit.LooseOrLoaded==4&&a.kit.guns[1].id=="grenadier","issued equipment saved");
   int p=Enumerable.Range(0,B.N).Where(q=>B.D(a.pos,q)>=7&&B.D(a.pos,q)<=11&&game.Preview(a,"Launch",q).Valid).OrderByDescending(q=>B.D(a.pos,q)).First();
   a.kit.slot=1;Select(0);zoom=.81;cx=(a.pos%B.W+p%B.W)*.5;cy=(a.pos/B.W+p/B.W)*.5;
   Choose("Launch");Tap(p);Require(pending!=null&&pending.weapon=="incendiary","pistol targeting");
   Capture(dir+"FirePreview");Commit();Require(B.activeFire>0&&a.Gun.rounds==0,"ignition");
   Select(1);Capture(dir+"GroundFire");
   T.research=7;a.ap=2;O.job.data=a.pos;game.TakeCache(a,true);O.job.kind="Defend";O.job.next=null;O.triggered=true;game.Resolve(false);
   Require(O.delivered&&O.discoveriesMade==2&&T.research==9,"double unlock via report");
   Capture(dir+"Breakthrough");Proceed();Proceed();Require(O.screen=="bay","return to crew");Lab();Capture(dir+"Completed");ClickAt(184,446);Capture(dir+"Surgery");
   Require(projectIndex==Game.SurgeryTech&&game.FindPlans()<0&&game.Surgery(bio,"Subdermal")=="","surgery and capped research");
   int lp=O.lp;ClickAt(W-463,582);Capture(dir+"ConfirmSurgery");ClickAt(W-463,582);
   Require(O.lp==lp-3&&T.seats[bio].implants.Contains("Subdermal"),"install unlocked implant");
   Capture(dir+"Implant");Restore();
  }
  void VerifyFrames(string dir){
   SuitTrials();
   Require(game.Suits==2&&game.Price==10&&game.FindPlans()==-1,"trial setup");
   Capture(dir+"SuitTrials");ClickAt(W-230,369);Capture(dir+"PoweredInfantry");
   ClickAt(W/2+114,H/2);Require(O.frames[0]==Rig.Shadow&&game.Price==8,"replace X55 with Shadow");
   Capture(dir+"Change");ClickAt(138,366);Capture(dir+"Third");ClickAt(W-230,369);Capture(dir+"Limit");
   ClickAt(W/2-410,H/2);Require(modal=="equipment"&&O.frames[2]==0,"third pilot blocked");Cancel();
   Capture(dir+"Reserve");ClickAt(135,213);Capture(dir+"Shadow");ClickAt(W-250,326);Capture(dir+"BuiltIn");Cancel();
   Proceed();Require(O.screen=="drop","frame checkpoint");Restore();Proceed();
   Require(S.units[0].rig==Rig.Shadow&&S.units[1].rig==Rig.Medic&&S.units[0].max==14,"pilot restore");
   game.Deploy();S.phase="squad";modal="";banner=null;game.alerts.Clear();
   var a=S.units[0];var m=S.units[1];a.ap=m.ap=2;
   Select(0);zoom=1.16;cx=6;cy=20;
   Choose("Cloak");Commit();Require(a.cloaked&&a.charges==1,"cloak");
   Capture(dir+"Cloaked");Choose("Sneak");Capture(dir+"SilentApproach");Cancel();
   a.hp-=6;m.pos=Enumerable.Range(0,B.N).First(q=>B.Adj(m,q,a)&&B.Fit(m,q,true)>0);B.Index(S);
   Select(1);Choose("Dispense");Tap(a.pos);Require(pending!=null&&pending.key=="Dispense","dispense target");
   Capture(dir+"Dispenser");Commit();Require(a.hp>8&&m.charges==4&&m.ap==1,"stimgel dispenser");
   SuitTrials();game.SelectSuit(1,Rig.Grunt);Proceed();Restore();Proceed();game.Deploy();S.phase="squad";modal="";banner=null;game.alerts.Clear();
   a=S.units[0];m=S.units[1];a.ap=m.ap=2;Select(0);Choose("Shield");Commit();
   Require(a.shield&&a.charges==1,"shield button");zoom=.88;cx=8;cy=18;
   int target=Enumerable.Range(0,B.N).Where(q=>B.D(a.pos,q)>=6&&B.D(a.pos,q)<=11&&game.Preview(a,"Missile",q).Valid).OrderBy(q=>Math.Abs(q%B.W-9)+Math.Abs(q/B.W-14)).First();
   Choose("Missile");Tap(target);Capture(dir+"Missile");Commit();
   Require(a.missileFired&&a.kit.guns[1].rounds==1&&O.grenades==0,"missile action");
   Select(1);m.hp-=5;m.ap=0;Choose("Inject");Capture(dir+"Injector");ClickAt(bw-65,H-141);
   Require(m.hp>m.max-5&&m.charges==1&&m.ap==0,"free injector after last action");
  }
  void VerifyWatch(string dir){
   // Staged end-of-tour data uses the actual deployment, settlement and checkpoint path.
   New(13);BeginWatch("patrol");ConfirmNew();Capture(dir+"Watch");ClickAt(W-460,H-57);Proceed();
   for(int n=1;n<=20;n++){
    if(game.Incident>=0){
     if(n==5){
      Capture(dir+"Bay");ClickAt(W-122,104);Capture(dir+"Event");
      ClickAt(W/2+60,H/2-15);Capture(dir+"Choice");ClickAt(W/2+285,H/2+210);
      Capture(dir+"Resolution");Require(T.decisions.Last().number==n,"incident decision");
      ClickAt(W/2+295,H/2+210);Restore();Require(game.Incident<0,"signed");
     }else if(!game.Respond(1))game.Respond(0);
    }
    for(int i=0;i<6;i++){
     var seat=T.seats[i];var l=seat.line;
     if(seat.lost)game.Replace(i);
     if(game.Eligible(seat))game.Promote(i,l.improved.Count,game.Options(l).First());
    }
    game.Recommend();
    O.chosen=new[]{true,true,true,true,n%2==0,n%3==0};
    O.screen="brief";Proceed();if(n==20)Capture(dir+"LastKit");
    Proceed();Require(O.screen=="drop","tour drop "+n);
    for(int leg=0;leg<2;leg++){
     O.screen="";game.Deploy();S.phase="squad";S.packFirst=false;
     var lead=game.Squad.First();
     foreach(var foe in game.Pack.Take(3).ToArray()){foe.seen=true;foe.buried=0;game.Damage(foe,300,lead,true,true,2);}
     if(n==6&&leg==0)game.Squad.Last().pos=game.J.starts[0];
     if(n%4==0)game.Squad.ElementAt(1).line.stabilized++;
     if(game.J.data>=0&&n%2==1){O.plan=T.research;O.courier=lead.id;}
     game.J.kind="Defend";O.triggered=true;O.cache=n%3==0;game.Resolve(false);
     if(O.screen=="report")break;
    }
    Require(O.screen=="report","tour settlement "+n);
    if(n==10){Proceed();Capture(dir+"Milestone");}
    if(n==20 && T.won==20)Capture(dir+"FinalDebrief");
    DockShip();
   }
   Require(O.screen=="ending"&&T.ending=="Tour complete","ending");
   Restore();Capture(dir+"Results");ClickAt(W-633,584);Require(O.screen=="muster","service");
   Capture(dir+"Honours");ClickAt(171,231);Capture(dir+"MedicRecord");ClickAt(312,H-58);
   Capture(dir+"Decisions");ClickAt(171,145);Capture(dir+"EarlierOrder");
   ClickAt(W-154,H-53);Require(O.screen=="ending","log exit");Capture(dir+"WideResults",1920,1080);
   ClickAt(W-210,585);Require(O.screen=="archive","wall");Capture(dir+"Wall");
   ClickAt(485,H-54);Capture(dir+"Remember");Cancel();
   New(32);BeginWatch("patrol");ConfirmNew();Capture(dir+"RecallRoster");ClickAt(W-460,H-57);Proceed();
   for(int n=1;n<=7;n++){
    game.Recommend();Require(game.Prepare(),"recall manifest");
    O.screen="";game.Deploy();S.phase="squad";O.triggered=false;
    game.Resolve(false);DockShip();
   }
   Require(T.ending=="Seven failures"&&O.screen=="ending","failed tour review");
   Restore();Capture(dir+"Recall");
  }
  public void Verify(string dir){
   dir=Path.GetFullPath(dir)+Path.DirectorySeparatorChar;testFolder=dir;
   using(var output=new StreamWriter(dir+"verification.txt")){
    output.AutoFlush=true;
    New(46);Capture(dir+"Title");ClickAt(140,H-81);ConfirmNew();
    Require(O.screen=="builder","builder");Capture(dir+"Builder");
    double x=W-592;
    ClickAt(x+23,273);EnterText("Mira");ClickAt(x+250,269);EnterText("Thorne");
    ClickAt(x+275,400);Capture(dir+"Role");ClickAt(x+21,600);ClickAt(W-139,H-58);
    Require(O.screen=="builder"&&T.seats[0].line.stats.Sum()==7,"block unassigned die");
    ClickAt(x+322,600);Capture(dir+"Custom");
    Require(T.seats[0].line.stats.SequenceEqual(new[]{2,4,2}),"allocate eight dice");
    Require(T.seats[0].line.first=="Mira"&&T.seats[0].line.last=="Thorne"&&T.seats[0].line.role=="Tech"&&T.seats[0].hp==10,"custom name and role");
    ClickAt(135,274);Capture(dir+"Names");ClickAt(W-94,270);var rolled=T.seats[1].line.first;
    ClickAt(W-139,H-58);Capture(dir+"Review");Require(O.screen=="course","review");
    ClickAt(W-220,H-60);Require(O.screen=="builder","return to edit");Capture(dir+"Edit",1920,1080);
    ClickAt(W-130,H-63);Proceed();Capture(dir+"Crew");Restore();
    Require(T.seats[0].line.stats.SequenceEqual(new[]{2,4,2})&&T.seats[1].line.first==rolled&&T.seats[0].line.role=="Tech","checkpoint crew");
    output.WriteLine("PASS custom squad, roles, roll name, edit, start and restore");
    ClickAt(341,H-57);Capture(dir+"Technology");Require(!game.Online(0)&&!game.Online(1),"unresearched");
    ClickAt(99,H-58);Proceed();Capture(dir+"Briefing");Proceed();
    O.chosen=new[]{true,true,true,true,false,false};bio=0;Capture(dir+"Manifest");
    ClickAt(W-120,596);Capture(dir+"Sentry");
    ClickAt(W-736,283);Capture(dir+"Auxiliary");ClickAt(W/2,H/2+246);
    Require(O.extra[1]==7,"smoke issue");Capture(dir+"SmokeIssue");Proceed();
    Require(O.screen=="drop"&&game.Squad.First().kit.packed.Count==1&&S.units[2].kit.gear=="Tech kit","per-Tech options");
    Restore();Proceed();O.job.landing="Covert";
    O.job.patrol=new Wave{enabled=true,round=5};O.job.response=new Wave{enabled=true};
    O.job.distress=new Wave{enabled=true};O.job.jammer=true;
    O.job.relay=B.P(18,12);O.job.data=B.P(12,11);
    Deploy();Locked();
    Require(!game.Menu(U).Contains("Throw")&&U.kit.loaded==2,"Tech has loaded grenades only");
    Capture(dir+"FieldKit",1920,1080);Capture(dir+"Response");
    var oldZoom=zoom;double oldX=cx,oldY=cy;zoom=1.02;cx=13;cy=10;Capture(dir+"Closeup");zoom=oldZoom;cx=oldX;cy=oldY;
    Require(game.Inserting&&U.kit.packed.First().hold,"covert held sentry");
    Capture(dir+"Infiltration");ClickAt(bw-292,86);Require(noiseView,"noise overlay");
    int move=Enumerable.Range(0,B.N).First(q=>game.Preview(U,"Move",q).Valid);
    Tap(move);Capture(dir+"Noise");Cancel();noiseView=false;
    Choose("Sneak");Capture(dir+"Sneak");Cancel();
    ShowModal("help");Capture(dir+"Help");ClickAt(W/2+200,H/2-301);Capture(dir+"Stealth");ClickAt(W/2-160,H/2-301);Capture(dir+"SteelGuide");ClickAt(W/2,H/2-301);Require(scroll==3,"armour guide");Capture(dir+"HeavyGuide");ClickAt(W/2+286,H/2-301);Require(scroll==4,"suit guide");Capture(dir+"SuitGuide");Cancel();
    Select(1);Require(U.kit.smoke==2,"two smoke issued");Choose("Smoke");Tap(U.pos);Commit();Capture(dir+"Smoke");
    Require(B.smoke[U.pos]>=2&&U.kit.smoke==1,"smoke committed");
    game.J.insertion=3;
    foreach(var enemy in game.Pack){enemy.stats["Command"]=20;enemy.ap=0;}
    End();foreach(var z in game.Pack)z.ap=0;
    EnemyStep();Require(S.phase=="pack"&&S.round==1&&modal=="initiative","contact during patrol");
    CheckInitiative();Locked();
    output.WriteLine("PASS 8-dice allocation, hidden landing, hold fire, noise preview, patrol timeout and mandatory initiative");
    S.phase="squad";S.packFirst=false;S.units[0].ap=1;Select(0);O.job.data=U.pos;
    Capture(dir+"LowAP");ClickAt(bw+140,595);Require(pending==null&&O.plan<0&&U.ap==1,"no plans below 2 AP");
    U.ap=2;Select(0);
    Capture(dir+"Pickup");ClickAt(bw+140,595);Require(pending!=null&&pending.key=="Plans","plan selection");
    Commit();Require(O.plan==0&&!O.cache,"independent field plans");
    Require(game.FindPlans()<0&&O.courier==S.units[0].id,"picked-up plans cleared from field");
    Select(1);U.ap=2;game.Noise(U.pos,16);Select(1);
    Require(O.job.response.round==3&&O.job.patrol.round==5&&game.LinkLive,"all three channels");
    Capture(dir+"Reinforcements");ClickAt(W-256,29);Require(modal=="ops","wave details");Capture(dir+"Orders");Cancel();
    O.job.kind="Defend";O.job.next=null;O.triggered=true;O.grenades=6;U.kills=4;
    T.seats[0].line.stress=S.units[0].line.stress=2;game.Resolve(false);
    Require(S.units[0].stressRoll>0&&T.seats[0].line.stress==S.units[0].line.stress,"recovery in debrief");
    Capture(dir+"Report");Require(O.delivered&&O.grenadeCost==2&&O.screen=="report","cost and delivery");
    Proceed();Proceed();Capture(dir+"Returned");Require(game.Online(0),"automatic breakthrough");
    output.WriteLine("PASS deployment gear, checkpoint, tactical lock, plans, two smoke issue, three wave indicators and debrief");
    New(47);Capture(dir+"Resume");ClickAt(390,H-82);Require(modal=="load","resume dialog");LoadRecord();Require(O.screen=="bay"&&O.number==2,"resume campaign");
    New(48);Capture(dir+"Menu");ClickAt(600,H-82);Capture(dir+"Tutorial");Require(!game.Campaign&&O.screen=="brief","tutorial briefing");
    Proceed();Proceed();Require(O.screen=="drop"&&game.Pack.Count()==12,"tutorial deployment");Restore();
    New(49);RequestLoad("watch");LoadRecord();Require(game.Campaign&&O.number==2,"tutorial must preserve patrol");
    New(50);BeginWatch("patrol");ConfirmNew();Capture(dir+"Default");ClickAt(W-460,H-57);
    Require(T.seats[0].line.first=="Ralph"&&O.screen=="course","quick default crew");
    output.WriteLine("PASS resume, tutorial isolation and quick roster");
    VerifySteel(dir);VerifyResearch(dir);
    output.WriteLine("PASS grenade pistol, per-clone incendiaries, restored manifest, ground fire, double breakthrough and surgery");
    output.WriteLine("PASS weapon picker, coverage and live effects, jets, fire, notices, nine projects, ship incidents and all 36 intelligence files");
    New(47);Capture(dir+"Patrol");ClickAt(140,H-81);ConfirmNew();Capture(dir+"NewCrew");ClickAt(475,H-57);
    Require(O.screen=="course"&&game.J.tank>=0,"Kestrel");
    Proceed();Proceed();Proceed();Proceed();Require(O.screen=="drop","APC drop");
    Capture(dir+"APCBrief");Proceed();Capture(dir+"CrewAssignment");
    ClickAt(bw+104,118+3*82);Capture(dir+"SelectHeavy");ClickAt(637,H-48);
    Require(game.DropCrew()[0].role=="Heavy","assign APC driver");
    Capture(dir+"NewDriver");ClickAt(831,H-48);Require(game.DropCrew()[1].role=="Heavy","swap to gunner");
    Capture(dir+"NewGunner");ClickAt(W-162,H-46);Require(game.Crew("Gunner").role=="Heavy","crew embarked");
    output.WriteLine("PASS Heavy Contact opener, driver, seat exchange and mounted gunner");
    VerifyFrames(dir);
    output.WriteLine("PASS suit trials, two slots, equipment swap, checkpoint, Shadow cloak, Medic treatment, Starhammer shield and missile, free Grunt injection");
    MetalTrials();Lab();Capture(dir+"Battlemechs");ClickAt(170,555);Require(projectIndex==Game.Vehicles,"Project 08");
    Capture(dir+"HeavyVehicles");O.screen="kit";Capture(dir+"HeavyManifest");
    ClickAt(W-776,108);Require(modal=="motor"&&O.asset=="Goliath","motor pool");Capture(dir+"HeavyMetal");
    for(int f=0;f<8;f++)ClickAt(W/2+489,H/2+269);
    Require(game.J.heavy=="SiegeWalker","cycle 8 opponents");
    ClickAt(W/2+125,H/2+186);Require(O.asset=="Manticore","choose Manticore");
    T.seats[0].hp=2;int bank=O.lp;Capture(dir+"Medbay");ClickAt(W-109,172);
    Require(O.lp==bank-1&&T.seats[0].hp==game.Maximum(T.seats[0].line),"restore HP");Restore();
    Require(O.asset=="Manticore"&&O.lp==bank-1,"trial checkpoint");
    Proceed();Capture(dir+"MetalBrief");Proceed();Capture(dir+"Pilot");
    Require(game.DropCrew().Length==1,"pilot");ClickAt(W-162,H-46);
    Require(game.Crew("Driver")!=null&&game.Crew("Gunner")==null,"solo mech");
    output.WriteLine("PASS Heavy Trials selector, eight targets, medbay, Manticore checkpoint and pilot");
    int[] patrolSeeds={13,9,5,15,7,124,3,32,24};
    for(int i=0;i<patrolSeeds.Length;i++){
     int id=i+9;
     New(patrolSeeds[i]);BeginWatch("patrol");ConfirmNew();Capture(dir+"Roster");ClickAt(W-460,H-57);
     Require(O.screen=="course"&&game.J.site==id,"survey "+id);
     Proceed();Proceed();Capture(dir+"Survey"+id);
     Require(O.screen=="brief","briefing "+id);
     Proceed();Proceed();Require(O.screen=="drop","manifest "+id);
     Restore();Proceed();Require(game.J.site==id&&game.m==game.maps[id],"restored site "+id);
     Capture(dir+"Site"+id,1920,1080);
     Deploy();CheckInitiative();Locked();
     output.WriteLine("PASS "+game.m.name+" / patrol "+patrolSeeds[i]+" / briefing, checkpoint, deployment and initiative");
    }
    SurveySheet(dir);
    VerifyWatch(dir);
    output.WriteLine("PASS Long Watch orders and archive, 20 staged assignments, restored results, commendations and ship log");
    output.WriteLine("PASS");
   }
  }
 }
}
