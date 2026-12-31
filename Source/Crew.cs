using System;
using System.Linq;
namespace BattleClones {
 public partial class Table {
  int page,dieChoice,featChoice,ledgerPage,archiveRow;
  void DockShip(){
   if(!game.Dock())return;
   bio=Math.Max(0,Array.FindIndex(T.seats,a=>a.lost||game.Eligible(a)));
   page=T.journal.Count-1;flash=null;Home();Select(0);Save("auto");
  }
  void CrewBay(){
   double x=W-458;
   Txt("Ship’s company",30,90,35,white,"title");
   Txt(game.ReadyCount+" ACTIVE  /  "+T.spare+" SPARES  /  "+O.lp+" LP",x-386,106,17,mint,"mono");
   Txt(string.IsNullOrEmpty(T.dispatch)?"Select a clone to review service, replace a body or assign a promotion.":Mentor+"  /  "+T.dispatch,32,137,16,soft,"normal",x-67);
   for(int i=0;i<6;i++){
    var a=T.seats[i];var l=a.line;int n=i;double y=179+75*i;
    string color=a.lost?red:game.Eligible(a)?amber:a.trauma?red:mint;
    Box(30,y,x-57,67,bio==i?"303A40":panel,bio==i?amber:line);
    Portrait(new Unit{role=l.role,line=l},34,y+3,63,61);
    Box(31,y+1,3,65,color);
    Txt(Game.Name(l),112,y+9,17,white,"bold",173);Txt("LV "+l.level+"  /  "+l.role.ToUpperInvariant(),112,y+36,14,soft,"mono");
    Txt(a.hp+" / "+game.Maximum(l)+" HP",295,y+10,16,a.hp<game.Maximum(l)?amber:white);
    Txt("STRESS "+l.stress+" / "+Game.Limit(l),295,y+36,14,l.stress>Game.Limit(l)?red:soft,"mono");
    Txt(a.lost?a.ended?"LINE ENDED":"BODY LOST":game.Eligible(a)?"PROMOTION DUE":a.trauma?"TRAUMA":a.panic?"PANIC":a.frozen?"FROZEN":a.shock+a.broken>0?"SHAKEN":"ON DUTY",446,y+10,15,color);
    Txt(a.note,446,y+36,14,soft,"normal",x-486);Hit(30,y,x-57,67,()=>bio=n);
   }
   Box(x,68,458,H-173,panel);
   Cover("mentorclasscruiser.jpg",x,68,458,185);Shade(x,121,458,132,"001A2229","FF1A2229",90);
   if(game.Campaign)Button(x+24,86,196,44,"SERVICE RECORDS",()=>{serviceIndex=bio;O.screen="muster";});
   if(game.Incident>=0)Button(x+236,86,193,44,"SHIP INCIDENT   ›",()=>{signing=-1;ShowModal("incident");},true);
   else if(game.Campaign)Button(x+236,86,193,44,"SHIP’S LOG",()=>{decisionIndex=T.decisions.Count-1;O.screen="decisions";});
   if(game.Field&&T.seats[bio].implants.Count>0)Txt(string.Join(" + ",T.seats[bio].implants),x+24,177,15,amber,"bold",400);
   Txt("MENTOR   /   "+Mentor.ToUpperInvariant(),x+24,213,16,white,"mono");
   x+=24;var seat=T.seats[bio];var p=seat.line;
   Txt(Game.Name(p),x,258,28,white,"title",402);Txt("DROPS "+p.drops+"    WINS "+p.wins+"    KILLS "+p.kills+"    LOST "+seat.losses,x,297,15,amber,"mono");
   Txt("Combat "+p.stats[0]+"     Control "+p.stats[1]+"     Command "+p.stats[2],x,330,17,white);
   Txt("Donor   /   "+p.donor,x,365,16,soft,"normal",408);
   Txt("Token   /   "+p.token,x,392,16,soft,"normal",408);
   Txt(p.feats.Count==0?"No feats yet":string.Join("  •  ",p.feats),x,428,16,mint);
   string next=p.level>=4?"MAX LEVEL":game.Threshold(p)&&!game.Milestone(p)?"BANKED • DEPLOY AGAIN":"NEXT AT "+(p.level*4)+" XP";
   Txt((game.Campaign?p.XP+" XP   /   "+next:"LEVEL "+p.level)+"   /   DECAY "+p.decay,x,457,15,soft,"mono");
   Line(x,495,x+400,495,line);
   if(seat.lost){
    Txt(seat.ended?"No Command threshold remains. A new line can take this place.":"A fresh body inherits this line’s training, Stress and trauma. You can also deploy a reserve.",x,510,16,white,"normal",405,false,true);
    if(T.spare>0&&!game.Stranded)Button(x,578,305,43,seat.ended?"START A NEW LINE":"DECANT BODY "+(p.iteration+1),()=>{newStats=(int[])game.spec.roster.First(q=>q.role==p.role).stats.Clone();ShowModal("replace");},true);
    else Txt("NO REPLACEMENT AVAILABLE",x,586,16,red,"mono");
   }else if(game.Eligible(seat)){
    Txt("Promotion earned. Choose a stat and a feat before deploying this clone.",x,510,16,white,"normal",400,false,true);
    Button(x,578,295,43,"PROMOTE TO LEVEL "+(p.level+1),()=>{dieChoice=Enumerable.Range(0,3).First(i=>!p.improved.Contains(i));featChoice=0;ShowModal("train");},true);
   }else{
    Txt(game.Threshold(p)&&!game.Milestone(p)?"Only one level per assignment. Extra credit is saved until this clone deploys again.":"Reserve restores full HP and clears trauma and one Stress. Earn 2 XP per 3 wins or 4 kills, and 1 XP per objective.",x,517,17,soft,"normal",397,false,true);
   }
   Line(30,H-105,W-30,H-105,line);
   if(T.journal.Count>0)Button(30,H-82,184,46,"MEMORY WALL",()=>{page=T.journal.Count-1;ledgerPage=0;O.screen="archive";});
   else if(game.Campaign)Txt("PATROL   /   01",30,H-70,16,mint,"mono");else if(!O.signal)Button(30,H-82,184,46,"SHIP",()=>O.screen="ship");else Txt("DIRECT DEPLOYMENT",30,H-70,16,amber,"mono");
   if(game.Stranded)Txt("Watch ended. Fewer than four bodies remain.",241,H-72,17,red);
   else if(game.Field)Button(229,H-82,242,46,"TECHNOLOGY   ›",Lab,false,"Research, equipment and surgery",true);
   else if(game.ReturnDrop&&!T.ordnance)Button(229,H-82,236,46,"RESEARCH   /   "+Dossier.projectCost+" LP",()=>ShowModal("research"));
   else Txt(game.Field||game.ReturnDrop?"LATW   /   AUTHORIZED":"LATW   /   FIELD TRIAL",235,H-72,17,mint,"mono");
   if(T.archive.Count>0&&!game.Stranded)Button(486,H-82,221,46,"CONTACT FILES   /   "+T.archive.Count,()=>{contact=0;O.screen="contacts";},false,"Hostile profiles identified this watch",true);
   if(!game.Stranded)Txt(T.won+" WON    "+T.failed+" FAILED",W-575,H-72,16,soft,"mono");
   Button(W-330,H-85,298,51,game.Stranded?(game.Campaign?"TOUR RESULTS":"NEW WATCH"):"MISSION BRIEFING   ›",()=>{if(game.Campaign&&game.Stranded)O.screen="ending";else if(game.Stranded)ShowModal("restart");else Proceed();},true);
  }
  string Benefit(string feat){
   switch(feat){
    case "Quick Reflexes":return "+1 die to Dodge";
    case "Tough as Nails":return "+4 maximum HP";
    case "Follow Through":return "Killing a target with Aim refunds 1 AP";
    case "Rapid Reload":return "Reload for 1 AP";
    case "Unshakable Will":return "+1 die to Stress and panic checks";
    case "Veteran of War":return "+2 Stress threshold";
    case "Burst Mastery":return "+1 extra die to Burst";
    case "Stealth Specialist":return "+1 die to stealth tests";
    case "Stealth Master":return "+1 stealth die • Sneak 4";
    case "Alertness":return "+1 die to detect concealed enemies";
    case "Enhanced Detection":return "+1 die with a Motion Tracker";
    case "Tech Savvy":return "+1 die to technical Control";
    default:return "Stimgel heals 1d6 + 5 HP";
   }
  }
  void CrewDialog(){
   bool train=modal=="train",project=modal=="research";
   var a=T.seats[bio];var l=a.line;var options=game.Options(l);
   double h=train?650:a.ended&&!project?410:300,x=(W-660)/2,y=(H-h)/2;
   Box(0,0,W,H,"B6070C10");Box(x,y,660,h,panel,line);Box(x,y,660,3,amber);
   Txt(project?"Specialist ordnance":Game.Name(l),x+28,y+22,27,white,"title");
   if(train){
    Txt("Choose a stat and a feat. Gain 2 HP. One level per mission.",x+28,y+70,17,soft);
    for(int i=0;i<3;i++){
     int n=i;double t=x+28+i*204;
     if(l.improved.Contains(i))Txt("ALREADY RAISED",t,y+125,15,soft,"mono");
     else Button(t,y+112,188,42,new[]{"COMBAT","CONTROL","COMMAND"}[i]+" +1",()=>dieChoice=n,false,"",dieChoice==i);
    }
    for(int i=0;i<options.Count;i++){
     int n=i;double t=y+172+35*i;
     Button(x+28,t,203,32,options[i],()=>featChoice=n,false,"",featChoice==i);
     Txt(Benefit(options[i]),x+253,t+6,16,soft,"normal");
    }
   }else{
    Txt(project?"This drop permits one LATW. Unlock it for this ship for all future assignments. Each rocket still costs "+D.rocketCost+" LP at issue.":a.ended?"This line has ended. Spend another body to commission a new clone in the same role at level one.":"Decant body "+(l.iteration+1)+" at full health. A d6 below "+(l.iteration+1)+" reduces the Stress threshold by one. Equality is safe. If the threshold reaches zero the line ends.",x+28,y+77,18,white,"normal",602,false,true);
    Txt(project?O.lp+" LP AVAILABLE    /    COST "+Dossier.projectCost+" LP":T.spare+" SPARES    /    COST 1 BODY    /    THRESHOLD "+Game.Limit(l),x+28,y+181,16,amber,"mono");
   }
   if(!train&&!project&&a.ended)StatPanel(x+28,y+220,newStats);
   Button(x+28,y+h-71,158,44,"CANCEL",Cancel);
   Button(x+360,y+h-71,270,44,train?"CONFIRM PROMOTION":project?"APPROVE RESEARCH":a.ended?"START LINE":"DECANT",()=>{
    if(!train&&!project&&a.ended&&!Game.ValidStats(newStats)){Notify("Assign all eight dice");return;}
    bool fresh=!train&&!project&&a.ended;
    bool ok=train?game.Promote(bio,dieChoice,options[featChoice]):project?game.Research():game.Replace(bio);
    if(ok&&fresh)T.seats[bio].line.stats=(int[])newStats.Clone();
    Cancel();if(ok){Save("auto");}else Notify(project?"Insufficient logistics points":"Crew unavailable");
   },true);
  }
  void BodyRecord(){
   var entry=T.journal[page];var r=entry.crew[archiveRow];double x=(W-642)/2,y=(H-419)/2;
   Box(0,0,W,H,"BD070C10");Box(x,y,642,419,panel,line);Box(x,y,642,3,amber);
   Txt(r.name,x+28,y+20,30,white,"title");Button(x+509,y+20,105,38,"CLOSE",Cancel);
   Txt("DROP "+entry.number+"   /   "+entry.title.ToUpperInvariant()+"   /   "+r.status.ToUpperInvariant(),x+30,y+78,17,amber,"mono");
   Txt("Level "+r.level+" "+r.role+"     "+r.hp+" HP     "+r.stress+" Stress     "+r.kills+" kills",x+30,y+121,18);
   if(game.Campaign)Txt(r.objectives+" objectives   /   "+r.stabilized+" stabilized   /   "+game.maps[r.site].name,x+30,y+149,15,soft,"mono",580);
   Txt("DONOR",x+30,y+178,15,mint,"mono");Txt(r.donor,x+148,y+175,17,white,"normal",460);
   Txt("TOKEN",x+30,y+216,15,mint,"mono");Txt(r.token,x+148,y+213,17,white,"normal",460);
   Txt("FINAL WHISPER",x+30,y+270,15,mint,"mono");Txt("“"+r.whisper+"”",x+30,y+299,21);
   var log=T.journal.Take(page+1).SelectMany(v=>v.crew).Where(v=>v.body==r.body).ToList();
   Txt("THIS BODY THROUGH DROP "+entry.number+"    /    "+log.Count+" DROPS    /    "+log.Sum(v=>v.kills)+" KILLS",x+30,y+368,16,soft,"mono");
  }
  void History(){
   page=Math.Max(0,Math.Min(page,T.journal.Count-1));var entry=T.journal[page];double x=W-475;
   Txt("Memory Wall",30,91,36,white,"title");Txt("Select a name for the body record",x-320,105,16,soft,"normal");
   Txt("#"+entry.number.ToString("00")+"    /    "+entry.title.ToUpperInvariant()+"    /    "+entry.result.ToUpperInvariant(),32,145,17,amber,"mono");
   for(int i=0;i<entry.crew.Count;i++){
    var r=entry.crew[i];double y=186+74*i;
    bool fallen=r.status=="KIA"||r.status=="Left behind";Box(30,y,x-58,66,panel);Box(30,y,4,66,fallen?red:mint);
    Txt(r.name,49,y+8,18);Txt(r.status.ToUpperInvariant()+"  /  "+r.kills+" KILLS",49,y+36,14,fallen?red:soft,"mono",256);
    int row=i;Hit(30,y,x-58,66,()=>{archiveRow=row;ShowModal("record");},"View this body’s service record");
    Txt(r.token,315,y+8,16,soft,"normal",x-352);Txt("“"+r.whisper+"”",315,y+34,16,white,"normal",x-352);
   }
   Cover("memorywall2.jpg",x,68,475,242);Shade(x,196,475,114,"0011171C","FF11171C",90);
   Txt("SHIP’S LEDGER    /    "+O.lp+" LP",x+18,276,17,mint,"mono");
   var rows=T.ledger.AsEnumerable().Reverse().Skip(ledgerPage*7).Take(7).ToArray();
   for(int i=0;i<rows.Length;i++)Txt(rows[i],x+18,318+i*37,15,soft,"normal",440);
   if((ledgerPage+1)*7<T.ledger.Count)Button(x+18,588,124,34,"OLDER",()=>ledgerPage++);
   if(ledgerPage>0)Button(x+155,588,124,34,"NEWER",()=>ledgerPage--);
   Line(30,H-105,W-30,H-105,line);
   if(game.Campaign)Button(360,H-82,194,46,"AFTER ACTION   ›",()=>ShowModal("recollection"));
   if(page>0)Button(30,H-82,147,46,"‹   PREVIOUS",()=>page--);
   if(page<T.journal.Count-1)Button(192,H-82,147,46,"NEXT   ›",()=>page++);
   Button(W-330,H-85,298,51,T.ending==""?"RETURN TO CREW":"TOUR RESULTS",Proceed,true);
  }
  void SignalScreen(){
   bool brief=O.screen=="brief";double x=W-596;
   Cover(brief?"battlecloneaction2.jpg":"clonesatechoesend.jpg",0,68,x,H-68);
   Shade(0,H-195,x,195,"0011171C","FF11171C",90);Txt("VESPER-3   /   SOUTHERN PERIMETER",32,H-61,17,white,"mono");
   Box(x,68,596,H-68,panel);Box(x,68,4,H-68,amber);x+=38;
   Txt(brief?"PRIORITY TRANSMISSION":"ORBITAL INSERTION",x,111,16,amber,"mono");
   Txt("Dead Air",x,144,44,white,"title");
   Txt(brief?(T.winch?"The winch telemetry caught it. ":"A burst from the yard woke the bridge. ")+"Two relays are broadcasting orders in Mentor’s voice. One just cleared a ship for landing.":"Four Canines and four Raptors have the yard. Each relay still transmitting at its deadline draws another Raptor from the north.",x,216,19,white,"normal",511,false,true);
   Line(x,330,x+513,330,line);
   Txt("A   /   WEST     Round "+Dossier.wave[0]+"          B   /   EAST     Round "+Dossier.wave[1],x,351,17,mint,"mono");
   Txt("Stand beside each relay. Disable costs 2 AP and needs a technical Control success. Cut each signal by the end of its marked round to prevent reinforcements.",x,394,17,white,"normal",511,false,true);
   Txt("The second operator takes the recorder. Return it to the southern zone and extract. Clear all hostiles for +3 LP.",x,495,17,soft,"normal",511,false,true);
   Txt("“"+Dossier.voice[O.voice]+"”",x,576,17,amber,"normal",506,false,true);
   Button(x,H-91,241,48,brief?"SELECT SQUAD   ›":"LAND AT THE YARD",Proceed,true);
   if(brief)Button(x+255,H-91,215,48,"CREW",()=>O.screen="bay");
  }
 }
}
