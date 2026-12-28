using System;
using System.Linq;
namespace BattleClones {
 public partial class Table {
  int projectIndex;
  string confirmation="";
  void Lab(){
   confirmation="";projectIndex=Enumerable.Range(0,Game.Projects.Length).FirstOrDefault(i=>!game.Online(i)&&(T.blueprints.Contains(i)));
   O.screen="technology";
  }
  void Pay(string part){
   string key=projectIndex+"/"+bio+"/"+part;
   if(confirmation!=key){confirmation=key;return;}
   confirmation="";
   if(part==""?game.Develop(projectIndex):game.Install(bio,part)){
    Save("auto");Notify(part==""?"Project online":"Implant installed");
   }else Notify("Order refused • check requirements");
  }
  void Technology(){
   double x=W-605;int id=projectIndex,find=game.FindPlans();
   Txt("Technology",31,91,37,white,"title");
   Txt(O.lp+" LP   /   "+(game.Outdoor?"OUTDOOR":"INDOOR")+" DROP",x-320,105,17,mint,"mono");
   Txt(find<0?"Research lasts for this tour. Equipment is issued at deployment.":"Field opportunity   /   "+Game.Projects[find]+" plans at the purple marker",32,143,16,soft,"normal",x-57);
   string[] kit={"Disposable rocket   /   2 LP per drop","Infantry battle suit   /   4 LP per drop","Heavy beam laser   /   2 LP per drop","Auto pistol   /   1 LP per drop","Two implant types   /   3 LP each","Incendiary shotgun   /   2 LP per drop"};
   for(int i=0;i<Game.Projects.Length;i++){
    int n=i;double t=183+i*74;bool live=game.Online(i),ready=T.blueprints.Contains(i);
    string c=live?mint:ready?amber:i==find?white:soft;
    Box(31,t,x-56,67,i==id?"303A40":panel,i==id?amber:line);Box(32,t+1,4,65,c);
    Txt("0"+(i+1),49,t+25,17,c,"mono");Txt(Game.Projects[i],94,t+10,19);
    Txt(kit[i],94,t+36,15,soft,"normal");
    Txt(live?"ONLINE":ready?Game.Costs[i]+" LP":i==find?"ON SITE":"NO PLANS",x-160,t+26,16,c,"mono");
    Hit(31,t,x-56,67,()=>{projectIndex=n;confirmation="";});
   }
   Box(x,68,605,H-171,panel);
   bool surgery=id==4&&game.Online(4);
   Cover(id==1?"clonegearingup.jpg":id==4?"clonesatechoesend.jpg":id==2?"battlecloneaction2.jpg":"USMCstrikeship.jpg",x,68,605,surgery?110:198);
   Shade(x,89,605,surgery?89:177,"001A2229","FF1A2229",90);
   if(id==1)Image("frame.png",x+421,79,145,183);
   x+=31;
   Txt("MENTOR   /   "+Mentor.ToUpperInvariant()+"     +     PROJECT 0"+(id+1),x,surgery?119:208,15,amber,"mono");
   Txt(Game.Projects[id],x,surgery?156:248,31,white,"title");
   if(surgery){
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
     "One LATW per squad. Trade an auxiliary slot and two actions for a single Tier 2 rocket. Range 20, blast radius 2. Keep the point of impact clear of friendlies.",
     "One suit on outdoor deployments. Replaces worn armour and the sidearm. Adds 3 HP, a 12-square jet jump, extra gel and a flamer.",
     "A Heavy can trade the assault cannon for a 30-square laser. It deals 2d6 damage through armour. A failed attack overheats the weapon. Cooling costs one action.",
     "Replace a pistol with an automatic sidearm. A three-round burst adds a Combat die at close range. Snipers already receive one free.",
     "Operate between missions. A booster trades a burst of speed for a metabolic crash. Subdermal armour slows the wearer. The second slot opens at level 3. Implants die with the body.",
     "Psycho Incendiary Auto Shotgun. Range 12. Each magazine holds 18 shells. Fire three for +1 die. Hits deal d6+1 plus successes, doubled at point blank. Failed Control ignites the target."};
    Txt(info[id],x,313,18,white,"normal",534,false,true);
    Line(x,444,x+535,444,line);
    bool known=T.blueprints.Contains(id);
    Txt(!known?"Watch for a purple Plans marker. Spend 2 AP beside it and bring the carrier home on a successful mission. The amber LP cache is separate.":game.Online(id)?"Available in the drop manifest. "+(id==1&&!game.Outdoor?"This battlefield is indoors.":"Issue costs apply only at launch."):"One payment covers this tour. "+(O.lp>=Game.Costs[id]?"After research you will have "+(O.lp-Game.Costs[id])+" LP left.":"Research requires "+Game.Costs[id]+" LP."),x,464,16,soft,"normal",527,false,true);
    string reason=game.Blocked(id);
    if(reason=="")Button(x,560,310,51,(confirmation==id+"/"+bio+"/"?"CONFIRM":"RESEARCH")+"    /    "+Game.Costs[id]+" LP",()=>Pay(""),true);
    else Txt(reason.ToUpperInvariant(),x,571,18,game.Online(id)?mint:amber,"mono");
   }
   Line(30,H-103,W-30,H-103,line);
   Button(31,H-80,198,47,"‹   CREW",()=>{confirmation="";O.screen="bay";});
   Txt("DROP "+O.number+"    /    "+O.job.title.ToUpperInvariant()+"    •    "+O.job.faction.ToUpperInvariant(),253,H-69,16,soft,"mono");
   if(confirmation!="")Button(W-233,H-80,202,47,"CANCEL PURCHASE",()=>confirmation="");
  }
 }
}
