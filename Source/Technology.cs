using System;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  public static readonly string[] Projects={"Specialist ordnance","Grunt-X4 fabrication","Beam weapons","Machine pistols","Cybernetic surgery","Psycho auto shotgun"};
  public static readonly int[] Costs={6,12,8,5,10,8};
  public bool Online(int i){return i==0?T.ordnance:i==1?T.frames:T.projects.Contains(i);}
  public int FindPlans(){
   return !Field||BossStage||J.design<0||Op.plan>=0||T.blueprints.Contains(J.design)?-1:J.design;
  }
  public string Blocked(int id){
   if(!Field||Op.screen!="technology"||Op.locked||Op.paid||T.ending!="")return "Return to ship first";
   if(Online(id))return "Operational";
   if(id==1&&!Outdoor)return "Outdoor authorization required";
   if(!T.blueprints.Contains(id))return "Recover field plans first";
   return Op.lp<Costs[id]?"Insufficient LP":"";
  }
  public bool Develop(int id){
   if(id<0||id>=Projects.Length||Blocked(id)!="")return false;
   if(id==0)return Research();
   if(id==1)return Project();
   T.projects.Add(id);T.labSpent+=Costs[id];Op.lp-=Costs[id];
   T.ledger.Add(Projects[id]+" commissioned • −"+Costs[id]+" LP • "+Op.lp+" left");
   return true;
  }
  public string Surgery(int slot,string part){
   var a=T.seats[slot];var l=a.line;
   if(!Field||Op.screen!="technology"||Op.locked||Op.paid||T.ending!=""||!Online(4))return "Surgery unavailable";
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
    Op.plan=FindPlans();Op.courier=u.id;
    Log(u.name+" • extract with "+Projects[Op.plan]+" plans and win");
   }else{
    Op.cache=true;Op.salvagers.Add(u.id);
    Log(Field?"Cargo tagged • complete mission to collect":"Winch tagged for recovery");
   }
   if(!plans&&Field&&J.jammer&&J.patrol.Pending){J.patrol.cut=true;Log("Orders intercepted • scheduled patrol cancelled");}
  }
  public void RecoverPlans(bool win){
   if(Op.plan<0)return;
   Op.delivered=win&&Op.evac.Contains(Op.courier);
   if(Op.delivered&&!T.blueprints.Contains(Op.plan))T.blueprints.Add(Op.plan);
   string msg=Projects[Op.plan]+(Op.delivered?" • plans delivered":" • plans lost");
   T.ledger.Add(msg);Log(msg);
  }
  public bool SelectPrimary(int i,string option){
   var role=T.seats[i].line.role;
   if(option=="alt"&&(role=="Sniper"||role=="Heavy"&&!Online(2)))return false;
   if(option=="psycho"&&!Online(5))return false;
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
   return (string.IsNullOrEmpty(pick)||!Op.alt[i]&&(pick=="amr"||pick=="shotgun"||pick=="flamer"||pick=="psycho"&&Online(5)))&&
    (!Op.alt[i]||role!="Sniper"&&(role!="Heavy"||Online(2)))&&
    (!Op.auto[i]||role!="Sniper"&&Online(3)&&J.pilot!=i)&&
    (!Op.wraith[i]||role=="Sniper"&&J.pilot!=i)&&Op.extra[i]!=2&&Op.extra[i]>=0&&Op.extra[i]<=7&&(!Op.shells[i]||role=="Heavy"&&J.pilot!=i)&&
    (Op.extra[i]!=6||role!="Heavy"&&!Op.alt[i]&&string.IsNullOrEmpty(pick));
  }
  public void Equip(int i,Unit u){
   var k=u.kit;u.implants.AddRange(T.seats[i].implants);
   if(Op.alt[i]||!string.IsNullOrEmpty(Op.special[i])){
    k.guns[0].id=Primary(i);k.guns[0].rounds=kit.weapons[Primary(i)].capacity;k.frags+=k.loaded;k.loaded=0;
   }
   if(Op.auto[i])k.guns[1]=new Gun{id="auto",rounds=20,spares=2};
   if(Op.wraith[i])k.armour="wraith";
   k.tracker=Op.extra[i]==5;k.silenced=Op.extra[i]==6;k.smoke=Op.extra[i]==7?2:0;
  }

 }
}
