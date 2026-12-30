using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public Unit APC{get{return s.units.FirstOrDefault(z=>z.Vehicle&&!z.enemy);}}
  public IEnumerable<Unit> Ground{get{return s.units.Where(z=>!z.enemy&&z.Ready&&!z.Mounted);}}
  public Unit Crew(string post){return Squad.FirstOrDefault(v=>v.Mounted&&v.station==post);}
  // Reserve both rectangles after objective, opposition and signal placement.
  // Vehicle positions are not part of the infantry reinforcement template.
  void PlanArmour(bool demo){
   if(demo){
    var j=T.route[0];var map=new Board(maps[j.site]);
    j.title="Heavy Contact";j.landing="Contested";j.forecast=4;j.jammer=false;
    j.hook="Kestrel Control is still calling for clearance. That tank on the apron has been answering every transmission. Take our APC and shut it up.";
    j.enemies=new[]{"Drone","Drone","Purifier"};
    j.starts=new[]{map.P(9,9),map.P(28,8),map.P(23,6)};
    j.patrol=new Wave{enabled=true,round=5};j.response=new Wave();j.distress=new Wave();j.relay=-1;
    j.apc=map.P(16,21);j.tank=map.P(16,6);
    if(j.data>=0&&(map.D(j.data,j.cache)<7||j.starts.Concat(Enumerable.Range(0,8).Select(i=>j.tank+(i/4)*map.W+i%4)).Contains(j.data)))
     j.data=new[]{map.P(26,11),map.P(8,12)}.First(q=>map.D(q,j.cache)>=7);
   }
   PlanMetal(demo);
  }
  void ArmourIssue(){
   var team=Enumerable.Range(0,6).Where(i=>Op.chosen[i]).ToArray();
   if(team.Length<4)return;
   int rifle=team.OrderByDescending(i=>T.seats[i].line.role=="Heavy").ThenByDescending(i=>T.seats[i].line.stats[0]).First();
   SelectPrimary(rifle,"amr");
   int rocket=team.Where(i=>i!=rifle).OrderByDescending(i=>T.seats[i].line.role=="Tech").First();
   Op.extra[rocket]=3;
  }
  void DeployArmour(){
   if(!Field)return;
   J.apc=string.IsNullOrEmpty(Op.asset)?-1:J.parks[Array.IndexOf(Assets,Op.asset)];
   if(J.apc>=0)Create(ContactName(Op.asset),Op.asset,J.apc,null);
   if(J.tank>=0)Create(ContactName(J.heavy),J.heavy,J.tank,null);
   b.Index(s);
  }
  public Unit[] DropCrew(){
   var team=Squad.Where(v=>!v.frame&&v.Ready).OrderBy(v=>v.Gun.id=="amr"||v.kit.rocket?1:0).ToList();
   if(Walker(APC))return new[]{team.FirstOrDefault(v=>v.id==J.driver)??team.First()};
   var pair=team.Take(2).OrderBy(v=>v.stats["Combat"]).ToArray();
   if(Field&&J.driver!=null&&J.gunner!=null&&team.Any(v=>v.id==J.driver)&&team.Any(v=>v.id==J.gunner))
    pair=new[]{team.First(v=>v.id==J.driver),team.First(v=>v.id==J.gunner)};
   return pair;
  }
  public void AssignPost(Unit u,int slot){
   if(s.phase!="deploy"||APC==null||u.frame||!u.Ready||u.line==null||slot<0||slot>1)return;
   var crew=DropCrew();
   if(crew.Length==1){if(slot==0)J.driver=u.id;return;}
   if(crew[1-slot]==u)crew[1-slot]=crew[slot];
   crew[slot]=u;J.driver=crew[0].id;J.gunner=crew[1].id;
  }
  void CrewDrop(){
   var h=APC;if(h==null)return;
   foreach(var u in DropCrew())Mount(u,h);
   Log(h.name+" • Drive "+Stride(h)+" • any hull square in mint extracts crew");
  }
  void Mount(Unit u,Unit h){
   u.vehicleId=h.id;u.pos=h.pos;u.station=Crew("Driver")==null?"Driver":Crew("Gunner")==null?"Gunner":"Passenger";
   Log(u.name+" • "+h.name+" "+u.station);b.Index(s);
  }
  bool CanPatch(Unit u,Unit h){return u.role=="Tech"&&!h.patched&&h.Ready&&h.hp<h.max;}
  public string[] Stations(Unit u){
   var actions=new List<string>();
   if(u.station=="Driver")actions.Add("Drive");
   if(u.station=="Gunner"||Walker(APC)){
    actions.Add(APC.breech?"Breech":"Cannon");
    if(APC.role=="APC"||APC.role=="Manticore")actions.Add("Salvo");
    if(APC.role=="MBT")actions.Add("Coax");
    if(Walker(APC))actions.Add("Rockets");
   }
   if(Crew("Driver")==null)actions.Add("Driver");
   if(!Walker(APC)&&Crew("Gunner")==null)actions.Add("Gunner");
   if(CanPatch(u,APC))actions.Add("Patch");
   actions.Add("Exit");return actions.ToArray();
  }
  public static bool CrewAction(string key){return new[]{"Drive","Cannon","Salvo","Coax","Breech","Rockets","Exit","Board","Driver","Gunner","Patch"}.Contains(key);}
  public bool ExitCell(int p){
   var h=APC;
   return h!=null&&p>=0&&p<b.N&&b.occupancy[p]==0&&!b.Solid(p)&&b.Adj(new Unit{pos=p},p,h);
  }
  Order CrewPreview(Order o,Routes routes){
   var u=o.actor;var h=APC;var v=o.target;int p=o.cell;
   if(h==null||!h.Ready||!Menu(u).Contains(o.key))return o.No("Unavailable at this station");
   o.target=null;
   if(o.key=="Board"){o.info="Enter "+h.name+" • first vacant station";return o;}
   if(o.key=="Patch"){o.pool=u.stats["Control"]+Role(u).tech+(u.kit.gear=="Tech kit"?1:0)-Penalty(u);o.info="One repair • d6 Hull per success";return o;}
   if(o.key=="Driver"||o.key=="Gunner"){o.info="Change crew station";return o;}
   if(o.key=="Exit"){
    if(!ExitCell(p))return o.No("Choose a clear square beside hull");
    o.info="Dismount at "+b.Label(p);return o;
   }
   if(o.key=="Drive"){
    if(p<0||p>=b.N)return o.No("Pick the front left square");
    var path=routes??b.Paths(h,Stride(h));o.path=path.Path(p);
    if(o.path.Count==0)return o.No("Needs a clear "+h.width+" × "+h.height+" path");
    o.info=path.cost[p]+" / "+Stride(h)+" • "+(Rough(h,o.path)?"Control test • ":"")+(b.Cells(h,p).Any(q=>b.zone[q])?"EVAC":"outside evac");
    return o;
   }
   if(o.key=="Breech"){o.info="Cycle railgun • "+h.Gun.rounds+" rounds left";return o;}
   if(v==null||!v.enemy||!v.Ready)return o.No("Choose a hostile unit");
   var gun=h.kit.guns[o.key=="Coax"||o.key=="Rockets"?1:0];
   o.target=v;o.weapon=gun.id;var w=kit.weapons[gun.id];
   o.ammo=o.key=="Salvo"||o.key=="Coax"?6:gun.id=="pods"?2:1;
   if(gun.rounds<o.ammo)return o.No("Insufficient rounds");
   if((gun.id=="shockgun"||o.key=="Rockets")&&h.fired==s.round)return o.No("Once per round");
   o.from=b.Cells(h,h.pos).Where(q=>b.Sight(q,p)>=0&&b.D(q,p)<=w.range).OrderBy(q=>b.Sight(q,p)*100+b.D(q,p)).DefaultIfEmpty(-1).First();
   if(o.from<0)return o.No("Need clear sight within "+w.range);
   o.range=b.D(o.from,p);o.cover=b.Sight(o.from,p);
   o.pool=u.stats["Combat"];o.mods="Combat "+o.pool;o.Mod(-Penalty(u),"stress");
   if(o.ammo==6)o.Mod(u.Has("Burst Mastery")?2:1,"burst");
   o.Mod(-o.cover,"cover");if(w.tier>v.tier)o.Mod(-1,"vs T1");
   o.info="T"+w.tier+" • "+w.dice+"d6 + extras"+(w.pierce?" • pierce":"");
   if(o.key=="Rockets"){
    var targets=Blast(p,w.blast).Where(a=>!a.unseen).ToList();
    o.info="Blast "+w.blast+" • "+targets.Count(a=>a.enemy)+" hostiles / "+targets.Count(a=>!a.enemy)+" allies";
   }
   return o.pool>0?o:o.No("Zero dice • change position");
  }
  bool Rough(Unit h,IEnumerable<int> path){return !Walker(h)&&path.Any(p=>b.Cells(h,p).Any(q=>b.Cost(q)>1));}
  void CrewOrder(Order o){
   var h=APC;var u=o.actor;
   switch(o.key){
    case "Breech":h.breech=false;Log("Railgun ready");return;
    case "Board":Mount(u,h);return;
    case "Driver":case "Gunner":u.station=o.key;return;
    case "Exit":Leave(u,o.cell);return;
    case "Patch":
     h.patched=true;int n=Test(u,o.pool,"Field repair");int before=h.hp;
     while(n-->0)h.hp=Math.Min(h.max,h.hp+Die());
     Log("Tech • repaired "+(h.hp-before)+" Hull");return;
    case "Drive":
     if(Rough(h,o.path)&&Test(u,u.stats["Control"]-Penalty(u),"Rough ground • Control")==0){
      o.path.Clear();Log("Wheels bogged down • no movement");return;
     }
     h.pos=o.cell;foreach(var v in Squad.Where(z=>z.Mounted))v.pos=h.pos;
     b.Index(s);s.moves++;Log(h.name+" → "+b.Label(h.pos)+" • "+o.info);return;
    default:
     var w=kit.weapons[o.weapon];var gun=h.kit.guns[o.key=="Coax"||o.key=="Rockets"?1:0];
     gun.rounds-=o.ammo;lastImpact=o.cell;
     if(o.weapon=="rail")h.breech=gun.rounds>0;
     if(o.weapon=="shockgun"||o.key=="Rockets")h.fired=s.round;
     int hits=Test(u,o.pool,o.mods);
     if(hits<1){Log(w.name+" missed");return;}
     int dmg=DamageRoll(w,Extra(hits));
     if(o.key=="Rockets"){
      foreach(var a in Blast(o.cell,w.blast).ToList())Damage(a,dmg,u,false,false,w.tier);
      if(LinkLive&&b.D(o.cell,J.relay)<=w.blast&&b.Physical(o.cell,J.relay)>=0)HitLink(dmg);
     }else{
      Damage(o.target,dmg,u,w.pierce,false,w.tier);
      var enemy=o.target;
      if(o.weapon=="shockgun"&&enemy.Ready&&enemy.role!="Crab"&&Test(enemy,enemy.stats["Control"],"Resist shock")==0){enemy.stun=true;Log(enemy.name+" stunned");}
     }
     return;
   }
  }
  void Leave(Unit u,int p){
   u.pos=p;u.station=u.vehicleId=null;b.Index(s);Log(u.name+" dismounted at "+b.Label(p));BurnGround(u,BurningTile(u,p));
  }
  void HullHit(Unit h,int dmg,Unit source){
   h.hp=Math.Max(0,h.hp-dmg);Log(h.name+" • "+h.hp+" Hull");
   if(h.hp>0)return;
   if(h.enemy){Kill(h,source);Log(h.name+" disabled • wreck blocks movement");return;}
   h.dead=true;h.ap=0;int roll=Die();Log(h.name+" disabled • emergency exit ["+roll+"]"+(roll==1?" • EXPLOSION":""));
   foreach(var u in Squad.Where(v=>v.Mounted).ToArray()){
    var open=Enumerable.Range(0,b.N).Where(p=>!b.Solid(p)&&b.occupancy[p]==0)
      .OrderBy(p=>b.Cells(h,h.pos).Min(q=>b.D(p,q))).ThenByDescending(q=>b.zone[q]);
    int cell=open.Where(ExitCell).DefaultIfEmpty(-1).First();
    if(cell<0)cell=open.FirstOrDefault();
    Leave(u,cell);
    if(roll==1){
     Damage(u,Die(),source,true);
     if(u.Ready&&Test(u,u.stats["Control"]+1-Penalty(u),"Hull blast")==0)u.burn=1;
    }
   }
  }
  Order TankShot(Unit z,Unit v,bool reaction){
   bool siege=z.role=="SiegeWalker";
   bool main=!reaction&&!z.breech&&z.fired!=s.round&&z.kit.guns[0].rounds>0&&(siege||v.Vehicle||Distance(z,v)>16||z.kit.guns[1].rounds==0);
   var gun=z.kit.guns[main?0:1];var w=kit.weapons[gun.id];
   if(gun.rounds==0||siege&&!main&&z.missileFired)return null;
   int range=reaction?12:w.range;
   var line=(from a in b.Cells(z,z.pos) from q in b.Cells(v,v.pos)
     where b.D(a,q)<=range&&b.Sight(a,q)>=0 orderby b.Sight(a,q),b.D(a,q) select new {a,q}).FirstOrDefault();
   if(line==null)return null;
   int count=main||gun.rounds<w.burst?1:w.burst;
   var o=new Order{actor=z,target=v,key=reaction?"Overwatch":w.name,weapon=gun.id,from=line.a,cell=line.q,ammo=count};
   if(!reaction)z.ap--;else z.reaction=s.round;
   if(main)z.fired=s.round;
   gun.rounds-=count;
   if(siege){if(main)z.breech=gun.rounds>0;else z.missileFired=true;}
   int dice=z.stats["Combat"]+(count==6?1:0)-(w.tier>v.tier?1:0)-b.Sight(line.a,line.q);
   Log(z.name+" • "+o.key+" → "+v.name);
   int n=Test(z,dice,o.key)-Math.Max(0,v.dodge);v.dodge=-1;
   if(n>0){
    int damage=DamageRoll(w,Extra(n));
    if(siege&&!main){
     foreach(var a in Blast(line.q,w.blast).ToList())Damage(a,damage,z,false,false,w.tier);
    }else Damage(v,damage,z,w.pierce,false,w.tier);
    if(main&&!siege&&v.Ready){
     var victims=v.Vehicle?Squad.Where(x=>x.Mounted&&x.station!="Passenger"):new[]{v};
     foreach(var rider in victims.Where(x=>x.line!=null&&x.Ready))
      if(Test(rider,rider.stats["Control"]-Penalty(rider),"Resist shock")==0){rider.stun=true;Log(rider.name+" stunned");}
    }
   }else Log(o.key+" missed");
   return o;
  }
  public bool ReactionZone(Unit tank,int p){
   return !Inserting&&tank.Ready&&tank.role=="ShockTank"&&tank.enemy&&tank.reaction!=s.round&&tank.kit.guns[1].rounds>0&&
    b.Cells(tank,tank.pos).Any(q=>b.D(q,p)<=12&&b.Sight(q,p)>=0);
  }
  public bool ReactionRisk(Order o){
   if(o==null||o.key=="Sneak"&&o.cell==o.from||!o.Valid||o.actor.cloaked||!Field||J.tank<0||!(Walk(o.key)||o.key=="Drive"||o.key=="Jet"||o.key=="Exit"))return false;
   return Visible.Any(z=>z.Vehicle&&b.Cells(o.key=="Drive"?APC:o.actor,o.cell).Any(q=>ReactionZone(z,q)));
  }
  void Overwatch(Order o){
   if(o.actor.cloaked||o.key=="Sneak"&&o.cell==o.from||o.key=="Drive"&&o.path.Count==0)return;
   var v=o.actor.Mounted?APC:o.actor;
   foreach(var z in Pack.Where(e=>e.role=="ShockTank"&&e.reaction!=s.round&&e.Ready).ToArray()){
    if(!v.Ready||Distance(z,v)>12)continue;
    var shot=TankShot(z,v,true);
    if(shot!=null)alerts.Enqueue(new[]{"TANK OVERWATCH","Coaxial MG → "+v.name+" • "+(v.Ready?v.hp+(v.Vehicle?" Hull":" HP"):"down")});
   }
  }
  Order TankAction(Unit z){
   if(z.breech&&z.ap>=2){
    z.ap-=2;z.breech=false;Log(z.name+" • cycles railgun");return new Order{actor=z,key="Breech",cell=z.pos,from=z.pos};
   }
   var targets=Ground.Where(v=>v.Vehicle||!v.cloaked&&z.spotted.Contains(v.id)).OrderByDescending(v=>v.Vehicle&&Crew("Driver")!=null)
     .ThenBy(v=>Distance(z,v)).ToList();
   foreach(var v in targets){
    if(v.Vehicle&&z.fired==s.round&&targets.Any(t=>!t.Vehicle))continue;
    var o=TankShot(z,v,false);if(o!=null){Finish();return o;}
   }
   var goal=targets.FirstOrDefault();
   if(goal==null&&z.interest<0){z.ap=0;return null;}
   int destination=goal!=null?goal.pos:z.interest;
   var routes=b.Paths(z,Stride(z));
   int best=Enumerable.Range(0,b.N).Where(q=>routes.cost[q]<=Stride(z))
    .OrderBy(q=>b.D(q,destination)).ThenBy(q=>routes.cost[q]).First();
   if(best==z.pos){z.ap=0;return null;}
   var move=new Order{actor=z,key="Move",cell=best,from=z.pos,path=routes.Path(best)};
   z.ap--;z.pos=best;b.Index(s);Log(z.name+" • Move → "+b.Label(best));return move;
  }
 }
}
