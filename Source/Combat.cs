using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public void Log(string line){s.events.Add(line);}
  public int Die(int sides=6){
   uint x=s.rng;x^=x<<13;x^=x>>17;x^=x<<5;s.rng=x;
   return 1+(int)(x%(uint)sides);
  }
  int[] Dice(int n){return Enumerable.Range(0,Math.Max(n,0)).Select(_=>Die()).ToArray();}
  static int Hits(int[] a){return a.Count(x=>x>=5);}
  static string Show(int[] a){return "["+string.Join(" ",a)+"]";}
  int Test(Unit u,int pool,string reason,bool retry=true,bool focus=false,int required=1){
   var a=Dice(pool);string result=reason+" "+Show(a);
   if(retry&&u.reroll>0&&pool>0&&Hits(a)<required){u.reroll--;a=Dice(pool);result+=" • Assault reroll "+Show(a);}
   if(focus&&u.focus>0&&a.Any(x=>x<5)){u.focus--;a=a.Select(x=>x<5?Die():x).ToArray();result+=" • Focus "+Show(a);}
   s.lastDice=a;s.lastTest=reason;Log(result+" → "+Hits(a)+" successes (need "+required+")");return Hits(a);
  }
  public void Deploy(bool ambush=false){
   if(s.phase!="deploy")return;
   LockIssue();CrewDrop();
   if(Field){InitializeField(true);if(Inserting){s.packFirst=false;Begin(false);return;}}
   Initiative(ambush);
  }
  void Initiative(bool ambush){
   var c=Leader;
   Log("Command • "+c.name+" vs "+(Field?J.faction:"Remade")+" • seed "+s.seed);
   if(!Pack.Any()||ambush&&!Pack.Any(z=>Role(z).senses)){s.packFirst=false;Log("Squad takes the initiative");}
   else{
    if(ambush)Log("Heightened Senses • ambush prevented");
    while(true){
     var a=Dice(c.stats["Command"]);var d=Dice(Pack.Max(z=>z.stats["Command"]+(z.role!="SiegeWalker"&&Pack.Any(walker=>walker.role=="SiegeWalker"&&Distance(walker,z)<=20)?1:0)));
     Log("Initiative "+Show(a)+" vs "+Show(d)+" • successes "+Hits(a)+":"+Hits(d)+" • totals "+a.Sum()+":"+d.Sum());
     if(Hits(a)==Hits(d)&&a.Sum()==d.Sum())continue;
     s.packFirst=Hits(a)==Hits(d)?a.Sum()<d.Sum():Hits(a)<Hits(d);break;
    }
   }
   Begin(s.packFirst);
  }
  void Begin(bool pack){
   if(!Inserting&&pack==s.packFirst)s.round++;
   s.phase=pack?"pack":"squad";
   if(Field)UpdateSight();
   Log((Inserting?"Infiltration "+J.insertion:"Round "+s.round)+(pack?"  /  "+(Field?J.faction:"Remade")+" advance":"  /  Squad active"));
   foreach(var u in s.units.Where(z=>z.enemy==pack)){
    u.missileFired=false;u.searched=false;u.fieldAction=u.Ready&&u.role=="Tech";
    u.ap=u.Ready&&!u.Sentry?Role(u).actions+(u.surge>0?1:0):0;u.dodge=-1;
    if(!u.Ready)continue;
    if(u.panic&&Test(u,u.stats["Command"]-Penalty(u)-Aura(u)+(u.Has("Unshakable Will")?1:0),u.name+" • panic check")>0)u.panic=false;
    if(u.panic)u.ap--;
    if(u.stun){u.ap--;u.stun=false;Log(u.name+" • stun costs 1 AP");}
    if(u.frozen){u.ap=0;u.frozen=false;Log(u.name+" • frozen this turn");}
    if(u.broken>0)u.ap=0;
    u.ap=Math.Max(0,u.ap);
   }
   if(!Inserting){FireStart(pack);Conditions(pack);}
   if(!pack)s.selected=Math.Max(0,s.units.FindIndex(z=>!z.enemy&&z.ap>0));
  }
  void Bleed(Unit u){
   int d=Die();Log(u.name+" • bleed ["+d+"] "+(d<4?"fatal":"holds on (4+)"));
   if(d<4)Kill(u,null);
  }
  public void End(){
   if(s.phase!="pack"&&s.phase!="squad")return;
   bool pack=s.phase=="pack";
   if(Inserting){InfiltrationEnd(pack);return;}
   foreach(var u in s.units.Where(v=>v.enemy==pack&&!v.dead)){
    if(u.crash>0)u.crash--;
    if(u.surge>0&&--u.surge==0){u.crash=Die(3);Log(u.name+" • metabolic crash for "+u.crash+" turns");}
    u.ap=0;if(u.shock>0)u.shock--;if(u.broken>0)u.broken--;
    if(!u.Ready&&!(Field&&s.round==J.limit&&Aboard(u)))Bleed(u);
   }
   if(!Finish()&&pack!=s.packFirst)FireTurrets();
   if(Field&&pack!=s.packFirst&&!Finish()){ClearSmoke();SignalTurn();}
   if(!Finish()){MissionEndTurn(pack);if(s.phase=="deploy")return;if(!Finish())Begin(!pack);}
  }
  public bool Finish(){
   if(s.phase=="lost"||s.phase=="won")return true;
   if(!Squad.Any(z=>z.Ready)){
    // No rescue is possible. Resolve every remaining individual bleed slot.
    while(Squad.Any(z=>!z.dead))foreach(var z in Squad.Where(v=>!v.dead))Bleed(z);
    Resolve(true);s.phase="lost";Log("Signal lost • no survivors");return true;
   }
   if(Field){if(BossStage)Op.triggered=J.progress==1&&!Pack.Any(v=>v.role==J.boss);else if(J.kind=="Eliminate"&&!Pack.Any())Op.triggered=true;return false;}
   if(Op!=null){if(!ReturnDrop&&!Inside&&!Pack.Any()&&!Op.cleared){Op.cleared=true;Log("Yard secure • advance when ready");}return false;}
   if(!Pack.Any()){s.phase="won";Log("Yard secure • pack eliminated");return true;}
   return false;
  }
  public void Stress(Unit u){
   var l=u.line;l.stress++;
   Log(u.name+" • stress "+l.stress+" / "+(Limit(l)));
   if(l.stress<=Limit(l)||Test(u,u.stats["Command"]-Penalty(u)-Aura(u)+(u.Has("Unshakable Will")?1:0),"Stress • Command")>0)return;
   int roll=Die();
   Log(u.name+" • stress ["+roll+"] "+new[]{"Panic","Shell-shocked","Frozen in fear","Irrational action","Trauma","Mental break"}[roll-1]);
   switch(roll){
    case 1:u.panic=true;break;
    case 2:u.shock=Die(3)+(s.phase=="squad"?1:0);break;
    case 3:u.frozen=true;break;
    case 4:if(Test(u,u.stats["Control"]-Penalty(u),"Control")<1)u.frozen=true;break;
    case 5:u.trauma=true;break;
    case 6:u.broken=Die(3)+(s.phase=="squad"?1:0);u.ap=0;break;
   }
  }
  void Kill(Unit u,Unit source){
   if(Field&&u.caller)StopSignal();
   if(Field&&u.line!=null)u.lostAt=J.site;
   u.dead=true;u.ap=u.hp=0;s.corpses.Add(u.pos);b.Index(s);
   if(Field&&u.enemy)Op.defeated++;
   if(u.enemy&&source!=null){
    source.kills++;
    if(Field){
     var soldier=source.Sentry?Squad.FirstOrDefault(v=>v.id==source.owner):source;
     if(soldier!=null&&soldier.line!=null){
      if(J.faction=="Star Spiders")soldier.line.spiders++;
      if(u.tier==2)soldier.line.tierKills++;
     }
    }
    if(Field&&!source.enemy)J.lastKill=source.Sentry?source.owner:source.id;
   }
   Log(u.name+(u.enemy?" eliminated":" • KIA"));
   if(!u.enemy)foreach(var z in Squad.Where(v=>v.Ready&&b.Sight(v.pos,u.pos)>=0))Stress(z);
  }
  public void Damage(Unit u,int raw,Unit source,bool pierce=false,bool flame=false,int tier=1,bool attack=true){
   if(u.dead||u.Mounted||Field&&u.buried>0)return;
   if(Field&&u.enemy&&source!=null&&!source.enemy&&source.Ready){
    var firing=source.Mounted?APC:source;
    u.awareness=2;u.interest=Silent(firing)?u.pos:firing.pos;u.hidden=false;
    if(firing.Gun.id!="blaster"&&Sighted(u,firing.pos)&&(!Silent(firing)||Distance(u,firing)<=2))Spot(u,firing);
   }
   if(tier>u.tier){raw*=2;pierce=true;Log("T2 → T1 • double • bypass armour");}
   if(tier<u.tier){raw/=2;pierce=false;Log("T1 → T2 • half before armour");}
   if(u.shield&&attack&&raw>0){
    u.shield=false;Log(u.name+" • energy shield absorbs "+Math.Min(5,raw));
    raw=Math.Max(0,raw-5);if(raw==0)return;
   }
   if(u.role=="Assassin")raw=Math.Max(0,raw-1);
   int dmg=raw;var armour=kit.armour[pierce?"none":u.kit.armour];string save="no armour";
   if(armour.Length>0){int d=Die();dmg=Math.Max(0,dmg-armour[d-1]);save="armour ["+d+"]";}
   if(dmg>0&&tier<=u.tier&&u.implants.Contains("Subdermal")){dmg--;save+=" + subdermal";}
   Log(u.name+" • "+raw+" vs "+save+" → "+dmg+" damage");
   if(dmg==0||u.dead)return;
   if(u.Vehicle){HullHit(u,dmg,source);return;}
   if(u.Sentry){u.hp=Math.Max(0,u.hp-dmg);if(u.hp==0){u.dead=true;b.Index(s);Log(u.name+" destroyed");}return;}
   Uncloak(u);u.hidden=false;u.injured=true;
   if(u.hp>0&&u.hp<=dmg&&u.line!=null&&source!=null&&source.enemy)source.slain++;
   if(u.hp==0){Kill(u,source);return;}
   u.hp=Math.Max(0,u.hp-dmg);
   if(u.hp==0){
    if(u.enemy){Kill(u,source);if(!flame||u.role!="Spider")Blood(u);return;}
    if(Op!=null&&Op.carrier==u.id){Op.core=u.pos;Op.carrier="";Log(u.name+" down • recover the "+CargoName+" at "+b.Label(u.pos));}u.ap=0;u.prone=true;u.dodge=-1;Log(u.name+" • bleeding! Rescue before End turn");
   }
   if(u.enemy&&u.role=="Spider"&&!flame)Blood(u);
   if(!u.enemy&&u.hp<=u.max/4&&!u.injury){u.injury=true;Stress(u);}
  }
  public static int[] DX={0,1,1,0,-1,-1},DY={-1,-1,0,1,1,0};
  public int Scatter(int p,int direction,int steps){
   int q=p;
   for(int i=0;i<steps;i++){
    int next=b.P(q%b.W+DX[direction-1],q/b.W+DY[direction-1]);
    if(next<0)return -1;if(b.Solid(next))break;q=next;
   }
   return q;
  }
  public static int Extra(int hits){return Math.Max(0,hits-1);}
  int DamageRoll(Weapon w,int bonus){
   bonus+=w.extra;var a=Enumerable.Range(0,w.dice).Select(i=>Die(w.sides)).ToArray();
   Log(w.name+" • "+w.dice+"d"+w.sides+" "+Show(a)+" + "+bonus+" = "+(a.Sum()+bonus));
   return a.Sum()+bonus;
  }
  public int lastImpact=-1;
  void Explode(Order o){
   var u=o.actor;bool tube=o.key=="Launch",missile=o.key=="Missile";
   if(!missile){s.throws++;if(Field&&o.key!="LATW")Op.grenades++;}
   if(missile){u.kit.guns[1].rounds--;u.missileFired=true;}else if(o.key=="LATW")u.kit.rocket=false;else if(tube&&u.Gun.id=="grenadier")u.Gun.rounds--;else if(tube)u.kit.loaded--;else u.kit.frags--;
   int n=Test(u,o.pool,o.mods),p=o.cell;
   if((o.key=="LATW"||missile)&&n==0){Log(missile?"Missile missed":"Rocket missed");return;}
   if(n==0){
    int d=Die(),l=Die(tube?3:6);p=Scatter(p,d,l);
    Log("Scatter ["+d+"] "+new[]{"N","NE","E","S","SW","W"}[d-1]+" ["+l+"] → "+b.Label(p));
   }
   lastImpact=p;var w=kit.weapons[o.weapon];bool fire=o.weapon=="incendiary";int dmg=DamageRoll(w,fire||missile?0:Extra(n)),before=Pack.Count();
   Noise(p,24);
   if(LinkLive&&p>=0&&b.D(p,J.relay)<=w.blast&&b.Physical(p,J.relay)>=0)HitLink(dmg);
   var targets=Blast(p,w.blast).ToList();
   if(targets.Count==0)Log("Blast clear • no targets");
   if(fire&&p>=0)IgniteGround(p,u,Die(3));
   foreach(var v in targets){
    Damage(v,dmg,u,false,false,w.tier);
    if(fire)Ignite(v,u,false);
   }
   s.blastKills+=before-Pack.Count();
  }
  void Attack(Order o){
   var u=o.actor;var v=o.target;var w=kit.weapons[o.weapon];lastImpact=o.cell;
   if(u.enemy)u.hidden=false;
   if(o.ammo>0)u.Gun.rounds-=o.ammo;
   int n=Test(u,o.pool,o.mods,true,o.key=="Aim");
   if(n==0&&o.weapon=="beam"){u.kit.hot=true;Log("Beam overheated • Cool for 1 AP");}
   if(v.dodge>=0){n-=v.dodge;Log("Dodge cancels "+v.dodge+" successes");v.dodge=-1;}
   if(n<=0){Log(u.name+" missed "+v.name);return;}
   int bonus=Extra(n)*(1+(o.weapon=="sniper"?Role(u).precision:0));
   if(o.ammo>0&&!u.enemy&&!u.Sentry&&u.kit.silenced&&u.kit.slot==0&&u.role!="Sniper")bonus=0;
   int harm=DamageRoll(w,bonus);
   if(o.weapon=="psycho"&&o.range==1)harm*=2;
   Damage(v,harm,u,w.pierce,false,w.tier);
   if(o.key=="Aim"&&v.enemy&&v.dead&&u.Ready&&u.role=="Sniper"&&u.Has("Follow Through")){
    u.ap++;Log(u.name+" • Follow Through • +1 AP");
   }
   if(o.weapon=="psycho"||o.weapon=="plasma")Ignite(v,u,false);
   if(!v.Vehicle&&!v.Sentry&&v.Ready&&(o.key=="Pounce"||o.key=="Gore")&&Test(v,v.stats["Control"]-Penalty(v),"Resist "+o.key)==0){
    if(o.key=="Pounce"){v.stun=true;Log(v.name+" stunned for next activation");}
    else Knockback(u,v);
   }
   if(!v.Vehicle&&!v.Sentry&&o.key=="Bite"&&v.Ready&&!v.prone&&Test(v,v.stats["Control"]-Penalty(v),"Resist knockdown • Control")==0){
    v.prone=true;Log(v.name+" knocked prone • stand for 1 AP");
   }
  }
  public bool Act(Order preview){
   if(preview==null||!preview.Valid)return false;
   var u=preview.actor;var o=Preview(u,preview.key,preview.cell);if(!o.Valid)return false;
   var v=o.target;var k=u.kit;lastImpact=-1;
   if(Inserting&&Hostile(o.key)){
    StartContact(!J.contact&&!J.alarm);
    if(s.phase!="squad"||u.ap<o.ap){Log("Opening attack held • no ammunition spent");return true;}
   }
   if(u.cloaked&&Hostile(o.key))Uncloak(u);
   u.ap-=o.ap;Log(u.name+" • "+o.key+" −"+o.ap+" AP"+(v!=null&&!Immediate(o.key)?" → "+v.name:""));
   if(CrewAction(o.key)){CrewOrder(o);AfterOrder(o);Finish();return true;}
   if(Intercept(o)){if(Finish())return true;if(Inserting)StartContact(false);return true;}
   if(Special(o.key)){ExecuteSpecial(o);AfterOrder(o);Finish();return true;}
   switch(o.key){
    case "Inject":u.charges--;Heal(u,u,true);break;
    case "Dispense":u.charges--;Heal(v,u,false);break;
    case "Cloak":EngageCloak(u);break;
    case "Shield":u.charges--;u.shield=true;Log(u.name+" • energy shield active");break;
    case "Extinguish":Douse(u);break;
    case "Cool":k.hot=false;Log("Beam ready");break;
    case "Boost":u.boosted=true;u.surge=Die(3);u.ap++;Log(u.name+" • adrenal boost for "+u.surge+" turns");break;
    case "Scan":Search(u,true);break;
    case "Search":Search(u,false);break;
    case "Smoke":Smoke(o);break;
    case "Cut link":case "Sabotage":LinkAction(o);break;
    case "Hold":case "Release":
     foreach(var gun in Guns.Where(a=>a.owner==u.id))gun.hold=o.key=="Hold";
     break;
    case "Jet":u.jet=true;Travel(u,new List<int>{o.cell});break;
    case "Set up":case "Pack up":HandleTurret(o);break;
    case "Break":case "Force":case "Move":case "Sneak":
     if(o.key=="Break"||o.key=="Force"){
      u.assisted=false;
      if(Test(u,o.pool,"Disengage • Control")==0){Log("Held in melee");break;}
     }
     if(o.cell!=u.pos){Travel(u,o.path);if(!u.enemy)s.moves++;}
     
     Log(u.name+" → "+b.Label(u.pos)+" • "+o.info);break;
    case "Stand":u.prone=false;break;
    case "Dodge":u.dodge=Test(u,o.pool,"Dodge • Control");break;
    case "Assist":v.assisted=true;break;
    case "Rally":if(Test(u,u.stats["Command"]-Penalty(u)-Aura(u),"Rally • Command")>0)v.broken=0;break;
    case "Reload":if(u.Gun.id=="grenadier"){k.frags--;u.Gun.rounds=1;break;}u.Gun.spares--;u.Gun.rounds=kit.weapons[u.Gun.id].capacity;break;
    case "Load tube":k.loaded=Math.Min(2,k.frags);k.frags-=k.loaded;break;
    case "Switch":k.slot=1-k.slot;break;
    case "Stimgel":k.gel--;Heal(v,u,false);break;
    case "Stabilize":
     k.gel--;if(Test(u,o.pool,"Control "+u.stats["Control"]+" +"+Role(u).aid+" aid"+(u.rig==Rig.Medic?" +1 scanner":""))>0){
      if(v.burn>0)Log(v.name+" • fire out");ClearFire(v);
      u.line.stabilized++;
      v.rescued=true;v.rescuer=u.name;v.hp=1;v.stun=v.prone=true;Log(v.name+" stable • 1 HP, prone and stunned");
     }else Log("Rescue failed • still bleeding");break;
    case "Missile":case "LATW":case "Throw":case "Launch":Explode(o);break;
    default:if(o.cone.Count>0)ConeAttack(o);else Attack(o);break;
   }
   AfterOrder(o);Finish();return true;
  }
  // One atomic AI action per tick. No presentation or timing enters the choice.
  public Order Enemy(){
   if(s.phase!="pack"||Finish())return null;
   var u=Pack.FirstOrDefault(x=>x.ap>0);
   if(u==null){End();return null;}
   if(!Field)return EnemyAction(u);
   int oldPosition=u.pos;
   bool unseen=u.unseen;int count=s.events.Count;
   Listen(u);
   var o=EnemyAction(u);
   PatrolDetection(u,oldPosition);UpdateSight();
   if(unseen&&o!=null&&o.weapon!=null&&!u.unseen){o.path.Clear();o.from=u.pos;}
   else if(unseen||u.unseen||o!=null&&o.target!=null&&o.target.unseen){
    for(int i=s.events.Count-1;i>=count;i--){
     if(s.events[i].Contains(u.name)){
      if(s.events[i].Contains(" → ")&&s.events[i].Contains("movement")||s.events[i].Contains(" • Move")||s.events[i].Contains("no path"))s.events.RemoveAt(i);
      else s.events[i]=s.events[i].Replace(u.name,"Unknown contact");
     }
    }
    o=null;
   }
   if(Inserting&&J.contact)StartContact(false);
   return o;
  }
  Order EnemyAction(Unit u){
   if(u.Vehicle&&Inserting){u.ap=0;return null;}
   if(u.Vehicle)return TankAction(u);
   if(u.burn>0&&!u.triedFire&&FireControl(u)>0&&(u.hp<=4||u.stats["Control"]>=2||!Squad.Any(v=>v.Ready&&!v.Mounted&&b.Adj(u,u.pos,v)))){
    u.ap--;u.triedFire=true;Douse(u);return new Order{actor=u,key="Extinguish",cell=u.pos,from=u.pos};
   }
   var live=Ground.Where(v=>!Field||!v.cloaked&&u.spotted.Contains(v.id)&&Sighted(u,v.pos)).ToList();
   if(Field&&(Inserting||live.Count==0||u.buried>0||u.caller&&LinkLive&&J.alarm))return Investigate(u);
   var special=HostileOrder(u,live);if(special!=null)return special;
   var near=live.Where(v=>b.Adj(u,u.pos,v)).ToList();
   if(near.Count>0){
    s.contact++;
    string key=u.role=="Raptor"?"Talons":u.role=="Behemoth"?"Stomp":near.Count>1?"Swipe":"Bite";
    var strikes=near.Take(key=="Stomp"?near.Count:key=="Talons"?1:2).Select(v=>PreviewEnemy(u,key,v)).ToList();u.ap--;
    Log(u.name+" • "+kit.weapons[strikes[0].weapon].name+" −1 AP");
    foreach(var hit in strikes)Attack(hit);
    Finish();return strikes[0];
   }
   var rush=u.role=="Raptor"||u.role=="Behemoth"?Rush(u,live):null;if(rush!=null)return rush;
   int best=int.MaxValue;var targets=new List<int>();
   var route=b.Paths(u,b.N*2);
   foreach(var v in live)foreach(int cell in b.Cells(v,v.pos))
    for(int j=-u.height;j<=1;j++)for(int i=-u.width;i<=1;i++){
     int p=b.P(cell%b.W+i,cell/b.W+j);
     if(p<0||route.cost[p]==int.MaxValue||route.cost[p]>best||!b.Adj(u,p,v))continue;
     if(route.cost[p]<best){targets.Clear();best=route.cost[p];}targets.Add(p);
    }
   if(targets.Count>0){
    int dest=targets.Count==1?targets[0]:targets[Die(targets.Count)-1];
    var path=route.Path(dest).TakeWhile(x=>route.cost[x]<=Role(u).stride).ToList();
    if(path.Count>0){var order=Preview(u,"Move",path.Last(),route);if(Act(order))return order;}
   }
   u.ap=0;Log(u.name+" • no path");return null;
  }
  Order PreviewEnemy(Unit u,string key,Unit v){
   return b.Cells(v,v.pos).Select(p=>Preview(u,key,p)).First(o=>o.Valid);
  }
 }
}
