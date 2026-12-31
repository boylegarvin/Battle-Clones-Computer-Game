using System;
using System.Linq;
using System.IO;
using System.Windows;
using System.Windows.Media;
namespace BattleClones {
 public partial class Table {
  string Mentor{get{return D.mentors[O.voice];}}
  string firstScene;
  void BeginWatch(string destination){
   firstScene=destination;
   if(destination=="brief"){Files.Tutorial(true);OpenWatch();return;}
   if(Files.HasSave)ShowModal("fresh");else OpenWatch();
  }
  void OpenWatch(){
   if(firstScene=="patrol"){BuildCompany();return;}
   O.signal=false;O.screen="brief";
  }
  void Proceed(){
   switch(O.screen){
    case "ending":ShowModal("restart");break;
    case "course":O.screen="bay";Save("auto");break;
    case "ship":BeginWatch("patrol");break;
    case "bay":if(game.Stranded){Notify("Insufficient personnel and spares");break;}if(game.ReadyCount<4){Notify("Decant enough bodies to field four clones");break;}O.screen="brief";break;
    case "archive":O.screen=T.ending==""?"bay":"ending";break;
    case "brief":O.screen="kit";break;
    case "kit":
     if(Enumerable.Range(0,6).Any(i=>O.chosen[i]&&game.Eligible(T.seats[i])))Notify("Choose pending promotions in Crew before launch");
     else if(!game.Prepare())Notify("Select 4–6 active clones within the LP budget");
     else Save("auto");break;
    case "drop":case "vault":case "breach":
     O.screen="";Home();Select(S.selected);break;
    case "report":O.screen="epilogue";Save("auto");break;
    case "wall":O.screen="report";break;
    case "epilogue":if(game.Campaign)DockShip();else New();break;
   }
   InvalidateVisual();
  }
  void Cover(string name,double x,double y,double w,double h){
   var a=art[name];double f=Math.Max(w/a.PixelWidth,h/a.PixelHeight);
   d.PushClip(new RectangleGeometry(new Rect(x,y,w,h)));
   Image(name,x+(w-a.PixelWidth*f)/2,y+(h-a.PixelHeight*f)/2,a.PixelWidth*f,a.PixelHeight*f);d.Pop();
  }
  void Shade(double x,double y,double w,double h,string from,string to,double degrees){
   d.DrawRectangle(new LinearGradientBrush(Brush(from).Color,Brush(to).Color,degrees),null,new Rect(x,y,w,h));
  }
  void Story(){
   string sc=O.screen;
   if(sc=="contacts"){Dossiers();return;}
   if(sc=="muster"){Muster();return;}
   if(sc=="decisions"){Decisions();return;}
   if(sc=="builder"){Builder();return;}
   if(sc=="ship"){ 
    // New watches and the tutorial keep independent checkpoint folders.
    Cover("USMCstrikeship.jpg",0,0,W,H);
    Shade(0,0,W*.72,H,"FF070D15","00070D15",0);Shade(0,H*.46,W,H*.54,"00080D14","FE080D14",90);
    Image("title.png",55,48,340,30.8);Txt("2",405,42,35,amber,"title");
    Txt("UCMC    /    MENTOR-CLASS STRIKE SHIP     +     "+O.ship.ToUpperInvariant(),56,101,16,white,"mono");
    double baseY=H-435;
    Box(58,baseY,50,4,red);Txt("5.5   THE LONG WATCH    /    WATCH  "+S.seed,58,baseY+22,18,amber,"mono");
    Txt("FRONTIER",51,baseY+53,91,white,"title");Txt("PATROL",51,baseY+139,91,white,"title");
    Txt("Twenty assignments. Six clone lines. One ride home.",60,baseY+242,19,white,"normal",570,false,true);
    Button(60,H-106,219,54,"NEW CAMPAIGN   ›",Proceed,true);
    Button(293,H-106,217,54,"RESUME CHECKPOINT",()=>RequestLoad("watch"),false,Files.HasSave?"Continue your patrol":"No campaign checkpoint yet",Files.HasSave);
    Button(524,H-106,224,54,"COLONY DUST   /   TUTORIAL",()=>BeginWatch("brief"));
    Button(762,H-106,148,54,"FIELD GUIDE",()=>ShowModal("help"));
    Txt("FIGHT.   DIE.   REPEAT.",W-295,H-87,18,white,"mono");return;
   }
   Box(0,0,W,68,dark);Image("title.png",26,21,239,22);Txt("2",274,15,28,amber,"title");
   Txt("#"+O.number.ToString("00")+"   /   "+game.Assignment.ToUpperInvariant()+"   /   "+O.ship.ToUpperInvariant(),330,23,17,white,"mono",W-678);
   if(CanRecord) {Button(W-336,16,95,36,"SAVE",()=>Save("manual"));
   Button(W-232,16,95,36,"LOAD",()=>RequestLoad("watch"));
   Button(W-128,16,99,36,"MAIN MENU",()=>ShowModal("restart"));}else Txt(T!=null&&T.ending!=""?"END OF WATCH":"MAP IN PROGRESS",W-245,24,16,amber,"mono");
   if(sc=="ending"){TourResults();return;}
   if(sc=="course"||game.Field&&(sc=="brief"||sc=="drop")){PatrolScene();return;}
   if(sc=="technology"){Technology();return;}
   if(sc=="bay"){CrewBay();return;}
   if(sc=="archive"){History();return;}
   if(sc=="kit"){Loadout();return;}
   if(game.ReturnDrop&&(sc=="brief"||sc=="drop")){SignalScreen();return;}
   if(sc=="report"||sc=="wall"){Debrief();return;}
   bool brief=sc=="brief",drop=sc=="drop",vault=sc=="vault",breach=sc=="breach";
   string img=brief?"mentor":drop?"clonesatechoesend":vault?"mutatedraptor":breach?"mutantrhino":game.Squad.Any(v=>v.dead||!O.evac.Contains(v.id))?"memorywall1":O.result=="Withdrawal"?"ghostpatrol":"cloneseatingsupper";
   double x=W-596;
   Cover(img+".jpg",0,68,x,H-68);
   Shade(0,H-185,x,185,"0010171C","FA10171C",90);
   Txt(brief?"MENTOR    /    "+Mentor.ToUpperInvariant():drop?"VESPER-3    /    UCMC OUTPOST":vault?"REMADE RAPTOR    /    VAULT SECURITY FEED":breach?"REMADE BEHEMOTH    /    2 × 2 FOOTPRINT":"OFF DUTY    /    "+O.ship.ToUpperInvariant(),32,H-63,16,white,"mono");
   Box(x,68,596,H-68,panel);Box(x,68,4,H-68,amber);x+=38;
   double y=111;
   Txt(brief?"TUTORIAL    /    MISSION BRIEF":drop?"02    /    ORBITAL INSERTION":vault?"03    /    VAULT BREACH":breach?"04    /    TUNNEL CONTACT":game.Campaign?"WATCH "+O.number.ToString("00")+"    /    PERSONAL RECORD":"06    /    PERSONAL RECORD",x,y,16,amber,"mono");
   Txt(brief?"Colony Dust":drop?"The Pack":vault?"Raptors in the Ruins":breach?"The Rhino Charges":img=="memorywall1"?"Names of the Fallen":img=="ghostpatrol"?"Ghost Patrol":game.Campaign?game.Assignment:"The Last Bite",x,y+33,42,white,"title",535);
   string body=brief?"The Vesper-3 mining outpost has stopped answering. Its last transmission carried a Vitarch signature. The Remade are hunting between the rigs.":drop?D.drop:vault?"A claw scratches the other side of the shutter. The vault screen is still asking for a password. Five silhouettes scatter as the lift opens.":breach?D.breakthrough:O.story;
   Txt(body,x,y+107,19,white,"normal",511,false,true);
   Line(x,y+230,x+513,y+230,line);
   if(brief){
    Txt("PRIMARY   /   Recover the core, clear all Remade and extract with a survivor.",x,y+252,16,mint,"bold",510,false,true);
    Txt("OPTIONAL   /   Tag the yard winch and return for +3 LP.",x,y+314,16,soft,"normal",520);
    Txt("ISSUE   /   Tech Kit or sentry free. One LATW trial at 2 LP. Strikes outdoors only. Hover enemies for melee threats.",x,y+352,16,soft,"normal",510,false,true);
    Txt("Select a clone, choose an action and a square, then click again or press Enter. Right-click cancels. Load resumes this tutorial.",x,y+412,16,white,"normal",511,false,true);
    Button(x,H-91,241,48,"SELECT SQUAD   ›",Proceed,true);
    Button(x+254,H-91,244,48,"QUICK DROP   /   FOUR",()=>{O.chosen=new[]{true,true,true,true,false,false};O.extra=new int[6];O.tortoise=O.turret=false;O.screen="kit";Proceed();});
   }else{
    string info=drop?"Twelve Canines in three groups. Nearby packmates add an attack die. Watch both flanks and spread out to avoid Claw Swipe.":vault?"Move next to the cyan console. Download costs two actions per attempt. Complete two links by the end of round three to stop two more Raptors at the marked entrances.":breach?"Thick Hide negates hits on 5–6. Gore needs four clear squares and can push you two. Stomp hits every adjacent clone. Get the core carrier and survivors back to the southwest lift.":game.Campaign?"“"+O.assessment+"”":D.voices[O.voice]+"    /    "+D.quirks[O.voice]+".";
    Txt(drop?"INTEL   /   FIRST CONTACT":vault?"TERMINAL   /   TWO SUCCESSES":breach?"THREAT   /   GORE CHARGE":"MENTOR   /   "+Mentor.ToUpperInvariant(),x,y+256,15,amber,"mono");
    if(drop)Cover("mutatedcanine.jpg",x+383,y+288,120,121);
    Txt(info,x,y+293,18,soft,"normal",drop?366:511,false,true);
    if(game.Campaign&&!drop&&!vault&&!breach){
     string note=T.journal.Last().highlight;
     if(!string.IsNullOrEmpty(note))Txt(note,x,y+399,16,amber,"normal",500,false,true);
    }
    if(drop||vault||breach){
     Txt(drop?"Next checkpoint at vault entry. Pack your sentries.":vault?"Talons bypass armour. Pounce can stun.":"Core carrier   /   "+game.Squad.First(z=>z.id==O.carrier).name,x,y+441,17,mint);
    }
    Button(x,H-91,242,48,drop?"LAND AT THE YARD":vault?"OPEN THE LIFT":breach?"RESUME FIGHT":game.Campaign?"RETURN TO SHIP":"MAIN MENU",Proceed,true);
    if(!drop&&!vault&&!breach)Button(x+255,H-91,221,48,"VIEW REPORT",()=>O.screen="report");
   }
  }
  void Loadout(){
   double x=W-428;
   Cover("clonegearingup.jpg",x,68,428,222);Shade(x,195,428,95,"0011171C","FF11171C",90);
   Txt(suitTrials?"SUIT TRIALS":"DROP MANIFEST",32,94,30,white,"title");
   if(game.Field&&(game.Online(Game.Vehicles)||O.job.issued)){
    string item=O.asset==""?"HEAVY SUPPORT":assetName[Array.IndexOf(Game.Assets,O.asset)].ToUpperInvariant()+"  /  "+game.AssetCost+" LP";
    Button(x-478,87,259,44,item+"   ›",()=>ShowModal("motor"),false,"Requisition a vehicle or a battlemech",O.asset!="");
   }
   Txt(metalTrial&&O.number==1?"HEAVY TRIALS    /    "+Game.ContactName(O.job.heavy)+"    •    Select the hull above to change vehicle or target.":suitTrials?"Choose any two suits under Armour. The trial uses a separate checkpoint.":game.Field?"Select a soldier to review weapons, armour, grenades and auxiliary gear.":"Choose 4–6 clones. Select the Tech to swap the kit for a sentry.",33,137,16,soft,"normal");
   int count=O.chosen.Count(z=>z);
   Txt(count+" / 6   ASSIGNED",x-191,106,18,count>=4?mint:red,"mono");
   for(int i=0;i<6;i++){
    int n=i;var seat=T.seats[i];var l=seat.line;var r=game.kit.roles[l.role];double t=179+i*75;
    Box(30,t,x-58,67,bio==i?"303A40":panel,bio==i?amber:line);
    Portrait(new Unit{role=l.role,line=l,rig=O.frames[i]},34,t+3,63,61);
    Txt((game.Field&&O.frames[i]!=0?Rig.Code[O.frames[i]]+"  ":"")+Game.Name(l),112,t+9,17,white,"bold",175);
    Txt(l.role.ToUpperInvariant()+" / "+(seat.hp+Rig.Health[O.frames[i]])+" HP",112,t+36,14,O.frames[i]!=0?Rig.Accent[O.frames[i]]:soft,"mono");
    Txt(game.Field?(l.role=="Tech"&&game.HasSentry(i)?"Sentry + "+game.kit.weapons[game.Primary(i)].name:game.kit.weapons[game.Primary(i)].name):l.role=="Tech"?(O.turret?"Sentry equipped":"Tech kit   /   Change ›"):game.kit.weapons[r.primary].name,294,t+9,15,l.role=="Tech"?mint:white,"normal",x-699);
    Txt("LV "+l.level+"    STRESS "+l.stress+"/"+Game.Limit(l),294,t+36,13,seat.trauma?red:soft,"mono");
    if(seat.lost||game.Eligible(seat)){
     Txt(seat.lost?seat.ended?"LINE ENDED":"AWAITING BODY":"PROMOTION DUE",x-385,t+22,15,seat.lost?red:amber);
     Hit(30,t,x-240,66,()=>bio=n);Button(x-189,t+13,144,41,"OPEN CREW",()=>{bio=n;O.screen="bay";});continue;
    }
    Hit(30,t,x-449,66,()=>bio=n);
    string selection=new[]{"STANDARD","+1 GEL   /   1 LP","",game.Field&&O.job.tank>=0?"LATW   /   ISSUED":"LATW   /   2 LP","2ND SENTRY   /   2 LP","TRACKER   /   1 LP","SILENCER   /   1 LP","2 SMOKE   /   1 LP"}[O.extra[i]];
    Button(x-395,t+13,193,41,selection+"    ›",()=>{
     bio=n;if(!O.chosen[n]){Notify("Assign this clone before adding gear");return;}
     if(game.Field){OpenEquipment("Auxiliary");return;}
     int total=l.role=="Tech"&&O.turret?5:4;
     int j=(O.extra[n]+1)%total;
     if(j==2)j=3;
     if(j==3&&(!game.CanRocket||O.extra.Count(z=>z==3)>=D.rocketLimit)){
      j=4%total;if(j==0)Notify(!game.CanRocket?"LATW locked • research ordnance in Crew":"One rocket per squad");
     }
     O.extra[n]=j;
    },false,O.extra[i]==5?"Control +1 • detect, count or locate within 12":O.extra[i]==6?"Silent primary • only Snipers keep bonus damage":O.extra[i]==7?"Two smoke grenades • block sight for 2–4 rounds":"Auxiliary gear • one slot per clone",O.extra[i]>0);
    Button(x-189,t+13,144,41,O.chosen[i]?"ASSIGNED":"RESERVE",()=>{O.chosen[n]=!O.chosen[n];bio=n;if(!O.chosen[n]){O.extra[n]=0;O.special[n]="";O.incendiary[n]=O.grenadier[n]=O.alt[n]=O.auto[n]=O.shells[n]=O.sentries[n]=O.wraith[n]=false;O.frames[n]=0;}},false,"Toggle deployment",O.chosen[i]);
   }
   var member=T.seats[bio];var person=member.line;var role=game.kit.roles[person.role];
   x+=25;
   if(game.Field){ManifestCard(x,member);}else{
   Txt(Game.Name(person),x,273,26,white,"title");
   Txt("LEVEL "+person.level+"   /   "+person.role.ToUpperInvariant()+"   /   "+member.hp+"/"+game.Maximum(person)+" HP",x,311,15,amber,"mono");
   Txt("Combat "+person.stats[0]+"   Control "+person.stats[1]+"   Command "+person.stats[2],x,349,16,soft,"normal");
   Txt(member.note,x,378,16,soft,"normal",390);
   Txt(member.lost?"Replacement required before deployment":member.trauma?"TRAUMA   /   −1 die until rested":"Reserve rest   /   heal d2 and reduce Stress by 1",x,409,15,member.lost||member.trauma?red:mint,"normal",390);
   Txt("FIELD KIT    /    FREE ISSUE",x,459,15,mint,"mono");
   Txt(game.kit.weapons[role.primary].name+" • "+role.mags+" mags • "+role.gel+" gel • "+role.grenades+" frags",x,487,15,white,"normal",392);
   string perk=person.role=="Tech"?"Tech kit and training add two dice to technical Control.":person.role=="Medic"?"One-action healing. Stabilization still costs two actions.":person.role=="Sniper"?"Aimed rifle only. Deadly Focus rerolls misses once.":person.role=="Heavy"?"Heavy weapon training and +1 to thrown grenades.":"Assault rifle +1 die. One reroll per level each encounter.";
   if(person.role=="Tech")perk=O.turret?"Adjacent setup or pack costs 1 AP with Tech action. Cycle extras for a second gun at 2 LP.":"Kit adds +1 die on top of training. Swap for a sentry to cover an approach automatically.";
   Txt(perk,x,522,16,soft,"normal",364,false,true);
   if(person.role=="Tech"){
    Button(x,577,156,43,"TECH KIT",()=>{O.turret=false;if(O.extra[bio]==4)O.extra[bio]=0;},false,"Free • +1 die to technical tasks",!O.turret);
    Button(x+166,577,206,43,"SENTRY   /   FREE",()=>O.turret=true,false,"Automated burst • 60 rounds • range 12 • 5 HP",O.turret);
   }else if(person.role=="Heavy")Button(x,584,333,36,O.tortoise?"TORTOISE ARMOUR   /   FREE":"STANDARD ARMOUR   /   CHANGE",()=>O.tortoise=!O.tortoise,false,"Tortoise negates damage on 5 or 6",O.tortoise);
   else Txt(game.CanRocket?"EXTRAS   /   1 slot each • 1 LATW per squad":"LATW locked   /   Crew → Research",x,593,14,soft,"mono");
   }
   Line(30,H-105,W-30,H-105,line);
   Button(30,H-81,113,46,"BRIEFING",()=>O.screen="brief");Button(153,H-81,108,46,"CREW",()=>O.screen="bay");
   Txt("CREW "+game.Fee+"  +  KIT "+game.KitPrice+(O.kitCredit>0?" − "+game.Discount+" CREDIT":"")+(game.AssetCost>0?"  +  HULL "+game.AssetCost:"")+" LP    /    "+(O.lp-game.Price)+" LEFT    /    "+count*3+" SP",283,H-70,O.kitCredit>0?14:17,mint,"mono");
   Button(W-330,H-85,293,51,"CONFIRM MANIFEST   ›",Proceed,count>=4);
  }
  void Debrief(){
   bool wall=O.screen=="wall";double x=W-500;
   Cover(wall?"memorywall1.jpg":"mentor.jpg",x,68,500,267);Shade(x,235,500,100,"0011171C","FF11171C",90);
   Txt(wall?"PERSONNEL   /   BODY RECORDS":"05   /   AFTER ACTION",35,100,16,amber,"mono");
   Txt(wall?"Memory Wall":O.result,34,132,40,wall?white:S.phase=="won"?mint:red,"title");
   if(game.Field){
    Txt(game.WaveReport(O.job),36,232,14,amber,"mono",x-58);
    if(O.firstWaves!="")Txt("I   "+O.firstWaves,36,181,13,soft,"mono",x-58);
    if(O.job.timeout)Txt("AUTOMATIC LIFT   /   R10",x-284,103,15,amber,"mono");
    if(O.discoveries.Count>0){
     Box(x+12,271,476,49,ink,mint);Txt("NEW INTELLIGENCE    /    "+O.discoveries.Count+" FILES",x+26,277,13,mint,"mono");
     Txt(string.Join("   •   ",O.discoveries.Select(Game.ContactName)),x+26,295,14,white,"bold",446);
    }
   }
   Txt(game.Field?(S.phase=="won"?"OBJECTIVE SECURED":"MISSION FAILED")+"    /    EXTRACTED  "+O.evac.Count+" OF "+game.Squad.Count():(game.ReturnDrop?"RECORDER  ":"CORE  ")+(O.returned?"RECOVERED":"MISSING")+ "    /    ACTIVE  "+O.remaining+"    /    EXTRACTED  "+O.evac.Count+" OF "+game.Squad.Count(),36,204,17,white,"mono");
   int i=0;foreach(var v in game.Squad){
    double y=260+61*i++;Box(34,y,x-68,54,panel,line);Portrait(v,38,y+2,52,50);
    Txt(v.name,103,y+7,16,white,"bold",166);Txt(v.role+"  /  "+v.hp+" HP",103,y+30,13,soft,"mono");
    bool home=O.evac.Contains(v.id);
    if(wall){
     Txt(v.line.token,280,y+6,15,soft,"normal",x-335);
     Txt((home?"Donor   "+v.line.donor:"“"+v.line.whisper+"”"),280,y+29,14,home?mint:amber,"normal",x-320);
    }else{
     Txt(game.StatusOf(v),280,y+16,16,home?mint:red);
     Txt((game.Field?"+"+v.xpEarned+" XP  /  ":"")+v.kills+" KILLS  /  "+v.line.stress+" STRESS",x-306,y+(v.stressRoll>0?7:18),14,soft,"mono");
     if(v.stressRoll>0)Txt("RECOVERY  ["+v.stressRoll+"]   "+(v.stressRoll>=4?"−1 STRESS":"NO CHANGE"),x-306,y+29,13,v.stressRoll>=4?mint:soft,"mono");
    }
   }
   x+=24;
   if(O.delivered&&O.discoveriesMade>0)Breakthrough(x);
   else{
   Txt("MENTOR    /    "+Mentor.ToUpperInvariant(),x,347,16,amber,"mono");
   Txt("“"+O.assessment+"”",x,388,21,white,"normal",420,false,true);
   }
   Txt("LOGISTICS    /    "+O.lp+" LP",x,509,17,mint,"mono");
   Txt("Spent "+O.spend+" LP    •    Salvage +"+O.earned+" LP",x,539,17,soft,"normal");
   if(game.Field)Txt(O.grenades+" grenades   /   "+O.grenadeCost+" LP replenishment included",x,564,15,amber,"normal");
   if(game.Field)Txt("Drop "+O.number+" / 20     •     "+T.won+" wins     •     "+T.failed+" losses",x,587,15,soft);else if(game.ReturnDrop)Txt("Rounds   /   "+S.round+"     Reinforcements   /   "+O.wave.Count(z=>z),x,580,16,soft,"normal");else Txt("Rounds    /    Yard  "+(O.vault?O.yardRounds:S.round)+"     Vault  "+(O.vault?S.round:0),x,580,16,soft,"normal");
   if(O.plan>=0&&!O.delivered)Txt("Research data lost • no advance",x,611,15,amber);
   Button(34,H-83,168,46,"COMBAT LOG",()=>ShowModal("log"));
   Button(216,H-83,191,46,wall?"BACK TO REPORT":"MEMORY WALL",()=>O.screen=wall?"report":"wall");
   Button(W-474,H-83,162,46,!game.Campaign?"MAIN MENU":T.ending==""?"SKIP TO SHIP":"TOUR RESULTS",()=>{if(game.Campaign)DockShip();else New();});
   Button(W-299,H-83,262,46,"PERSONAL EPILOGUE   ›",()=>{O.screen="report";Proceed();},true);
  }
 }
}
