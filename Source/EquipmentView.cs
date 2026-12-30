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
   int i=bio;var l=seat.line;int rig=O.frames[i];bool suit=rig!=0,tech=l.role=="Tech";
   var r=game.kit.roles[l.role];string gun=game.Primary(i);
   int side=O.grenadier[i]?1:0,total=r.grenades+(rig==Rig.Grunt?2:0),tube=gun=="rifle"?Math.Min(2,total-side):0;
   Shade(x-25,110,428,121,"001A2229","FF1A2229",90);
   Box(x-25,229,428,H-339,panel);
   bool hurt=!seat.lost&&seat.hp<game.Maximum(l);
   Txt(Game.Name(l),x,160,25,white,"title",hurt?204:375);
   if(hurt)Button(x+210,156,168,39,"FULL HP   /   1 LP",()=>{
    if(game.Treat(i)){Save("auto");Notify(Game.Name(l)+" • restored to full HP");}else Notify("Medbay requires 1 LP");
   },false,"Restore "+seat.hp+" to "+game.Maximum(l)+" HP now. Stress and trauma stay.");
   Txt(l.role.ToUpperInvariant()+"  /  LV "+l.level+"    CMB "+l.stats[0]+"  CTL "+l.stats[1]+"  CMD "+l.stats[2],x,198,15,mint,"mono");
   Txt(O.chosen[i]?"EQUIPMENT    /    "+game.CostOf(i)+" LP":"RESERVE    /    ASSIGN TO EQUIP",x,235,14,amber,"mono");
   SlotRow(x,264,"Primary",game.kit.weapons[gun].name,LP(game.WeaponCost(i)));
   SlotRow(x,308,"Sidearm",suit?game.kit.weapons[Rig.Weapon[rig]].name:side>0?"Grenade pistol":l.role=="Sniper"||O.auto[i]?"Auto pistol":"Pistol",LP(side+(O.auto[i]?1:0)));
   SlotRow(x,352,"Armour",suit?Rig.Name[rig]:O.wraith[i]?"Wraith suit":O.shells[i]?"Tortoise":"Standard",LP(suit?Rig.Cost[rig]:O.wraith[i]||O.shells[i]?1:0));
   int aux=O.extra[i];SlotRow(x,396,"Auxiliary",AuxLabels[aux],aux==3&&O.job.tank>=0?"ISSUED":LP(aux==0?0:aux==3||aux==4?2:1));
   SlotRow(x,440,"Grenades",(O.incendiary[i]?"Incendiary":"Frag")+" × "+total,LP(O.incendiary[i]?1:0));
   Txt((total-tube-side)+" LOOSE    /    "+tube+" RIFLE    /    "+side+" PISTOL",x,490,14,amber,"mono");
   Txt("Implants    "+(seat.implants.Count>0?string.Join("  +  ",seat.implants):"None"),x,519,15,soft,"normal",378);
   if(tech){
    Button(x,563,177,44,"TECH KIT",()=>{O.sentries[i]=false;if(O.extra[i]==4)O.extra[i]=0;},false,"+1 die on technical tests",!game.HasSentry(i));
    Button(x+187,563,192,44,"SENTRY   /   FREE",()=>O.sentries[i]=true,false,"Deploy a portable sentry instead of the kit",game.HasSentry(i));
   }else Txt(suit?Rig.Systems[rig]:"Select a slot for statistics, issue costs and research requirements.",x,554,15,soft,"normal",376,false,true);
  }
  void EquipmentChoices(){
   int i=bio;var l=T.seats[i].line;bool sniper=l.role=="Sniper",suit=O.frames[i]!=0;
   if(category=="Armour"){ArmourChoices(i);return;}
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
    if(suit)row(game.kit.weapons[Rig.Weapon[O.frames[i]]].name,"Integrated in the "+Rig.Name[O.frames[i]]+". Change armour to use other sidearms.","FREE",true,"",()=>{});
    else{
     row(sniper?"Auto pistol":"Standard pistol",sniper?"Sniper entitlement • burst spends three rounds.":"Range 8 • 15 rounds • d3 damage.","FREE",!O.auto[i]&&!O.grenadier[i],"",()=>O.auto[i]=O.grenadier[i]=false);
     if(!sniper)row("Auto pistol","Range 8 • 20 rounds • three-round burst adds one die.","1 LP",O.auto[i],need(Game.Sidearms),()=>{O.auto[i]=true;O.grenadier[i]=false;});
     row("Grenade pistol","Range 12 • blast 3 • one loaded grenade • reload costs 2 AP.","1 LP",O.grenadier[i],need(Game.Sidearms),()=>{O.grenadier[i]=true;O.auto[i]=false;});
    }
   }else{
    row("Fragmentation","d6 + successes • radius 3 • adjacent friendlies can be hit.","FREE",!O.incendiary[i],"",()=>O.incendiary[i]=false);
    row("Incendiary","d6 • radius 3 • Control or burn • ground burns for d3 rounds.","1 LP",O.incendiary[i],need(Game.Incendiaries),()=>O.incendiary[i]=true);
   }
   if(suit&&category=="Sidearm"){
    int id=O.frames[i];Image("rig"+id,x+54,y+319,233,233);
    Txt(Rig.Name[id],x+327,y+344,22,Rig.Accent[id],"title");
    Txt(Rig.Systems[id],x+327,y+392,17,white,"normal",380,false,true);
    Txt(id==Rig.Hammer?"Use Missile and Plasma directly.":"Use Switch to equip this weapon.",x+327,y+504,16,mint);
    return;
   }
   int panelId=category=="Grenades"?4:0;
   Plate(panelId,x+25,y+358,276);
   Txt(category=="Grenades"?"ONE TYPE PER CLONE":"SHARED AMMUNITION",x+327,y+380,17,amber,"mono");
   Txt(category=="Grenades"?"Choose the type for this clone’s entire allocation, including launchers and the two extra grenades in a Grunt-X4. Smoke uses its own supply.":"The grenade pistol takes one grenade from your allocation. The rifle tube takes up to two of the remainder. Only loose rounds can be thrown or reloaded.",x+327,y+420,17,white,"normal",390,false,true);
  }
 }
}
