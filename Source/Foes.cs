using System;
using System.Collections.Generic;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  public int Aura(Unit v){return Field&&Pack.Any(z=>(z.role=="Wight"||z.role=="Blight"||z.role=="Shaper")&&b.D(z.pos,v.pos)<=3)?1:0;}
  void Conditions(bool pack){
   if(!Field)return;
   if(pack){
    foreach(var z in Pack.ToList()){
     z.triedFire=false;if(z.burn>0){Scorch(z);z.injured=false;continue;}
     if(z.hp<z.max&&(z.role=="Wight"||z.role=="Purifier"&&!z.injured)&&z.burn==0){
      z.hp=Math.Min(z.max,z.hp+(z.role=="Wight"?1:Die(2)));if(!z.unseen)Log(z.name+" regenerates • "+z.hp+" HP");
     }
     z.injured=false;
    }
   }else{
    foreach(var u in Squad.Where(z=>z.Ready).ToList()){
     if(u.weak>0)u.weak--;
     if(u.poison>0){u.poison--;Log("Venom • "+u.name);Damage(u,1,null,true,attack:false);}
     if(u.Ready&&u.burn>0)Scorch(u);
    }
   }
   Finish();
  }
  void Blood(Unit z){
   if(z.role!="Spider"&&z.role!="Pede")return;
   bool blast=z.role=="Pede";
   foreach(var v in Squad.Where(t=>t.Ready&&!t.Mounted&&b.D(t.pos,z.pos)<=(blast?3:1)&&b.Physical(t.pos,z.pos)>=0).ToList()){
    if(Test(v,v.stats["Control"]-Penalty(v),"Dodge acid")>0)continue;
    Damage(v,Die(blast?6:3),null);if(blast&&v.Ready)v.burn=1;
   }
  }
  Order HostileOrder(Unit z,List<Unit> live){
   string r=z.role;
   if(!Field||r=="Raptor"||r=="Behemoth"||r=="Canine")return null;
   if(z.tier==2||r=="Guard"||r=="Crab"||r=="Choir"||r=="Scorcher")return MetalAttack(z,live);
   var power=Ability(z,live);if(power!=null)return power;
   if(r!="Purifier"&&r!="Wight"&&r!="Vitarch"&&r!="Spider"&&r!="Pede")return Variant(z,live);
   int range=r=="Purifier"&&z.shots<10?20:r=="Wight"&&z.shots<12?18:r=="Vitarch"?10:1;
   var v=live.Where(x=>b.D(z.pos,x.pos)<=range&&b.Sight(z.pos,x.pos)>=0).OrderBy(x=>b.D(z.pos,x.pos)).FirstOrDefault();
   if(v==null)return null;
   bool close=b.D(z.pos,v.pos)==1&&r!="Vitarch";
   string key=close?(r=="Wight"?"Corrupted touch":r=="Pede"?"Venom":r=="Spider"?"Fangs":"Mechanical strike"):r=="Purifier"?"Plasma":r=="Wight"?"Necro rifle":"Mind lash";
   z.hidden=false;z.ap--;if(!close)z.shots++;
   var o=new Order{actor=z,target=v,key=key,weapon="bite",cell=v.pos,from=z.pos};
   int hits=Test(z,z.stats["Combat"]-(close||r=="Purifier"||r=="Vitarch"?0:b.Sight(z.pos,v.pos)),z.name+" • "+key);
   if(v.dodge>=0){hits-=v.dodge;v.dodge=-1;}
   if(hits>0){
    int prior=v.hp;Damage(v,Die(close?3:6)+Extra(hits),z,r=="Vitarch");
    if(close&&r=="Wight"&&z.burn==0)z.hp=Math.Min(z.max,z.hp+prior-v.hp);
    if(v.Ready&&!v.Sentry&&!v.Vehicle){
     if(key=="Plasma")v.burn=1;
     if(key=="Venom"&&Test(v,v.stats["Control"]-Penalty(v),"Resist poison")==0)v.poison=Die(3);
     if(key=="Necro rifle"&&Test(v,v.stats["Command"]-Aura(v),"Resist weakening")==0)v.weak=1+Die(3);
     if(key=="Mind lash"&&Test(v,v.stats["Command"]-Penalty(v),"Psionic amplifier")==0){v.stun=true;Stress(v);}
    }
   }
   Finish();return o;
  }
 }
}
