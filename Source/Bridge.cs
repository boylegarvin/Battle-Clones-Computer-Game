using System;
using System.Linq;
namespace BattleClones {
 public partial class Table {
  bool Support{get{return game.Outdoor&&(!game.Field||O.job.forecast!=1);}}
  string LandingCall{get{
   if(O.number==20)return "Six ships. Stay on that pad until the last one clears the tower.";
   if(O.job.enemies.Contains("Vitarch"))return "A Vitarch. If you hear me ordering you into the open, check the channel.";
   if(T.spare<4)return "The last tanks are running dry. Count heads before you lift.";
   if(O.job.visited>0)return "The survey is ours. The tracks between the buildings are new.";
   return game.front.voices[O.voice];
  }}
  string PriorVisit(){
   for(int i=O.number-2;i>=0;i--)if(T.route[i].site==O.job.site){
    var e=T.journal[i];
    var lost=e.crew.FirstOrDefault(v=>v.status=="Left behind"||v.status=="KIA");
    var lead=e.crew.OrderByDescending(v=>v.kills).First();
    string tempo="";
    return "Drop "+e.number+" • "+(lost==null?lead.name+" logged "+lead.kills+" kills here.":lost.name+" was lost here.")+tempo;
   }
   return Intel;
  }
  string Alarm{get{
   if(O.number==20&&O.job!=null)return O.triggered? "Six transports clear. Get everyone aboard.":new[]{"Flight One at the gate. Hold the pad.","One clear. The medical flight is loading.","Two away. The school convoy has arrived.","Three clear. North gate is giving way.","Four away. Bring the ground crews in.","Last ship on the pad. Keep them back."}[Math.Min(5,O.job.progress)];
   return game.WaveSummary();
  }}
  string Intel{get{
   if(O.job.tank>=0)return "Shock cannon hits can stun the crew. The tank can also fire one extra machine gun burst each round at movement ending within twelve squares. Target it with Salvo and the anti-materiel rifle.";
   if(O.job.enemies.Contains("Vitarch"))return "Vitarch Overseer. Mind Lash pierces armour. Break line of sight.";
   switch(O.job.faction){
    case "Convergence":return "Purifiers ignore cover with plasma. Damage them every round to stop self-repair.";
    case "Lamentarii":return "Wights regenerate and drain Command within three spaces. Their rifles weaken survivors.";
    case "Vitarch":return "A Vitarch is directing the pack. Mind Lash pierces armour within ten squares and can stun.";
    case "Star Spiders":return "Star Spiders bleed acid. Arachnopedes burst on death. Keep three squares clear.";
    default:return "Break the pack apart and watch for straight Raptor pounces.";
   }
  }}
  void Track(double x,double y,double width){
   double stride=width/20;
   for(int i=0;i<20;i++){
    string color=i<T.journal.Count?(T.journal[i].result=="Mission complete"?mint:red):i==O.number-1?amber:line;
    Box(x+i*stride,y,stride-4,6,color);
    if(i==0||i==5||i==10||i==15||i==19)Txt((i+1).ToString("00"),x+i*stride,y+12,13,soft,"mono");
   }
  }
  void FrameDialog(){
   double x=W/2-330,y=H/2-160;Box(0,0,W,H,"CC080D14");Box(x,y,660,320,panel,line);
   Image("frame.png",x+18,y+32,184,200);
   Txt("Grunt-X4 infantry suit",x+224,y+25,26,amber,"title");
   Txt("Fabrication costs 12 LP once. Issue one suit on outdoor assignments for 4 LP. Gain 3 HP, armour, a 12-square jump, extra gel, two frags and a flamer in place of the sidearm.",x+224,y+81,17,white,"normal",395,false,true);
   Button(x+26,y+249,173,44,"CANCEL",Cancel);
   Button(x+236,y+249,385,44,"RESEARCH   /   12 LP",()=>{Cancel();if(game.Project())Save("auto");else Notify("Insufficient LP");},true);
  }
  void PatrolScene(){
   bool end=O.screen=="ending",start=O.screen=="course",drop=O.screen=="drop";
   double w=W-600;
   Cover(end?(T.ending=="Tour complete"?"cloneseatingsupper.jpg":"memorywall2.jpg"):start?"mentorclasscruiser.jpg":game.m.floor,0,68,w,H-68);
   Shade(0,H-300,w,300,"00071015","FF071015",90);
   if(!start&&!end){
    Box(24,91,360,38,"F411171C");
    Txt("UCMC  /  SURVEY "+O.number.ToString("00"),38,101,16,mint,"mono",165);
    Box(209,99,1,22,line);
    Txt(O.job.visited>0?"REVISIT":"FIRST LANDING",226,101,16,white,"mono",150);
    if(O.number==20)Image("shuttle.png",w/2-82,H/2-120,164,180);
   }
   Txt(start?"FRONTIER PATROL":end?"END OF WATCH":game.m.name.ToUpperInvariant(),30,H-158,36,white,"title",w-40);
   Txt(O.ship.ToUpperInvariant()+"     /     WATCH "+S.seed+"     /     "+T.won+" WON   "+T.failed+" LOST",32,H-106,16,mint,"mono");
   Track(33,H-65,w-70);
   Box(w,68,600,H-68,panel);Box(w,68,4,H-68,amber);double x=w+36;
   Txt("MENTOR   /   "+Mentor.ToUpperInvariant()+"    •    "+(start?D.voices[O.voice].ToUpperInvariant():game.ActName),x,102,15,amber,"mono",540);
   Txt(start?"Commission crew":end?T.ending:O.number==20?"Last Flight Out":game.BossStage?"II   /   "+O.job.title:game.Transfer?"I   /   "+O.job.title:O.job.title,x,137,30,white,"title");
   if(start){
    Txt("Win at least 14 of 20 assignments including the final evacuation. Seven failures or fewer than four available bodies ends the tour.",x,205,18,white,"normal",520,false,true);
    Txt("18 SPARES     /     120 LP     /     "+(T.opener?"COLONY DUST FIRST":"GENERATED OPENING"),x,303,16,mint,"mono");
    for(int i=0;i<6;i++){
     var l=T.seats[i].line;double a=x+i%2*265,t=350+i/2*70;
     Portrait(new Unit{role=l.role,line=l},a,t,52,54);Txt(Game.Name(l),a+62,t+3,16,white,"bold",194);Txt(l.role,a+62,t+26,14,soft);
    }
    Txt("“"+game.front.voices[O.voice]+"”",x,573,17,amber,"normal",510,false,true);
    Button(x,H-86,270,47,"BEGIN TOUR   ›",Proceed,true);
    Button(x+288,H-86,210,47,"EDIT SQUAD",()=>{if(original==null)BuildCompany();else O.screen="builder";});return;
   }
   if(end){
    int dead=T.journal.Sum(e=>e.crew.Count(r=>r.status=="KIA"||r.status=="Left behind"));
    int originals=T.seats.Count(a=>!a.lost&&!a.line.id.StartsWith("new-"));
    int bonus=T.journal.Count(e=>e.earned>0);
    int rating=T.won*5+bonus*2+originals-dead;
    Txt(T.ending=="Tour complete"?"The last transport clears Kestrel. Mentor reads the roll slowly, leaving time for the living to answer.":"The patrol ends here. Mentor sends the names home before sending the official report.",x,197,19,white,"normal",514,false,true);
    Txt("SERVICE SCORE    /    "+rating,x,316,22,amber,"title");
    string[] rows={"Successful drops     "+T.won+" × 5","Bonus objectives     "+bonus+" × 2","Original active lines     "+originals+" × 1","Bodies lost     −"+dead,"Spare bodies     "+T.spare+"     /     LP remaining     "+O.lp};
    for(int i=0;i<rows.Length;i++)Txt(rows[i],x,370+i*41,17,soft,"mono");
    int spent=T.labSpent+T.journal.Sum(e=>e.spent)+(T.frames?12:0)+(T.ordnance?Dossier.projectCost:0);
    Txt("Issued + research   "+spent+" LP     /     Bodies used   "+(Dossier.spares-T.spare),x,578,16,mint);
    if(T.archive.Count>0)Button(x+232,607,206,38,"CONTACT FILES",()=>{contact=0;O.screen="contacts";});
    Button(x,607,218,38,"INDIVIDUAL EPILOGUES",()=>O.screen="muster");
    Button(x,H-86,218,46,"MEMORY WALL",()=>{page=T.journal.Count-1;O.screen="archive";});
    Button(x+235,H-86,255,46,"NEW WATCH",Proceed,true);return;
   }
   var j=O.job;
   if(j.apc>=0){
    double left=24,top=game.FindPlans()<0?139:235;
    Box(left,top,406,190,"F20E171D",line);Box(left,top,4,190,mint);
    Image("APC.png",left+12,top+14,100,69);
    Image("ShockTank.png",left+12,top+97,100,69);
    Txt("UCMC   /   COMBAT APC",left+119,top+12,16,mint,"title");
    Txt("10 Hull   •   armour 2/6   •   drive 8",left+119,top+36,14,white);
    Txt("Driver and gunner use their own AP.",left+119,top+57,14,soft);
    Line(left+14,top+86,left+390,top+86,line);
    Txt("NEXUS   /   SHOCK TANK",left+119,top+101,16,amber,"title");
    Txt("18 Hull   •   armour 3/5   •   watch 12",left+119,top+125,14,white);
    Txt("Free rifle and LATW on this drop.",left+119,top+146,14,soft);
   }
   Txt(drop&&!game.BossStage?Intel:j.hook,x,196,16,white,"normal",519,false,true);
   Txt(j.faction.ToUpperInvariant()+"   /   "+j.landing.ToUpperInvariant()+"   /   "+(Support?"ORBIT ONLINE":"BLACKOUT"),x,295,16,mint,"mono");
   Txt(game.TaskText,x,330,16,white,"normal",520,false,true);
   if(game.TestSite)Txt(game.Requirement,x,409,16,mint,"mono");
   Txt(O.number==20?"Waves after R1, R3 and R5 • last lift after R10.":Alarm,x,449,16,amber,"normal",516,false,true);
   Txt(game.Transfer?"+"+j.salvage+" LP   /   Next • "+game.maps[j.next.site].name+" • "+Game.ContactName(j.next.boss):game.BossStage?"STAGE 2   /   +"+j.salvage+" LP cache • 10 rounds":"Bonus   /   Tag the amber cache and win for +"+j.salvage+" LP.",x,511,16,soft,"normal",517);
   if(game.FindPlans()>=0){
    Box(24,139,360,86,"F011171C");Box(24,139,4,86,amber);
    Txt("TECH   /   "+Game.Projects[game.FindPlans()].ToUpperInvariant(),39,149,16,amber,"mono");
    Txt("Take plans for 2 AP and extract the carrier. The LP cache is a separate pickup.",39,174,15,white,"normal",330,false,true);
   }
   Txt(drop&&j.apc>=0?"Driver   /   "+game.DropCrew()[0].name+"     Gunner   /   "+game.DropCrew()[1].name+"\nUse Salvo against armour. Touch the mint zone with any part of the APC to extract everyone inside.":drop?"“"+LandingCall+"”":PriorVisit(),x,558,16,soft,"normal",510,false,true);
   Button(x,H-87,252,47,drop?"LAND   ›":"SELECT SQUAD   ›",Proceed,true);
   if(!drop)Button(x+267,H-87,217,47,"CREW",()=>O.screen="bay");
  }
 }
}
