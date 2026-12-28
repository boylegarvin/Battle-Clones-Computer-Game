using System;
using System.Linq;
using System.Windows;
namespace BattleClones {
 public partial class Table {
  string category="";
  static readonly string[] AuxLabels={"Standard","Extra Stimgel","","LATW","Second sentry","Motion tracker","Silencer","Smoke × 2"};
  void OpenEquipment(string slot){
   if(!O.chosen[bio]){Notify("Assign this soldier first");return;}
   category=slot;ShowModal(slot=="Primary"?"armoury":"equipment");
  }
  void SlotRow(double x,double y,string slot,string name,string price){
   bool hot=new Rect(x,y,379,39).Contains(pointer);
   Box(x,y,379,39,hot?"31464B":"202D35",hot?mint:line);
   Txt(slot.ToUpperInvariant(),x+11,y+11,13,soft,"mono");
   Txt(name,x+103,y+8,15,white,"bold",181);
   Txt(price,x+288,y+10,13,mint,"mono",66);
   Txt("›",x+358,y+4,21,amber);
   Hit(x,y,379,39,()=>OpenEquipment(slot));
  }
  string LP(int p){return p==0?"FREE":p+" LP";}
  void ManifestCard(double x,Seat seat){
   int i=bio;var l=seat.line;bool suit=O.job.pilot==i,tech=l.role=="Tech";
   var r=game.kit.roles[l.role];string gun=game.Primary(i);
   int side=O.grenadier[i]?1:0,total=r.grenades+(suit?2:0),tube=gun=="rifle"?Math.Min(2,total-side):0;
   Shade(x-25,110,428,121,"001A2229","FF1A2229",90);
   Box(x-25,229,428,H-339,panel);
   Txt(Game.Name(l),x,160,25,white,"title",375);
   Txt(l.role.ToUpperInvariant()+"  /  LV "+l.level+"    CMB "+l.stats[0]+"  CTL "+l.stats[1]+"  CMD "+l.stats[2],x,198,15,mint,"mono");
   Txt(O.chosen[i]?"EQUIPMENT    /    "+(game.CostOf(i)+(suit?4:0))+" LP":"RESERVE    /    ASSIGN TO EQUIP",x,235,14,amber,"mono");
   SlotRow(x,264,"Primary",game.kit.weapons[gun].name,LP(game.WeaponCost(i)));
   SlotRow(x,308,"Sidearm",suit?"Frame flamer":side>0?"Grenade pistol":l.role=="Sniper"||O.auto[i]?"Auto pistol":"Pistol",LP(side+(O.auto[i]?1:0)));
   SlotRow(x,352,"Armour",suit?"Grunt-X4":O.wraith[i]?"Wraith suit":O.shells[i]?"Tortoise":"Standard",LP(suit?4:O.wraith[i]||O.shells[i]?1:0));
   int aux=O.extra[i];SlotRow(x,396,"Auxiliary",AuxLabels[aux],aux==3&&O.job.tank>=0?"ISSUED":LP(aux==0?0:aux==3||aux==4?2:1));
   SlotRow(x,440,"Grenades",(O.incendiary[i]?"Incendiary":"Frag")+" × "+total,LP(O.incendiary[i]?1:0));
   Txt((total-tube-side)+" LOOSE    /    "+tube+" RIFLE    /    "+side+" PISTOL",x,490,14,amber,"mono");
   Txt("Implants    "+(seat.implants.Count>0?string.Join("  +  ",seat.implants):"None"),x,519,15,soft,"normal",378);
   if(tech){
    Button(x,563,177,44,"TECH KIT",()=>{O.sentries[i]=false;if(O.extra[i]==4)O.extra[i]=0;},false,"+1 die on technical tests",!game.HasSentry(i));
    Button(x+187,563,192,44,"SENTRY   /   FREE",()=>O.sentries[i]=true,false,"Deploy a portable sentry instead of the kit",game.HasSentry(i));
   }else Txt(suit?"Suit replaces worn armour and sidearm. Two additional grenades included.":"Select a slot for statistics, issue costs and research requirements.",x,563,15,soft,"normal",376,false,true);
  }
  void EquipmentChoices(){
   int i=bio;var l=T.seats[i].line;bool sniper=l.role=="Sniper",suit=O.job.pilot==i;
   double x=W/2-384,y=H/2-300;
   Box(0,0,W,H,"DA070C10");Box(x,y,768,600,panel,line);Box(x,y,768,4,amber);
   Txt(category.ToUpperInvariant()+"   /   "+Game.Name(l),x+24,y+19,23,white,"title",604);
   Button(x+651,y+17,92,36,"CLOSE",Cancel);
   Txt("ISSUE PER DROP    /    "+O.lp+" LP AVAILABLE",x+24,y+60,15,mint,"mono");
   int index=0;
   Action<string,string,string,bool,string,Action> row=(name,details,cost,selected,lockText,select)=>{
    double top=y+91+index++*71;bool locked=lockText!="",hot=new Rect(x+24,top,720,64).Contains(pointer);
    Box(x+24,top,720,64,selected?"243E41":hot?"303840":dark,selected?mint:line);
    Txt(name,x+40,top+7,17,selected?mint:locked?soft:white);
    Txt(details,x+40,top+33,14,soft,"normal",535);
    Txt(locked?"LOCKED":selected?"EQUIPPED":cost+"  ›",x+617,top+20,15,locked?soft:selected?mint:amber,"mono");
    Hit(x+24,top,720,64,()=>{if(locked){Notify(lockText);return;}select();Cancel();},locked?lockText:"");
   };
   Func<int,string> need=id=>game.Online(id)?"":"Requires "+Game.Projects[id];
   if(category=="Auxiliary"){
    row("Standard issue","Leave the auxiliary slot empty.","FREE",O.extra[i]==0,"",()=>O.extra[i]=0);
    row("Extra Stimgel","One additional medical pack.","1 LP",O.extra[i]==1,"",()=>O.extra[i]=1);
    row("Disposable LATW","Tier 2 rocket • range 20 • radius 2 • costs 2 AP to fire.",O.job.tank>=0?"ISSUED":"2 LP",O.extra[i]==3,!game.CanRocket?need(Game.Ordnance):O.extra[i]!=3&&O.extra.Contains(3)?"One rocket per squad":"",()=>O.extra[i]=3);
    row("Second sentry","Carry another automatic turret • range 12 • 60 rounds.","2 LP",O.extra[i]==4,l.role=="Tech"&&game.HasSentry(i)?"":"Select a Tech with a sentry",()=>O.extra[i]=4);
    row("Motion tracker","Replaces Search with Scan • range 12 • +1 detection die.","1 LP",O.extra[i]==5,"",()=>O.extra[i]=5);
    row("Silencer","Silent standard rifle • only Snipers retain bonus damage.","1 LP",O.extra[i]==6,l.role=="Heavy"||O.alt[i]||!string.IsNullOrEmpty(O.special[i])?"Requires a standard assault or sniper rifle":"",()=>O.extra[i]=6);
    row("Smoke grenades × 2","Block sight for 2–4 rounds. Separate from offensive grenades.","1 LP",O.extra[i]==7,"",()=>O.extra[i]=7);
    return;
   }
   if(category=="Sidearm"){
    if(suit)row("Battleframe flamer","Part of the Grunt-X4. Change armour to use other sidearms.","FREE",true,"",()=>{});
    else{
     row(sniper?"Auto pistol":"Standard pistol",sniper?"Sniper entitlement • burst spends three rounds.":"Range 8 • 15 rounds • d3 damage.","FREE",!O.auto[i]&&!O.grenadier[i],"",()=>O.auto[i]=O.grenadier[i]=false);
     if(!sniper)row("Auto pistol","Range 8 • 20 rounds • three-round burst adds one die.","1 LP",O.auto[i],need(Game.Sidearms),()=>{O.auto[i]=true;O.grenadier[i]=false;});
     row("Grenade pistol","Range 12 • blast 3 • one loaded grenade • reload costs 2 AP.","1 LP",O.grenadier[i],need(Game.Sidearms),()=>{O.grenadier[i]=true;O.auto[i]=false;});
    }
   }else if(category=="Armour"){
    Action clear=()=>{O.wraith[i]=O.shells[i]=false;if(suit)O.job.pilot=-1;};
    row("Standard combat armour","Standard protection • full movement.","FREE",!suit&&!O.wraith[i]&&!O.shells[i],"",clear);
    if(sniper)row("Wraith suit","Sniper • extra movement and one die on stealth checks.","1 LP",O.wraith[i],need(Game.Armour),()=>{clear();O.wraith[i]=true;});
    if(l.role=="Heavy")row("Tortoise armour","Heavy • ignore hits on 5–6 • steps carry farther.","1 LP",O.shells[i],need(Game.Armour),()=>{clear();O.shells[i]=true;});
    row("Grunt-X4 infantry suit","+3 HP • 12-square jump • flamer replaces sidearm • two extra grenades.","4 LP",suit,!game.Online(Game.Frames)?need(Game.Frames):!game.Outdoor?"Outdoor missions only":O.job.pilot>=0&&!suit?"Remove the current Grunt-X4 first":"",()=>{clear();O.auto[i]=O.grenadier[i]=false;O.job.pilot=i;});
   }else{
    row("Fragmentation","d6 + successes • radius 3 • adjacent friendlies can be hit.","FREE",!O.incendiary[i],"",()=>O.incendiary[i]=false);
    row("Incendiary","d6 • radius 3 • Control or burn • ground burns for d3 rounds.","1 LP",O.incendiary[i],need(Game.Incendiaries),()=>O.incendiary[i]=true);
   }
   int panelId=category=="Grenades"?4:category=="Sidearm"?0:suit?6:3;
   Plate(panelId,x+25,y+358,276);
   Txt(category=="Grenades"?"ONE TYPE PER CLONE":category=="Sidearm"?"SHARED AMMUNITION":"SINGLE ARMOUR SLOT",x+327,y+380,17,amber,"mono");
   Txt(category=="Grenades"?"Choose the type for this clone’s entire allocation, including launchers and the two extra grenades in a Grunt-X4. Smoke uses its own supply.":category=="Sidearm"?"The grenade pistol takes one grenade from your allocation. The rifle tube takes up to two of the remainder. Only loose rounds can be thrown or reloaded.":"Wraith and Tortoise are specialist armour. The Grunt-X4 is available to any role on an outdoor mission, once per team.",x+327,y+420,17,white,"normal",390,false,true);
  }
 }
}
