using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public IEnumerable<Unit> Guns{get{return s.units.Where(v=>v.Sentry&&v.Ready);}}
  void IssueTurrets(Unit tech,int count){
   tech.kit.gear="Sentry";var r=kit.roles["Sentry"];
   for(int i=1;i<=count;i++){
    var gun=new Unit{id=tech.id+"-turret-"+i,owner=tech.id,name="Sentry "+i,role="Sentry",hp=r.hp,max=r.hp,pos=-1};
    gun.kit.armour=r.armour;
    gun.stats["Combat"]=r.stats[0];gun.stats["Control"]=2;gun.stats["Command"]=2;
    gun.kit.guns=new[]{new Gun{id="sentry",rounds=kit.weapons["sentry"].capacity}};
    tech.kit.packed.Add(gun);
   }
  }
  Order TurretPreview(Order o){
   Unit tech=o.actor;int p=o.cell;
   if(tech.role!="Tech"||tech.prone)return o.No("A standing Tech is required");
   if(b.D(tech.pos,p)!=1||b.Sight(tech.pos,p)<0)return o.No("Choose an adjacent square with clear access");
   bool setup=o.key=="Set up";
   if(setup){
    if(tech.kit.packed.Count==0||SeenAt(p)!=null||b.Solid(p)||Op!=null&&(p==Op.core||Field&&(J.points.Contains(p)||p==J.cache||p==J.data||LinkLive&&p==J.relay)||ReturnDrop&&(p==Relay(0)||p==Relay(1))||m.entries.Any(q=>PointAt(q)==p)))return o.No("Choose a clear square away from objectives and entrances");
   }else if(o.target==null||!o.target.Sentry||o.target.owner!=tech.id)return o.No("Select your adjacent sentry");
   var gun=setup?tech.kit.packed[0]:o.target;
   o.info=gun.name+" • "+gun.hp+" HP • "+gun.Gun.rounds+" rounds"+(tech.fieldAction?" • uses Tech action":"");
   return o;
  }
  void HandleTurret(Order o){
   var tech=o.actor;
   if(tech.fieldAction)Log("Tech action used • 1 regular AP saved");
   tech.fieldAction=false;
   if(o.key=="Set up"){
    var gun=tech.kit.packed[0];tech.kit.packed.RemoveAt(0);gun.pos=o.cell;s.units.Add(gun);
    Log(gun.name+" online • "+b.Label(o.cell)+" • "+gun.Gun.rounds+" rounds");
   }else{
    var gun=o.target;s.units.Remove(gun);gun.pos=-1;tech.kit.packed.Add(gun);
    Log(gun.name+" packed • "+gun.hp+" HP • "+gun.Gun.rounds+" rounds");
   }
   b.Index(s);
  }
  public Order SentryTarget(Unit gun){
   if(gun.hold||!gun.Sentry||!gun.Ready||gun.pos<0||gun.Gun.rounds<=0)return null;
   var w=kit.weapons["sentry"];
   var pick=(from enemy in Visible from p in b.Cells(enemy,enemy.pos)
    let dist=b.D(gun.pos,p) where dist<=w.range
    let cover=b.Sight(gun.pos,p) where cover>=0
    orderby dist,cover,p select new {enemy,p,dist,cover}).FirstOrDefault();
   if(pick==null)return null;
   bool burst=gun.Gun.rounds>=w.burst;
   var shot=new Order{actor=gun,target=pick.enemy,key=burst?"Burst":"Fire",cell=pick.p,from=gun.pos,range=pick.dist,cover=pick.cover,
    pool=gun.stats["Combat"],weapon="sentry",ammo=burst?w.burst:1,ap=0,mods="Sentry • Combat "+gun.stats["Combat"]};
   if(burst)shot.Mod(1,"burst");
   if(shot.range==1)shot.Mod(1,"point-blank");
   shot.Mod(-shot.cover,"cover");return shot;
  }
  public List<Order> volley=new List<Order>();
  void FireTurrets(){
   volley.Clear();
   foreach(var gun in Guns){
    var o=SentryTarget(gun);if(o==null)continue;
    Log(gun.name+" → "+o.target.name+" • "+(gun.Gun.rounds-o.ammo)+" rounds left");
    Attack(o);Noise(gun.pos,16);UpdateSight();volley.Add(o);
    if(o.target.dead){var tech=Squad.FirstOrDefault(v=>v.id==gun.owner);if(tech!=null)tech.kills++;}
   }
  }
 }
}
