using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
namespace BattleClones {
 public class Scenario {
  public string title,drop,breakthrough;
  public int lp,rocketCost,rocketLimit,supportCost,cacheReward;
  public int[] cache;
  public int[][] formations;
  public Line[] roster;
  public string[] prefix,suffix,mentors,voices,quirks,hello,win,retreat,wipe;
 }
 public class Operation {
  public int[] frames=new int[6];
  public string[] special=new string[6];
  public string firstWaves="";
  public System.Collections.Generic.List<string> discoveries=new System.Collections.Generic.List<string>();
  public bool[] incendiary=new bool[6],grenadier=new bool[6];
  public int discoveriesMade,researchRoll;
  public bool[] alt=new bool[6],auto=new bool[6],wraith=new bool[6];
  public int plan=-1;
  public string courier="";
  public bool delivered;
  public int number=1,firstReward;
  public bool[] offline=new bool[2],wave=new bool[2];
  public string screen="ship",ship,carrier="",result="",assessment="",story="";
  public int voice,lp,allowance,spend,earned,download,core=-1,yardRounds,clock;
  public int strike=-1,due;
  public Job job;
  public string asset="";
  public bool turret,signal,vault,locked,reinforced,triggered,cache,returned,paid,cleared;
  public bool[] chosen={true,true,true,true,false,false};
  public int[] extra=new int[6];
  public bool tortoise;
  public bool[] sentries=new bool[6],shells=new bool[6];
  public int grenades,grenadeCost;
  public List<string> salvagers=new List<string>();
  public List<string> evac=new List<string>();
  public int remaining;
 }
 public partial class Game {
  public Scenario spec;
  public Mission yard,vault;
  public Operation Op {get{return s.op;}}
  public bool Inside {get{return Op!=null&&Op.vault;}}
  public int PointAt(int[] xy){return b.P(xy[0],xy[1]);}
  public int ConsolePos {get{return Inside?PointAt(m.interactions[0]):PointAt(spec.cache);}}
  public Unit Leader{get{return Squad.Where(x=>x.Ready).OrderByDescending(x=>x.line.level).ThenByDescending(x=>x.stats["Command"]).FirstOrDefault();}}
  public void Configure(Scenario data,Mission exterior,Mission interior){
   spec=data;yard=exterior;vault=interior;
   if(Field){Library();Bind(maps[J.site]);}else if(Op!=null)Bind(Inside?vault:yard);
  }
  void Bind(Mission map){
   m=map;b=new Board(map);s.mission=map.id;b.Index(s);
  }
  public void Fresh(int seed){
   m=yard;b=new Board(m);Start(seed,0);s.version=2;s.op=new Operation{lp=spec.lp};
   var cosmetic=new Random(seed);
   Op.voice=cosmetic.Next(spec.mentors.Length);
   Op.ship=spec.prefix[cosmetic.Next(spec.prefix.Length)]+" "+spec.suffix[cosmetic.Next(spec.suffix.Length)];
  }
  public int CostOf(int i){return (Field?(WeaponCost(i)+(Op.auto[i]||Op.grenadier[i]?1:0)+(Op.incendiary[i]?1:0)+(Op.shells[i]||Op.wraith[i]?1:0)+Rig.Cost[Op.frames[i]]):0)+AuxCost(i);}
  int AuxCost(int i){return Op.extra[i]==4?2:Op.extra[i]==3?(Field&&J.tank>=0?0:spec.rocketCost):Op.extra[i]==0?0:1;}
  public int Price{get{return AssetCost+Fee+Enumerable.Range(0,6).Where(i=>Op.chosen[i]).Sum(i=>CostOf(i));}}
  public bool Prepare(){
   if(Field&&T.seats.Any(a=>a.line.level==1&&!ValidStats(a.line.stats)))return false;
   if(T!=null&&Enumerable.Range(0,6).Any(i=>Op.chosen[i]&&(T.seats[i].lost||Eligible(T.seats[i])||Op.extra[i]==3&&!CanRocket)))return false;
   if(Enumerable.Range(0,6).Any(i=>Op.extra[i]==4&&(!HasSentry(i)||!Op.chosen[i]||(T==null?spec.roster[i]:T.seats[i].line).role!="Tech")))return false;
   if(Field&&Enumerable.Range(0,6).Any(i=>Op.chosen[i]&&!IssueOK(i)))return false;
   if(Field&&(!ValidFrames()||!CanAsset(Op.asset)))return false;
   if(Op.extra.Contains(2)||Op.locked||Op.chosen.Count(x=>x)<4||Price>Op.lp||Op.extra.Count(z=>z==3)>spec.rocketLimit)return false;
   s.units.Clear();
   for(int i=0;i<6;i++)if(Op.chosen[i]){
    var l=Copy(T==null?spec.roster[i]:T.seats[i].line);
    var u=Create(l.id+"-"+l.iteration,l.role,0,l);
    FitCrew(i,u);if(Field){Equip(i,u);Suit(u,Op.frames[i]);}
    if(HasSentry(i)&&u.role=="Tech")IssueTurrets(u,Op.extra[i]==4?2:1);
    if(Op.extra[i]==1)u.kit.gel++;
    if(Op.extra[i]==3)u.kit.rocket=true;
    if(!u.frame&&u.role=="Heavy"&&HasShell(i))u.kit.armour="tortoise";
   }
   if(Field){for(int i=0;i<J.starts.Length;i++)Create(ContactName(J.enemies[i])+" "+(i+1),J.enemies[i],J.starts[i],null);}
   else if(ReturnDrop){
    for(int i=0;i<rules.contacts.Length;i++)Create(i<4?"Hound "+(i+1):"Raptor "+(i-3),i<4?"Canine":"Raptor",PointAt(rules.contacts[i]),null);
   }else for(int i=0;i<m.hostiles.Length;i+=2)Create("Hound "+(i/2+1),"Canine",b.P(m.hostiles[i],m.hostiles[i+1]),null);
   Op.allowance=Squad.Count()*3;Op.screen="drop";s.selected=0;Formation(0);DeployArmour();InitializeField();return true;
  }
  public void LockIssue(){
   if(Op==null||Op.locked)return;
   Op.locked=true;Op.spend=Price;Op.lp-=Price;Log("Loadout issued • "+Op.spend+" LP • "+Op.lp+" remaining");
  }
  public bool CanAdvance{get{return Op!=null&&!Field&&!ReturnDrop&&!Inside&&!Pack.Any()&&s.phase=="squad"&&Squad.All(z=>z.dead||z.Ready)&&Op.strike<0;}}
  public bool EnterVault(){
   if(!CanAdvance)return false;
   Op.yardRounds=s.round;Op.vault=true;Op.screen="vault";s.round=0;s.phase="deploy";s.corpses.Clear();
   if(Guns.Any())Log("Sentries left in yard • "+Guns.Count());
   RecordContacts();s.units.RemoveAll(v=>v.enemy||v.Sentry);
   int i=0;foreach(var v in Squad){
    v.pos=vault.formations[0][i]+vault.width*vault.formations[0][i+1];i+=2;
    v.ap=v.Ready?2:0;v.reroll=Role(v).reroll*v.line.level;v.focus=Role(v).focus;v.dodge=-1;v.assisted=false;
   }
   Bind(vault);s.lastDice=null;s.selected=s.units.FindIndex(z=>z.Ready);
   for(i=0;i<m.hostiles.Length;i+=2)Create("Raptor "+(i/2+1),"Raptor",b.P(m.hostiles[i],m.hostiles[i+1]),null);
   b.Index(s);Log("Vault breach • ammunition, wounds and conditions carried in");return true;
  }
  // Reinforcement overflow follows connected ground around an entrance, even when multiple waves coincide.
  Board approachMap;
  Dictionary<int,int[]> approaches=new Dictionary<int,int[]>();
  int EntryCell(int origin){
   if(!b.Solid(origin)&&At(origin)==null)return origin;
   if(approachMap!=b){approachMap=b;approaches.Clear();}
   int[] cells;
   if(!approaches.TryGetValue(origin,out cells)){
    var clear=new Board(m);
    var route=clear.Paths(new Unit{pos=origin},2*clear.N);
    cells=Enumerable.Range(0,b.N).Where(p=>route.cost[p]!=int.MaxValue&&!b.Solid(p)).OrderBy(p=>route.cost[p]).ToArray();
    approaches[origin]=cells;
   }
   return cells.First(p=>At(p)==null);
  }
  public Unit Spawn(string role,string name,int entry){
   if(Field&&!Family(J.faction).Contains(role))throw new InvalidOperationException("Foreign reinforcement");
   int origin=PointAt(m.entries[entry]);int size=kit.roles[role].size;
   var body=new Unit{width=size,height=size};
   var lane=Field&&size==2?new Board(m).LandingRoutes(body):null;
   var spawn=Field&&size==1?EntryCell(origin):Enumerable.Range(0,b.N).Where(p=>(lane==null||lane.cost[p]!=int.MaxValue)&&p%b.W+size<=b.W&&p/b.W+size<=b.H&&b.Cells(body,p).All(a=>!b.Solid(a)&&At(a)==null))
    .OrderBy(p=>b.D(p,origin)).First();
   var u=Create(name,role,spawn,null);if(Field){u.home=spawn;u.interest=J.points.FirstOrDefault();if(J.points.Length==0)u.interest=J.cache;u.awareness=2;u.hidden=role=="Stalker"||role=="Assassin";UpdateSight();}else b.Index(s);if(!u.unseen)Log(name+" enters at "+b.Label(spawn));BurnGround(u,BurningTile(u,u.pos));return u;
  }
  public bool AdjacentConsole(Unit u){
   if(!Inside)return b.D(u.pos,ConsolePos)<=1;
   return Enumerable.Range(0,b.N).Any(p=>b.title[p]=="Vault terminal"&&b.D(u.pos,p)==1);
  }
  public bool Special(string key){
   return Op!=null&&new[]{"Plans","Work","Supply","Disable","Download","Recover","Salvage","Strike"}.Contains(key);
  }
  public Order SpecialPreview(Order o){
   var u=o.actor;
   switch(o.key){
    case "Supply":
     if(!Field||!Outdoor||J.forecast ==1||J.supply||Op.lp<3||Op.allowance<3)return o.No("Resupply unavailable");
     o.info="3 LP + 3 SP • fill active weapons and add one gel each";break;
    case "Work":
     if(!NearWork(u))return o.No("Stand beside the marked objective");
     o.ap=WorkAP;
     if(u.ap<o.ap)return o.No("Needs "+o.ap+" AP");
     o.pool=WorkDice(u);
     if(o.pool<Need)return o.No("Need "+Need+" successes • choose a stronger "+WorkStat+" operator");
     o.info=Verb+" • "+o.pool+"d6 "+WorkStat+" • need "+Need+" • retry on failure";break;
    case "Disable":
     if(!ReturnDrop||NearRelay(u)<0)return o.No("Stand beside an active relay");
     o.pool=u.stats["Control"]+Role(u).tech+(u.kit.gear=="Tech kit"?1:0)+(u.Has("Tech Savvy")?1:0)-Penalty(u);
     if(o.pool<1)return o.No("No Control dice • send another clone");
     o.info=o.pool+"d6 Control • disable relay "+(NearRelay(u)==0?"A":"B");break;
    case "Download":
     if(!Inside||Op.triggered||!AdjacentConsole(u))return o.No("Move beside the cyan terminal");
     int bonus=Role(u).tech+(u.Has("Tech Savvy")?1:0)+(u.kit.gear=="Tech kit"?1:0);
     o.pool=u.stats["Control"]+bonus-Penalty(u);
     if(o.pool<1)return o.No("Zero dice • send a teammate");
     o.info=o.pool+"d6 Control • one link on success • "+Op.download+"/2";break;
    case "Recover":
     if(Op.core<0||b.D(u.pos,Op.core)>1||b.Sight(u.pos,Op.core)<0)return o.No("Move beside the "+CargoName+" first");
     o.info="Recover the "+CargoName;break;
    case "Plans":
     if(!PlansHere(u))return o.No("Stand beside the data case");
     o.info="Research data • win and extract this clone • LP cache separate";break;
    case "Salvage":
     if(Field?!AtCache(u):Inside||ReturnDrop||Op.cache||!AdjacentConsole(u))return o.No("Move beside the marked LP cache");
     if(Field){o.info="Secure salvage for "+J.salvage+" LP on victory";break;}
     o.info="Tag the winch for salvage • +"+spec.cacheReward+" LP on return";break;
    case "Strike":
     if(!Outdoor||Field&&J.forecast==1||u!=Leader||Op.strike>=0)return o.No("Outdoor commander only • one strike at a time");
     if(Op.allowance<spec.supportCost||Op.lp<spec.supportCost)return o.No("Insufficient logistics or support");
     if(o.target==null||!o.target.enemy||b.Sight(u.pos,o.cell)<0)return o.No("Pick a visible hostile outdoors");
     o.pool=u.stats["Command"]-Penalty(u);
     if(o.pool<2)return o.No("Need two Command successes");
     o.info=o.pool+"d6 Command • need 2 • 5 LP + 5 SP spent even on failure • splash 1";break;
   }
   return o;
  }
  public void ExecuteSpecial(Order o){
   var u=o.actor;
   switch(o.key){
    case "Supply":Refill();break;
    case "Work":
     if(Test(u,o.pool,Verb+" • "+WorkStat,false,false,Need)<Need){Log("Objective failed • retry at this site");break;}
     Score(u,Verb+" "+(J.progress==0?"A":"B"));
     J.progress++;Log(u.name+" • "+Verb);if(Carry)Op.carrier=u.id;Op.triggered=J.progress==J.points.Length&&(!BossStage||!Pack.Any(z=>z.role==J.boss));break;
    case "Disable":
     int index=NearRelay(u);
     if(Test(u,o.pool,"Relay Control")>0){
      Op.offline[index]=true;Log("Relay "+(index==0?"A":"B")+" offline");
      if(Op.offline.All(z=>z)){Op.triggered=true;Op.carrier=u.id;Log(u.name+" carries the recorder • return to EVAC");}
     }break;
    case "Download":
     if(Test(u,o.pool,u.name+" • technical Control "+o.pool+"d6")>0)Op.download++;
     Log("Terminal • "+Op.download+" / 2 links");
     if(Op.download==2&&!Op.triggered){
      Op.triggered=true;Op.carrier=u.id;Spawn("Behemoth","Behemoth",1);
      Op.screen="breach";Log(u.name+" carries the core. "+spec.breakthrough);
     }break;
    case "Recover":Op.carrier=u.id;Op.core=-1;Log(u.name+" recovered the "+CargoName);break;
    case "Plans":TakeCache(u,true);break;
    case "Salvage":TakeCache(u,false);break;
    case "Strike":
     Op.lp-=spec.supportCost;Op.allowance-=spec.supportCost;Op.spend+=spec.supportCost;
     if(Test(u,o.pool,"Targeted strike • Command",true,false,2)>=2){
      Op.strike=o.cell;int delay=Die(2);Op.due=Op.clock+delay;
      Log("Kinetic strike locked on "+b.Label(o.cell)+" • delay ["+delay+"]");
     }else Log("Strike aborted • costs spent");
     break;
   }
  }
  void MissionEndTurn(bool pack){
   if(Op==null)return;
   
   SignalWave(pack);
   if(pack!=s.packFirst&&Inside&&s.round==3&&!Op.triggered&&!Op.reinforced){
    Op.reinforced=true;Spawn("Raptor","Raptor 6",0);Spawn("Raptor","Raptor 7",2);
   }
   if(pack!=s.packFirst&&Inside&&s.round==1&&!Op.triggered)Log("Mentor • Two more signatures. Complete the download by round 3.");
   if(pack){
    Op.clock++;
    if(Op.strike>=0&&Op.clock>=Op.due){
     int p=Op.strike;Op.strike=-1;
     Noise(p,50);if(LinkLive&&b.D(p,J.relay)<=1&&b.Physical(p,J.relay)>=0)HitLink(Die()+Die());
      Log("Kinetic impact • "+b.Label(p));
     foreach(var v in Blast(p,1).ToList()){
      int[] a=Dice(v.pos==p?3:1);Log("Impact "+Show(a));Damage(v,a.Sum(),null);
     }
    }
   }
   if(Field&&pack!=s.packFirst&&!Op.paid)PatrolEnd();
  }
  public bool Aboard(Unit u){return !u.dead&&(u.Mounted?b.Cells(APC,APC.pos).Any(p=>b.zone[p]):b.zone[u.pos]);}
  public bool CanLift{get{return s.phase=="squad"&&Squad.Any(x=>x.Ready&&Aboard(x));}}
  public string CargoName{get{return Field?(J.kind=="Rescue"?"survivor":"pod"):ReturnDrop?"recorder":"core";}}
  public string CarrierStatus(Unit v){
   string task=Op.carrier!=v.id?"":Field?(J.kind=="Rescue"?"ESCORT":"POD"):ReturnDrop?"DATA":"CORE";
   if(Op.courier==v.id)task=task==""?"DATA":task+" + DATA";
   return (task+" "+v.Status).Trim();
  }
  public bool CoreAboard{get{return Op.carrier!=""&&Squad.Any(z=>z.id==Op.carrier&&z.Ready&&Aboard(z));}}
  public bool Success{get{return Field?CanLift&&Op.triggered&&(!Carry||CoreAboard):CanLift&&Op.triggered&&CoreAboard&&(ReturnDrop||Inside&&!Pack.Any());}}
  public void Resolve(bool wipe){
   bool deadline=Field&&J.timeout;
   if(Op==null||Op.paid||(!wipe&&!deadline&&!CanLift))return;
   bool win=!wipe&&(deadline?Squad.Any(z=>z.Ready&&Aboard(z))&&Op.triggered&&(!Carry||CoreAboard):Success);
   if(win)CreditClear();
   if(win&&Transfer){Transition();return;}
   Op.returned=!wipe&&CoreAboard;Op.remaining=Pack.Count();
   Op.result=wipe?"Squad lost":win?"Mission complete":deadline?"Lift departed":"Withdrawal";
   Op.paid=true;Op.screen="report";s.phase=win?"won":"lost";
   foreach(var z in Squad){
    if(!wipe&&Aboard(z)){Op.evac.Add(z.id);if(!win)Stress(z);}
    Log(z.name+" • "+StatusOf(z));z.ap=0;
   }
   if(Field){RecoverPlans(win);Op.cache=win&&Op.cache;}
   if(ReturnDrop)Op.cache=win&&Op.remaining==0;
   if(Op.cache&&!wipe) {Op.earned=Field?J.salvage:spec.cacheReward;Op.lp+=Op.earned;}
   if(win&&BossStage){Op.earned+=6+Op.firstReward;Op.lp+=6+Op.firstReward;}
   Op.assessment=(wipe?spec.wipe:win?spec.win:spec.retreat)[Op.voice];
   var absent=Squad.FirstOrDefault(x=>!x.dead&&!Op.evac.Contains(x.id));
   var dead=Squad.FirstOrDefault(x=>x.dead);var saved=Squad.FirstOrDefault(x=>x.rescued&&Op.evac.Contains(x.id));
   var first=Squad.FirstOrDefault(z=>Op.evac.Contains(z.id)&&z.Ready);
   if(wipe)Op.story="The armoury cycles the empty racks. A voice in the dark reads "+dead.name+"’s last transmission twice. “"+dead.line.whisper+"” Then the ship goes quiet.";
   else if(first==null)Op.story="The ramp closes on an empty flight deck. Mentor records the last coordinates and starts the search beacon.";
   else if(absent!=null)Op.story="The lift came up light. Back aboard, "+first.name+" leaves a headset tuned to "+absent.name+"’s channel. Every few minutes the dust sounds exactly like breathing.";
   else if(saved!=null)Op.story=saved.name+" wakes in medical with a name written across one glove. "+saved.rescuer+". The clone who stopped the bleeding. They leave the glove on.";
   else if(dead!=null)Op.story="They find a label in "+dead.name+ "’s locker. "+dead.line.token+". "+first.name+" reads the last message aloud. “"+dead.line.whisper+"” Nobody asks for the locker back.";
   else if(!win)Op.story=first.name+" sits by the hangar door until the dust settles. “We can go back,” someone says. Nobody asks when. Mentor leaves the channel open.";
   else Op.story=first.name+" draws the tunnel in spilled salt. By the time the trays are cleared, everyone has added something. There are more seats around the table than there were names on the manifest.";
   if(Field){
    Op.assessment=FieldReport(dead??absent,first,win);
    if(win&&dead==null&&absent==null &&saved==null)Op.story=Op.number==20?"Six cabin lights dwindle into the dark. The last transport sends a picture of a sleeping child. Mentor saves it beside the casualty list.":first.name+" writes "+m.name+" on a strip of tape and sticks it above the mess table. "+(J.visited>0?"There is already a strip there. Someone has drawn a little star beside it.":"By lights out every returning clone has signed it.");
   }
   if(ReturnDrop)SignalReport(win,wipe);
   Log(Op.result+" • "+Op.evac.Count+" extracted • "+Op.remaining+" active hostiles"+(Field&&!Carry?"":" • "+CargoName+(Op.returned?" returned":" missing")));
   RecordContacts();Settle();
  }
  public string StatusOf(Unit z){return z.left?"Left behind":z.dead?"KIA":!Op.evac.Contains(z.id)?"Left behind":!z.Ready?"MedEvac":z.rescued?"Stabilized":z.hp<z.max?"Wounded":"Returned";}
 }
}
