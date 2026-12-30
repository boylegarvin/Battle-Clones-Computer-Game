using System;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  public const int Sidearms=0,Ordnance=1,Energy=2,Armour=3,Incendiaries=4,SurgeryTech=5,Frames=6,Vehicles=7,Walkers=8;
  public static readonly string[] Projects={"Advanced Sidearms","Specialist Ordnance","Directed Energy Weapons","Advanced Armour","Incendiary Weapons","Cybernetic Surgery","Battleframe Fabrication","Heavy Vehicles","Battlemechs"};
  public static readonly string[] Grants={"Auto pistol and grenade pistol","LATW and anti-materiel rifle","Laser carbine and heavy beam laser","Wraith suit and Tortoise armour","Psycho shotgun and incendiary grenades","Adrenal and subdermal implants","Grunt, Starhammer, Shadow and Medic","Combat APC and main battle tank","Manticore and Goliath walkers"};
  public bool Online(int id){return T!=null&&id>=0&&id<Projects.Length&&T.research>id;}
  public int FindPlans(){
   return !Field||BossStage||Op.number>=20||Op.plan>=0||T.research>=Projects.Length?-1:J.data;
  }
  public string Surgery(int slot,string part){
   var a=T.seats[slot];var l=a.line;
   if(!Field||Op.screen!="technology"||Op.locked||Op.paid||T.ending!=""||!Online(SurgeryTech))return "Surgery unavailable";
   if(a.lost)return "No active body";
   if(a.implants.Contains(part))return "Installed";
   if(a.implants.Count>=(l.level>=3?2:1))return l.level<3?"Second slot at level 3":"Slots full";
   if(part=="Adrenal"){if(l.stats[1]<3)return "Requires Control 3";}
   else if(part!="Subdermal"||l.feats.Contains("Armor Expert"))return "Incompatible";
   return Op.lp<3?"Insufficient LP":"";
  }
  public bool Install(int slot,string part){
   if(Surgery(slot,part)!="")return false;
   var a=T.seats[slot];a.implants.Add(part);Op.lp-=3;T.labSpent+=3;
   T.ledger.Add(Name(a.line)+" • "+part+" installed • −3 LP • "+Op.lp+" left");
   return true;
  }
  public bool PlansHere(Unit u){return FindPlans()>=0&&b.D(u.pos,J.data)<=1&&b.Sight(u.pos,J.data)>=0;}
  public void TakeCache(Unit u,bool plans){
   if(plans){
    if(!PlansHere(u))return;
    Op.plan=T.research;Op.courier=u.id;
    Log(u.name+" • research data secured • extract this carrier and win");
   }else{
    Op.cache=true;Op.salvagers.Add(u.id);
    Log(Field?"Cargo tagged • complete mission to collect":"Winch tagged for recovery");
   }
   if(!plans&&Field&&J.jammer&&J.patrol.Pending){J.patrol.cut=true;Log("Orders intercepted • scheduled patrol cancelled");}
  }
  public static int AdvanceCount(int level,int percentile){
   return Math.Max(0,Math.Min(Projects.Length-level,percentile<=15?2:1));
  }
  public void RecoverPlans(bool win){
   if(Op.plan<0||Op.delivered)return;
   Op.delivered=win&&Op.evac.Contains(Op.courier);
   string msg="Research data lost • no advance";
   if(Op.delivered){
    // One stable percentile per successful assignment, independent of combat.
    Op.researchRoll=new Random(s.seed^0x531491^(Op.number*78091)).Next(1,101);
    Op.plan=T.research;Op.discoveriesMade=AdvanceCount(T.research,Op.researchRoll);
    T.research+=Op.discoveriesMade;
    msg=(Op.discoveriesMade>1?"Double breakthrough":"Research breakthrough")+" • "+string.Join(" + ",Projects.Skip(Op.plan).Take(Op.discoveriesMade))+" • 0 LP";
   }
   T.ledger.Add(msg);Log(msg);
  }
  public bool AntiIssue{get{return Field&&(Online(Ordnance)||J.tank>=0);}}
  public bool SelectPrimary(int i,string option){
   var role=T.seats[i].line.role;
   if(option=="alt"&&(role=="Sniper"||!Online(Energy)))return false;
   if(option=="amr"&&!AntiIssue)return false;
   if(option=="psycho"&&!Online(Incendiaries))return false;
   if(!new[]{"","alt","amr","shotgun","flamer","psycho"}.Contains(option))return false;
   Op.alt[i]=option=="alt";Op.special[i]=Op.alt[i]?"":option;
   if(option!=""&&Op.extra[i]==6)Op.extra[i]=0;
   return true;
  }
  public bool FreeRifle(int i){
   return Field&&J.tank>=0&&!Enumerable.Range(0,i).Any(j=>Op.chosen[j]&&Primary(j)=="amr");
  }
  public int WeaponCost(int i){
   string id=Primary(i);return id=="amr"?(FreeRifle(i)?0:2):id=="flamer"?1:id=="beam"||id=="psycho"?2:0;
  }
  public string Primary(int i){
   if(!string.IsNullOrEmpty(Op.special[i]))return Op.special[i];
   string role=T.seats[i].line.role;
   return !Op.alt[i]?kit.roles[role].primary:role=="Heavy"?"beam":"carbine";
  }
  public bool IssueOK(int i){
   string role=T.seats[i].line.role;
   string pick=Op.special[i];
   return (string.IsNullOrEmpty(pick)||!Op.alt[i]&&(pick=="amr"&&AntiIssue||pick=="shotgun"||pick=="flamer"||pick=="psycho"&&Online(Incendiaries)))&&
    (!Op.alt[i]||role!="Sniper"&&Online(Energy))&&
    (!Op.auto[i]||role!="Sniper"&&!Op.grenadier[i]&&Online(Sidearms)&&Op.frames[i]==0)&&
    (!Op.grenadier[i]||Online(Sidearms)&&Op.frames[i]==0)&&(!Op.incendiary[i]||Online(Incendiaries))&&
    (!Op.wraith[i]||Online(Armour)&&role=="Sniper"&&Op.frames[i]==0)&&Op.extra[i]!=2&&Op.extra[i]>=0&&Op.extra[i]<=7&&(!Op.shells[i]||Online(Armour)&&role=="Heavy"&&Op.frames[i]==0)&&
    (Op.extra[i]!=6||role!="Heavy"&&!Op.alt[i]&&string.IsNullOrEmpty(pick));
  }
  public void Equip(int i,Unit u){
   var k=u.kit;u.implants.AddRange(T.seats[i].implants);
   if(Op.alt[i]||!string.IsNullOrEmpty(Op.special[i])){
    k.guns[0].id=Primary(i);k.guns[0].rounds=kit.weapons[Primary(i)].capacity;k.frags+=k.loaded;k.loaded=0;
   }
   if(Op.auto[i])k.guns[1]=new Gun{id="auto",rounds=20,spares=2};
   if(Op.grenadier[i]){
    // Reserve a round from the same allowance before filling the rifle tube.
    if(k.frags>0)k.frags--;else k.loaded--;
    k.guns[1]=new Gun{id="grenadier",rounds=1};
   }
   k.incendiary=Op.incendiary[i];
   if(Op.wraith[i])k.armour="wraith";
   k.tracker=Op.extra[i]==5;k.silenced=Op.extra[i]==6;k.smoke=Op.extra[i]==7?2:0;
  }

 }
}
