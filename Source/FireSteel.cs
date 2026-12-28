using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public bool ConeOrder(Unit u,string key){return key=="Spread"||(key=="Fire"||key=="Sabotage")&&u.Gun.id=="flamer";}
  // Walk a six-step centre line on the major axis. Open a flank on either
  // side in the outer half. Preview and resolution use the same mask.
  Order ConePreview(Order o){
   var u=o.actor;int p=o.cell,origin=u.pos;
   o.range=b.D(origin,p);o.ammo=1;o.weapon=u.Gun.id;
   if(o.key=="Sabotage"&&(!LinkLive||p==origin))return o.No("Use Cut link here");
   if(u.Gun.rounds<1)return o.No("Empty • reload first");
   if(o.range<1||o.range>6||b.Physical(origin,p)<0)return o.No("Choose a clear direction within six");
   int x=origin%b.W,y=origin/b.W,dx=p%b.W-x,dy=p/b.W-y;
   bool horizontal=Math.Abs(dx)>=Math.Abs(dy);
   for(int t=1;t<=6;t++){
    int a=x+(int)Math.Round((double)t*dx/o.range,MidpointRounding.AwayFromZero);
    int h=y+(int)Math.Round((double)t*dy/o.range,MidpointRounding.AwayFromZero);
    int mid=b.P(a,h);
    if(mid<0||b.terrain[mid]=="wall"||b.Physical(origin,mid)<0)break;
    int width=t>=4?1:0;
    for(int i=-width;i<=width;i++){
     int q=b.P(horizontal?a:a+i,horizontal?h+i:h);
     if(q>=0&&b.terrain[q]!="wall"&&b.Physical(origin,q)>=0)o.cone.Add(q);
    }
   }
   if(!o.cone.Contains(p))return o.No("Blocked direction");
   o.pool=u.stats["Combat"];o.mods="Combat "+o.pool;o.Mod(-Penalty(u),"stress");
   var targets=ConeTargets(o).Where(v=>!v.unseen).ToArray();
   int friends=targets.Count(v=>!v.enemy);
   o.info=(friends>0?"DANGER "+friends+" friendly • ":"")+(targets.Length-friends)+" targets • "+(o.key=="Spread"?"push":"ignite");
   if(o.pool<=0)return o.No("Zero dice");
   return o;
  }
  IEnumerable<Unit> ConeTargets(Order o){
   return s.units.Where(v=>v!=o.actor&&!v.Mounted&&!v.dead&&v.buried==0&&b.Cells(v,v.pos).Any(q=>o.cone.Contains(q)));
  }
  void ConeAttack(Order o){
   Unit u=o.actor;u.Gun.rounds--;
   bool fire=o.weapon=="flamer";
   Test(u,o.pool,fire?"Flame":"Spread");var dice=s.lastDice;
   // Capture targets before knockback. A large unit spanning multiple tiles is hit once.
   foreach(var v in ConeTargets(o).OrderByDescending(t=>Distance(u,t)).ToArray()){
    int cover=fire?0:b.Cells(v,v.pos).Where(o.cone.Contains).Min(q=>Math.Max(0,b.Physical(u.pos,q)));
    int hits=Hits(dice.Take(Math.Max(0,dice.Length-cover)).ToArray())-Math.Max(0,v.dodge);v.dodge=-1;
    if(hits<=0){if(!v.unseen)Log(v.name+" • missed");continue;}
    Damage(v,DamageRoll(kit.weapons[o.weapon],hits),u,false,fire);
    if(!v.Ready||v.Sentry||v.Vehicle)continue;
    if(fire)Ignite(v,u,true);
    else if(Test(v,FireControl(v),"Resist push",false)==0)Knockback(u,v,1);
   }
   if(LinkLive&&o.cone.Contains(J.relay)&&Hits(dice)>0)HitLink(DamageRoll(kit.weapons[o.weapon],Hits(dice)));
  }
  int FireControl(Unit v){return Math.Max(0,v.stats["Control"]-Penalty(v));}
  void Ignite(Unit v,Unit u,bool flame){
   if(!v.Ready||v.Sentry||v.Vehicle||v.burn>0)return;
   if(Test(v,FireControl(v),"Resist ignition",false)>0)return;
   v.burn=1;v.igniter=u.id;v.cauterized=flame;Log(v.name+" • Burning");
  }
  void Douse(Unit v){
   if(Test(v,FireControl(v),"Extinguish",false)==0)return;
   v.burn=0;v.igniter=null;v.cauterized=false;Log(v.name+" • fire out");
  }
  void Scorch(Unit v){
   var source=string.IsNullOrEmpty(v.igniter)?null:s.units.FirstOrDefault(t=>t.id==v.igniter);
   Log("Burning • "+v.name);Damage(v,Die(3),source,true,v.cauterized);
   if(!v.Ready){v.burn=0;v.igniter=null;v.cauterized=false;}
  }
 }
}
