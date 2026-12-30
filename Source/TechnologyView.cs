using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
namespace BattleClones {
 public partial class Table {
  readonly BitmapSource[] labArt=new BitmapSource[8];
  int projectIndex;
  string confirmation="";
  void Plate(int id,double x,double y,double width){
   if(id>=Game.Vehicles&&width<80){Image(id==Game.Vehicles?"MBT.png":"Goliath.png",x,y,width,width*.75);return;}
   d.DrawImage(labArt[id],new Rect(x,y,width,width*.75));
  }
  void Lab(){
   confirmation="";projectIndex=Math.Min(T.research,Game.Projects.Length-1);
   O.screen="technology";
  }
  void Pay(string part){
   string key=projectIndex+"/"+bio+"/"+part;
   if(confirmation!=key){confirmation=key;return;}
   confirmation="";
   if(game.Install(bio,part)){Save("auto");Notify("Implant installed");}else Notify("Check installation requirements");
  }
  static readonly string[] findings={
   "The armoury can print the new sidearms. Mind what you put in the pistol rack.",
   "That long rifle will punch through a hull. Check what’s on the other side.",
   "Beam optics aligned. I’ve sent the cooling procedure to every Heavy on the roster.",
   "One suit hides a heat signature. The other is for when that fails.",
   "The foundry has a new incendiary mix. Leave yourselves a way back to the lift.",
   "The surgical bay is online. Remember, the implant stays with this body.",
   "Four frame patterns online. Pick two pilots and leave room for them on the lift.",
   "Vehicle bay ready. Pick a driver who knows what to do in the mud.",
   "The walkers are ready. One seat, two weapons. Choose your pilot carefully."};
  void Technology(){
   double x=W-605;int id=projectIndex;
   Txt("Applied Research",31,84,34,white,"title");
   Txt(T.research+" / "+Game.Projects.Length+" ONLINE   •   "+O.lp+" LP",x-267,100,17,mint,"mono");
   Txt("Recover data and extract its carrier on a win. Each recovery has a 15% chance to unlock two.",32,135,15,soft,"normal",x-55);
   for(int i=0;i<Game.Projects.Length;i++){
    int n=i;double t=166+i*52;bool live=game.Online(i),next=T.research==i;
    string c=live?mint:next?amber:soft;
    Box(31,t,x-56,48,i==id?"303A40":panel,i==id?amber:line);Box(32,t+1,4,46,c);
    Txt("0"+(i+1),48,t+12,17,c,"mono");Plate(i,81,t+3,55);
    Txt(Game.Projects[i],151,t+1,18,white,"bold",x-296);
    Txt(Game.Grants[i],151,t+24,14,soft,"normal",x-296);
    Txt(live?"ONLINE":next?"NEXT":"LOCKED",x-113,t+13,15,c,"mono");
    Hit(31,t,x-56,48,()=>{projectIndex=n;confirmation="";});
   }
   Box(x,68,605,H-171,panel);
   bool surgery=id==Game.SurgeryTech&&game.Online(id);
   if(id>=Game.Vehicles)HeavyCatalogue(x,id);
   else if(id==Game.Frames)FrameCatalogue(x);
   else if(surgery){
    Box(x,68,605,134,"0A151C");Plate(id,x+380,68,178);
    x+=31;Txt("MEDICAL   /   "+O.lp+" LP",x,105,15,mint,"mono");
    Txt("Cybernetic Surgery",x,138,29,white,"title");
    var seat=T.seats[bio];var l=seat.line;
    Button(x,214,51,39,"‹",()=>{bio=(bio+5)%6;confirmation="";});
    Button(x+487,214,51,39,"›",()=>{bio=(bio+1)%6;confirmation="";});
    Txt(Game.Name(l)+"    /    LV "+l.level+"    CONTROL "+l.stats[1],x+66,222,16);
    Txt("SLOTS   "+seat.implants.Count+" / "+(l.level<3?1:2)+"    •    Implants are lost with this body.",x,268,16,amber);
    for(int k=0;k<2;k++){
     string part=k==0?"Adrenal":"Subdermal",reason=game.Surgery(bio,part);
     double t=313+k*155;Line(x,t,x+540,t,line);
     Txt(k==0?"Adrenal booster":"Reinforced subdermal armour",x,t+14,19);
     Txt(k==0?"Once per mission, gain 1 AP for 1d3 turns. Then lose one die on rolls for 1d3 turns.":"Reduce damage by 1 after armour. Move one fewer square per action. Incompatible with Armor Expert.",x,t+44,16,soft,"normal",535,false,true);
     if(reason!="")Txt(reason,x,t+103,16,reason=="Installed"?mint:amber);
     else Button(x,t+97,277,42,confirmation==id+"/"+bio+"/"+part?"CONFIRM INSTALL   /   3 LP":"INSTALL   /   3 LP",()=>Pay(part),true);
    }
   }else{
    string[] info={
     "Auto pistol   /   1 LP     •     A three-round burst adds one die. Snipers carry one as standard.\n\nGrenade pistol   /   1 LP     •     Range 12. Fires one grenade from your allocation. Reload for 2 AP.",
     "LATW   /   2 LP     •     Range 20, radius 2. One per team.\n\nAnti-materiel rifle   /   2 LP     •     Range 40, five rounds, Aim only. On armoured assignments, one rifle and one rocket are issued free even before research.",
     "Laser carbine   /   Free     •     Range 20. Silent, with an extra die on Aim. Replaces a standard assault rifle.\n\nHeavy beam laser   /   2 LP     •     Heavies only. Range 30, 2d6 damage. Cool for 1 AP after a miss.",
     "Wraith suit   /   1 LP     •     Sniper. Move one extra square and gain a die on stealth checks.\n\nTortoise armour   /   1 LP     •     Heavy. Negate hits on 5 or 6. Footsteps carry farther.",
     "Psycho auto shotgun   /   2 LP     •     Incendiary burst with double damage at one square.\n\nIncendiary grenades   /   1 LP per clone     •     Replace every frag in the loadout. Burning ground lasts d3 rounds. Smoke is separate.",
     "Adrenal booster or reinforced subdermal armour   /   3 LP each. Install here between missions.\n\nOne slot to start, two at level 3. A replacement body comes without its predecessor’s implants."};
    Box(x,68,605,236,"06111A");Plate(id,x+145,68,314);
    x+=31;Txt("UCMC   /   PROJECT 0"+(id+1)+"     •     "+(game.Online(id)?"OPERATIONAL":id==T.research?"NEXT BREAKTHROUGH":"LOCKED"),x,323,15,game.Online(id)?mint:amber,"mono");
    Txt(Game.Projects[id],x,355,30,white,"title",548);
    Txt(info[id],x,413,17,white,"normal",532,false,true);
    Line(x,568,x+535,568,line);
    Txt(game.Online(id)?"Select equipment in the drop manifest. Issue costs apply at launch.":"Research is automatic. No LP required. The purple data case is separate from amber supplies.",x,582,15,soft,"normal",526,false,true);
   }
   Line(30,H-103,W-30,H-103,line);
   Button(31,H-80,198,47,"‹   CREW",()=>{confirmation="";O.screen="bay";});
   Txt("DROP "+O.number+"    /    "+O.job.title.ToUpperInvariant()+"    •    "+O.job.faction.ToUpperInvariant(),253,H-69,16,soft,"mono",W-510);
   if(confirmation!="")Button(W-233,H-80,202,47,"CANCEL PURCHASE",()=>confirmation="");
  }
  void Breakthrough(double x){
   int n=O.discoveriesMade;
   Box(x-10,334,471,160,"111F29","3F6568");Box(x-10,334,4,160,mint);
   Txt(n==2?"DOUBLE BREAKTHROUGH":"RESEARCH BREAKTHROUGH",x+6,344,16,mint,"title");
   Txt(T.research+" / "+Game.Projects.Length+" ONLINE",x+329,345,14,soft,"mono");
   for(int i=0;i<n;i++){
    int id=O.plan+i;double top=372+i*57;
    Plate(id,x+5,top,67);
    Txt(Game.Projects[id],x+86,top+1,18,white,"bold",344);
    Txt(Game.Grants[id],x+86,top+25,14,amber,"normal",364);
   }
   if(n==1)Txt(Mentor+"   /   “"+findings[O.plan]+"”",x+6,434,15,soft,"normal",437,false,true);
  }
 }
}
