using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public class Order {
  public string key,error="",mods="",info="",weapon;
  public int ap=1,cell,from,pool,ammo,range,cover;
  public Unit actor,target;
  public List<int> cone=new List<int>();
  public List<int> path=new List<int>();
  public bool Valid{get{return error=="";}}
  public Order No(string why){error=why;return this;}
  public void Mod(int n,string label){if(n==0)return;pool+=n;mods+=(n>0?" +":" ")+n+" "+label;}
 }
 public partial class Game {
  public Mission m;
  public Kit kit;
  public State s;
  public Board b;
  public Unit Selected{get{return s.units[s.selected];}}
  public IEnumerable<Unit> Squad{get{return s.units.Where(x=>!x.enemy&&!x.Sentry&&!x.Vehicle);}}
  public IEnumerable<Unit> Pack{get{return s.units.Where(x=>x.enemy&&x.Ready);}}
  public Role Role(Unit u){return kit.roles[u.role];}
  public Unit At(int p){return p<0||p>=b.N||b.occupancy[p]==0?null:s.units[b.occupancy[p]-1];}
  public Game(Mission map,Kit gear,State state){
   m=map;kit=gear;s=state;b=new Board(m);b.Index(s);
  }
  public Unit Create(string id,string role,int pos,Line line){
   var r=kit.roles[role];var stats=line==null?r.stats:line.stats;
   if(line!=null&&(stats.Sum()!=8+line.improved.Count||stats.Any(x=>x<1||x>5)))throw new ArgumentException("Invalid stats for "+id);
   var u=new Unit{id=id,tier=r.tier,width=r.span>0?r.span:r.size,height=r.size,unstoppable=r.unstoppable,line=line,role=role,enemy=line==null,hp=r.hp,max=r.hp,pos=pos,ap=r.actions,
    name=line==null?id:line.first+"-"+line.iteration+" "+line.last,reroll=r.reroll,focus=r.focus};
   u.stats["Combat"]=stats[0];u.stats["Control"]=stats[1];u.stats["Command"]=stats[2];
   u.kit.armour=r.armour;u.kit.gear=r.gear;
   if(line!=null){
    var k=u.kit;
    k.guns=new[]{new Gun{id=r.primary,rounds=kit.weapons[r.primary].capacity,spares=r.mags-1},
     new Gun{id=r.secondary,rounds=kit.weapons[r.secondary].capacity,spares=2}};
    k.gel=r.gel;k.loaded=r.primary=="rifle"?Math.Min(2,r.grenades):0;k.frags=r.grenades-k.loaded;
   }
   if(u.Vehicle){
    u.enemy=!Assets.Contains(role);
    u.kit.guns=new[]{new Gun{id=r.primary,rounds=kit.weapons[r.primary].capacity},new Gun{id=r.secondary,rounds=kit.weapons[r.secondary].capacity}};
   }
   s.units.Add(u);return u;
  }
  public void Start(int seed,int formation){
   s=new State{seed=seed,rng=(uint)seed|0x80000000u,mission=m.id};
   foreach(var v in m.squad){
    var l=Files.Json.Deserialize<Line>(Files.Json.Serialize(v));Create(l.id+"-"+l.iteration,l.role,0,l);
   }
   for(int i=0;i<m.hostiles.Length;i+=2)Create("Hound "+(i/2+1),"Canine",b.P(m.hostiles[i],m.hostiles[i+1]),null);
   Formation(formation);
  }
  public void Formation(int f){
   if(s.phase!="deploy")return;
   s.formation=f;var a=Op!=null&&!Inside&&(!Field||J.site==6)?spec.formations[f]:m.formations[f];
   for(int i=0;i<a.Length&&i<Squad.Count()*2;i+=2)s.units[i/2].pos=b.P(a[i],a[i+1]);
   b.Index(s);if(Field)UpdateSight();
  }
  public bool Place(Unit u,int p){
   if(s.phase!="deploy"||u.dead||u.enemy||b.Fit(u,p)==0||!b.Cells(u,p).All(x=>b.zone[x]))return false;
   u.pos=p;b.Index(s);UpdateSight();return true;
  }
  public int Stride(Unit u){return Role(u).stride+(u.kit.armour=="wraith"?1:0)-(u.implants.Contains("Subdermal")?1:0);}
  public bool Engaged(Unit u){return !u.cloaked&&Visible.Any(v=>b.Adj(u,u.pos,v));}
  public bool Hunter(Unit u){return u.role=="Canine"&&Pack.Any(v=>v.role=="Canine"&&v!=u&&Distance(u,v)<=Role(u).packRadius);}
  public int Distance(Unit a,Unit v){return b.Cells(a,a.pos).Min(x=>b.Cells(v,v.pos).Min(y=>b.D(x,y)));}
  public int Penalty(Unit u){return (u.weak>0?1:0)+(u.shock>0?1:0)+(u.trauma?1:0)+(u.crash>0?1:0);}
  public IEnumerable<Unit> Blast(int p,int radius){
   if(p<0)yield break;
   foreach(var u in s.units)if(!u.dead&&!u.Mounted&&u.buried==0&&b.Cells(u,u.pos).Any(x=>b.D(x,p)<=radius&&b.Physical(p,x)>=0))yield return u;
  }
  public static bool Immediate(string key){return new[]{"Inject","Cloak","Shield","Board","Driver","Gunner","Patch","Extinguish","Hold","Release","Sabotage","Cut link","Breech","Search","Cool","Scan","Boost","Dodge","Reload","Switch","Stand","Load tube"}.Contains(key);}
  public static bool Walk(string key){return key=="Move"||key=="Break"||key=="Force"||key=="Sneak";}
  public static bool Explosive(string key){return key=="Missile"||key=="Throw"||key=="Launch"||key=="LATW";}
  public static int Cost(Unit u,Role r,string key){
   if(key=="Inject"||key=="Boost"||key=="Release"||key=="Hold")return 0;
   if(key=="Cut link"||key=="Sabotage"&&(u.Gun.id=="sniper"||u.Gun.id=="amr"))return 2;
   if(key=="Breech"||key=="Patch"||key=="Plans")return 2;
   if(key=="Set up"||key=="Pack up")return u.fieldAction?1:2;
   if(key=="Stimgel")return r.healAP;
   if(key=="Reload"&&u.Gun.id!="grenadier"&&u.Has("Rapid Reload"))return 1;
   return new[]{"Disable","Download","Strike","LATW","Aim","Reload","Stabilize","Force","Load tube"}.Contains(key)?2:1;
  }
  public string[] Menu(Unit u){
   if(u.Mounted)return Stations(u);
   var a=new List<string>();var gun=kit.weapons[u.Gun.id];
   var hull=APC;
   if(hull!=null&&hull.Ready&&b.Adj(u,u.pos,hull)&&!u.prone){
    if(!u.frame&&u.burn==0&&!Engaged(u)&&Vacancy(hull))a.Add("Board");
    if(CanPatch(u,hull))a.Add("Patch");
   }
   if(Field){
    if(!u.kit.tracker)a.Add("Search");
    if(u.kit.smoke>0)a.Add("Smoke");
    if(AtLink(u))a.Add("Cut link");
    if(LinkLive&&u.Gun.id!="grenadier")a.Add("Sabotage");
    if(Guns.Any(g=>g.owner==u.id))a.Add(Guns.Any(g=>g.owner==u.id&&g.hold)?"Release":"Hold");
   }
   if(PlansHere(u))a.Add("Plans");
   if(u.kit.hot&&u.Gun.id=="beam")a.Add("Cool");
   if(u.kit.tracker)a.Add("Scan");
   if(!u.boosted&&u.implants.Contains("Adrenal"))a.Add("Boost");
   if(u.prone)a.Add("Stand");
   else if(Engaged(u)){a.Add("Break");a.Add("Force");}else a.Add("Move");
   if(u.burn>0)a.Add("Extinguish");if(u.Gun.id=="shotgun")a.Add("Spread");
   if(u.Gun.id=="grenadier"){if(u.Gun.rounds>0)a.Add("Launch");}
   else if(!gun.aimOnly)a.Add("Fire");if(gun.burst>0)a.Add("Burst");
   if(u.Gun.id!="flamer"&&u.Gun.id!="grenadier")a.Add("Aim");a.Add(u.rig==Rig.Hammer?"Plasma":"Knife");
   if(u.kit.frags>0)a.Add("Throw");
   if(u.Gun.id=="rifle"&&(u.kit.loaded>0||u.kit.frags>0))a.Add(u.kit.loaded>0?"Launch":"Load tube");
   a.AddRange(new[]{"Dodge","Stimgel","Stabilize"});
   if(u.kit.slot==0||!u.frame)a.Add("Reload");
   if(u.rig!=Rig.Hammer)a.Add("Switch");
   if(!u.prone&&!Engaged(u))a.Add("Sneak");
   if(u.rig==Rig.Grunt){
    if(!u.jet&&!u.prone)a.Add("Jet");
    if(u.charges>0)a.Add("Inject");
   }
   if(u.rig==Rig.Hammer){
    if(u.kit.guns[1].rounds>0&&!u.missileFired)a.Add("Missile");
    if(u.charges>0&&!u.shield)a.Add("Shield");
   }
   if(u.rig==Rig.Shadow&&!u.cloaked&&u.charges>0)a.Add("Cloak");
   if(u.rig==Rig.Medic&&u.charges>0)a.Add("Dispense");
   if(u.kit.packed.Count>0)a.Add("Set up");
   if(u.role=="Tech"&&Guns.Any(v=>v.owner==u.id))a.Add("Pack up");
   if(u.kit.rocket)a.Add("LATW");
   if(Squad.Any(v=>v!=u&&v.Ready&&b.Adj(u,u.pos,v)&&Engaged(v)))a.Add("Assist");
   if(Squad.Any(v=>v!=u&&v.broken>0))a.Add("Rally");
   return a.ToArray();
  }
  public Order Preview(Unit u,string key,int p,Routes routes=null){
   var r=Role(u);var k=u.kit;
   var o=new Order{key=key,actor=u,from=u.pos,cell=p,target=u.enemy?At(p):SeenAt(p),ap=Cost(u,r,key)};
   var v=o.target;
   if(u.Sentry||u.Vehicle||!u.Ready||s.phase!=(u.enemy?"pack":"squad"))return o.No("Not active");
   if(u.ap<o.ap)return o.No("Requires "+o.ap+" actions");
   if(!u.enemy&&(u.Mounted||CrewAction(key)))return CrewPreview(o,routes);
   if(!u.enemy&&Special(key))return SpecialPreview(o);
   if(!u.enemy&&!Menu(u).Contains(key))return o.No("Action unavailable");
   if(Immediate(key)){
    if(key=="Cloak")o.info="Invisible until attack or damage • "+u.charges+" uses left";
    if(key=="Shield")o.info="Absorb 5 damage from the next hit • "+u.charges+" charges";
    if(key=="Inject"){
     if(u.hp>=u.max)return o.No("Already at full health");
     o.info="Restore d6+3 HP to self • "+u.charges+" injections left";
    }
    if((key=="Hold"||key=="Release")&&u.ap==0)return o.No("Select a ready operator");
    if(key=="Hold"||key=="Release")o.info=key=="Hold"?"Sentries hold fire":"Weapons free from the first combat round";

    if(key=="Extinguish"){o.pool=FireControl(u);o.info=o.pool+"d6 Control • end Burning on success";}
    if(key=="Search"){o.pool=Detection(u);o.info="Look for hidden contacts within 8";}
    if(key=="Cut link"){o.pool=u.stats["Control"]+r.tech-Penalty(u)+(u.kit.gear=="Tech kit"?1:0)+(u.Has("Tech Savvy")?1:0);o.info="Disable "+LinkName+" • need "+Need;if(o.pool<Need)return o.No("Insufficient Control");}
    if(key=="Sabotage"){
     var gun=kit.weapons[u.Gun.id];o.cell=J.relay;o.target=null;
     if(u.Gun.id=="flamer")return ConePreview(o);
     o.weapon=u.Gun.id;
     int cover=b.Sight(u.pos,J.relay);
     if(cover<0||b.D(u.pos,J.relay)>gun.range)return o.No("No shot on "+LinkName);
     if(u.Gun.rounds<1||u.Gun.id=="beam"&&k.hot)return o.No("Weapon not ready");
     o.pool=u.stats["Combat"]-Penalty(u)-cover+(u.Gun.id=="sniper"?2:0)-(u.Gun.id=="amr"&&u.role!="Heavy"&&u.rig!=Rig.Hammer?1:0);
     if(o.pool<=0)return o.No("No dice");
     o.info="Shoot "+LinkName+" • "+J.relayHP+" HP";
    }
    if(key=="Cool")o.info="Vent the heavy beam laser";
    if(key=="Boost"){if(u.ap==0)return o.No("Activate during your turn");o.info="+1 AP for d3 turns, then −1 die for d3 turns • once per mission";}
    if(key=="Scan"){o.pool=Detection(u)+1+(u.Has("Enhanced Detection")?1:0);o.info="12 squares • motion / count / location";}
    if(key=="Dodge"){
     if(u.dodge>=0)return o.No("Already dodging");
     o.pool=u.stats["Control"]-Penalty(u)+(u.Has("Quick Reflexes")?1:0);o.info="Defend against the next attack";
    }
    if(key=="Reload"&&u.Gun.id=="grenadier"){
     if(u.Gun.rounds>0)return o.No("Pistol already loaded");
     if(k.frags<1)return o.No("No loose grenades");
     o.info="Load one loose grenade into the pistol";
    }else if(key=="Reload"){
     if(u.Gun.spares<=0)return o.No("No spare magazines");
     if(u.Gun.rounds==kit.weapons[u.Gun.id].capacity)return o.No("Magazine full");
     o.info="Discard remaining rounds and reload";
    }
    if(key=="Load tube")o.info="Transfer "+Math.Min(2,k.frags)+" loose grenade(s) into the launcher";
    if(key=="Switch")o.info="Equip "+kit.weapons[k.guns[1-k.slot].id].name;
    return o;
   }
   if(p<0||p>=b.N)return o.No("Choose a square");
   if(key=="Smoke"){if(b.Solid(p)||b.D(u.pos,p)>16||b.Physical(u.pos,p)<0)return o.No("Open ground within 16");o.info=k.smoke+" left • radius 3 • d3+1 rounds";return o;}
   if(key=="Jet"){if(b.Fit(u,p,true)==0||p==u.pos||b.D(u.pos,p)>12)return o.No("Choose open ground within 12");o.info="Jet over cover • once per drop";return o;}
   if(key=="Set up"||key=="Pack up")return TurretPreview(o);
   if(Walk(key)){
    if(u.prone)return o.No("Stand up first");
    if(!u.enemy&&Engaged(u)&&key=="Move")return o.No("Disengage first");
    if(key=="Sneak"&&p==u.pos&&Field){
     if(!CanHide(u)||u.cloaked)return o.No("Move into cover or break sight first");
     o.path.Add(p);o.info="Hide here • "+SneakDice(u,p,true)+"d6 stealth";return o;
    }
    if(b.Fit(u,p,!u.enemy)==0||p==u.pos)return o.No("Occupied or blocked");
    int limit=key=="Sneak"?SneakRange(u):Stride(u);var route=routes??b.Paths(u,limit,!u.enemy);o.path=route.Path(p);
    if(o.path.Count==0||route.cost[p]>limit)return o.No("Beyond movement allowance");
    o.info=route.cost[p]+" / "+limit+" movement";
    if(key=="Sneak")o.info+=" • "+SneakDice(u,p,o.path.Count==1)+"d6 stealth";
    if(key=="Break"||key=="Force"){
     o.pool=u.stats["Control"]+(key=="Force"?1:0)+(u.assisted?1:0)-Penalty(u);
     o.info+="  ·  "+o.pool+"d6 Control";
    }
    return o;
   }
   if(key=="Dispense"||key=="Stimgel"||key=="Stabilize"||key=="Assist"||key=="Rally"){
    if(v==null||v.Sentry||v.Vehicle||v.enemy||(u!=v&&!b.Adj(u,u.pos,v)))return o.No("Select an adjacent clone");
    if(key=="Assist"||key=="Rally"){
     if(v==u||!v.Ready||(key=="Assist"?(!Engaged(v)||v.assisted):v.broken<=0))return o.No("No eligible ally here");
     o.info=key=="Assist"?"+1 Control to disengage":"Command to end mental break";return o;
    }
    if(key=="Dispense"&&v==u)return o.No("Select a wounded adjacent ally");
    if(key!="Dispense"&&k.gel==0)return o.No("Out of Stimgel");
    if(key=="Stabilize"){
     if(v.hp!=0)return o.No("Target must be bleeding");
     o.pool=u.stats["Control"]+r.aid-Penalty(u)+(u.rig==Rig.Medic?1:0);o.info=o.pool+"d6 Control"+(u.rig==Rig.Medic?" (scanner +1)":"")+" • 1 HP, fire out, prone + stunned";
    }else{
     if(!v.Ready)return o.No("Use Stabilize for bleeding");
     if(v.hp>=v.max)return o.No("Already at full health");
     o.info=(key=="Dispense"?"Suit dispenser • ":"")+(u.Has("Field Medic")?"Restore 1d6 + 5 HP":"Restore 1d6 + 3 HP");
    }
    return o;
   }
   if(!u.enemy&&ConeOrder(u,key))return ConePreview(o);
   bool frag=Explosive(key),tube=key=="Launch",melee=key=="Knife"||key=="Plasma"||u.enemy;
   if(!frag&&(v==null||v.dead||v.enemy==u.enemy))return o.No("Select a hostile");
   if(frag&&b.Solid(p))return o.No("Aim at open ground");
   bool pistol=tube&&u.Gun.id=="grenadier";
   if(frag&&key!="LATW"&&key!="Missile"&&(pistol?u.Gun.rounds:tube?k.loaded:k.frags)<=0)return o.No("No grenades");
   o.weapon=u.enemy?key.ToLowerInvariant():key=="LATW"?"latw":key=="Missile"?"missile":key=="Plasma"?"plasma":melee?"blade":frag?(k.incendiary?"incendiary":"frag"):u.Gun.id;
   var w=kit.weapons[o.weapon];
   o.from=b.Cells(u,u.pos).OrderBy(a=>b.Sight(a,p)<0?1000:b.D(a,p)).First();
   o.range=b.D(o.from,p);
   if(o.range>(tube&&!pistol?20:w.range))return o.No("Out of range");
   if(melee&&!b.Adj(u,u.pos,v))return o.No("No melee contact");
   if(!Field&&!u.enemy&&!frag&&v.hidden&&o.range>2)return o.No("Concealed • use explosives or approach within two");
   o.cover=b.Sight(o.from,p);if(o.cover<0)return o.No("Full cover blocks sight");
   if(Field&&!u.enemy&&!frag&&v.width==1&&Pack.Any(z=>z.role=="Tank"&&Distance(z,v)<=1&&Distance(z,u)<o.range))o.cover=Math.Min(2,o.cover+1);
   o.pool=u.stats["Combat"];o.mods="Combat "+o.pool;
   o.Mod(-Penalty(u),"stress");
   if(u.enemy&&Hunter(u))o.Mod(1,"Pack Hunter");
   if(frag){
    if(!tube&&key!="LATW"&&key!="Missile"){o.Mod(r.throwBonus,"Heavy");if(o.range>6)o.Mod(-1,"long throw");}
    var hits=Blast(p,w.blast).Where(t=>!t.unseen).ToList();
    o.info=hits.Count(z=>z.enemy)+" hostiles / "+hits.Count(z=>!z.enemy)+" allies • "+Math.Round(100*Math.Pow(2.0/3,Math.Max(0,o.pool)*(u.reroll>0?2:1)))+"% scatter d"+(tube?3:6);
    if(o.weapon=="incendiary")o.info="FIRE d3 rounds • "+o.info;
    if(key=="Missile")o.info="2d6 • blast 3 • "+hits.Count(z=>z.enemy)+" hostiles / "+hits.Count(z=>!z.enemy)+" allies • no scatter";
    if(key=="LATW")o.info=hits.Count(z=>z.enemy)+" hostiles / "+hits.Count(z=>!z.enemy)+" allies • d6+1 • no scatter";
   }else if(!melee){
    o.ammo=key=="Burst"?w.burst:1;
    if(u.Gun.rounds<o.ammo)return o.No("Insufficient ammo");
    if(o.weapon=="beam"&&k.hot)return o.No("Overheated • Cool for 1 AP");
    if(o.weapon=="carbine"&&key=="Aim")o.Mod(1,"laser");
    if(o.weapon=="rifle")o.Mod(r.rifle,"Assault");
    if(w.heavy&&!r.heavy&&u.rig!=Rig.Hammer)o.Mod(-1,"heavy");
    if(key=="Burst")o.Mod(u.Has("Burst Mastery")?2:1,"burst");
    if(o.range==1)o.Mod(1,"point-blank");
    o.Mod(-o.cover,"cover");
    if(key=="Aim"){o.Mod(1,"aim");if(u.rig==Rig.Shadow)o.Mod(1,"targeting");if(o.weapon=="sniper")o.Mod(1,"scope");}
   }
   if(!frag)o.info=w.dice+"d"+w.sides+(o.weapon=="sniper"?" +3 per extra":" + extras");
   if(o.weapon=="plasma")o.info="d3 + extras • ignores armour • Control or burn";
   if(o.weapon=="blaster")o.info="d6 + extras • no position reveal";
   if(o.weapon=="amr")o.info="T2 • d6+2 + extras";
   if(w.tier>1&&(v==null||v.tier<2))o.Mod(-1,"vs T1");
   if(w.tier==2&&!frag&&v.tier==1)o.info+=" • ×2 bypass";
   if(w.tier==1&&!frag&&v.tier==2)o.info+=" • ½ vs hull";
   if(o.weapon=="psycho")o.info="d6+1 + extras • ignite"+(o.range==1?" • DOUBLE":"");
   if(!u.enemy&&!frag&&!melee&&k.silenced&&k.slot==0&&u.role!="Sniper")o.info=w.dice+"d"+w.sides+" suppressed";
   if(o.pool<=0)return o.No("Zero dice • impossible");
   return o;
  }
 }
}
