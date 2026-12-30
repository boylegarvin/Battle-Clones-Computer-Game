using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public static readonly string[] Assets={"APC","MBT","Manticore","Goliath"};
  public static readonly int[] Rates={6,9,10,12};
  public static string[] Adversaries{get{return Families.SelectMany(f=>f.Skip(7)).ToArray();}}
  public static bool Walker(Unit u){return u!=null&&(u.role=="Manticore"||u.role=="Goliath"||u.role=="SiegeWalker");}
  public bool Vacancy(Unit u){return u.role=="APC"||Crew("Driver")==null||!Walker(u)&&Crew("Gunner")==null;}
  public int Rate(int i){return i==0&&J.issued?0:Rates[i];}
  public int AssetCost{get{int i=Array.IndexOf(Assets,Op.asset);return Field&&i>=0?Rate(i):0;}}
  public bool CanAsset(string id){
   if(id=="")return true;
   int i=Array.IndexOf(Assets,id);
   return Field&&i>=0&&J.parks[i]>=0&&(i==0&&J.issued||Online(i<2?Vehicles:Walkers));
  }
  public bool Requisition(string id){
   if(!Field||Op.screen!="kit"||Op.locked||Op.paid||!CanAsset(id))return false;
   int i=Array.IndexOf(Assets,id);
   if(i>=0&&Price-AssetCost+Rate(i)>Op.lp)return false;
   Op.asset=id;J.driver=J.gunner=null;return true;
  }
  public static int HeavyChance(int n){return n<4||n>=20?0:n<=5?5:n<=10?15:n<=15?30:45;}
  static bool Approach(Board board,Unit hull){
   var route=board.Paths(hull,board.N*2);
   // Check a playable approach for this exact cross-section, including
   // diagonal clearance. A roomy but isolated landing pad isn't enough.
   return Enumerable.Range(0,board.N).Any(q=>q/board.W<=12&&route.cost[q]!=int.MaxValue);
  }
  void PlanMetal(bool demo){
   // Independent rolls keep infantry, logistics and research plans reproducible.
   var rng=new Random(s.seed^0x5a3b);
   for(int i=0;i<20;i++){
    var j=T.route[i];var family=Family(j.faction);
    if(demo&&i==0){j.issued=true;j.heavy="ShockTank";}
    else{
     if(i>=3&&i<19&&rng.Next(100)<48){
      int n=Array.FindLastIndex(j.enemies,id=>id==family[0]);
      if(n>0)j.enemies[n]=family[6];
     }
     if(rng.Next(100)<HeavyChance(i+1))j.heavy=family[7+rng.Next(2)];
    }
    int maxWidth=front.maxHullWidth[j.site];
    if(j.heavy!=null&&j.faction=="Convergence"&&kit.roles[j.heavy].span>maxWidth)
     j.heavy=maxWidth>=kit.roles["SiegeWalker"].span?"SiegeWalker":null;
    bool eligible=maxWidth>0&&j.next==null&&j.boss==null;
    if(!eligible&&j.heavy==null)continue;
    var map=maps[j.site];var board=new Board(map);
    var reserved=new HashSet<int>(j.points.Concat(new[]{j.data,j.cache,j.relay}));
    foreach(var entry in map.entries)reserved.Add(board.P(entry[0],entry[1]));
    var rows=j.site==6?spec.formations:map.formations;
    foreach(var row in rows)for(int t=0;t<row.Length;t+=2)reserved.Add(board.P(row[t],row[t+1]));
    for(int t=0;t<j.starts.Length;t++){
     var r=kit.roles[j.enemies[t]];
     foreach(int p in board.Cells(new Unit{height=r.size,width=r.span==0?r.size:r.span},j.starts[t]))reserved.Add(p);
    }
    int axle=board.P(rows[0][0],rows[0][1]);
    if(j.heavy!=null&&j.tank<0){
     var r=kit.roles[j.heavy];var enemy=new Unit{width=r.span,height=r.size};
     var approach=board.LandingRoutes(enemy);
     int nest=Enumerable.Range(0,board.N).Where(p=>p/board.W>=3&&p/board.W<=12&&board.D(p,axle)>=12&&
      approach.cost[p]!=int.MaxValue&&board.Fit(enemy,p)>0&&board.Cells(enemy,p).All(q=>!reserved.Contains(q)&&!board.zone[q]))
      .OrderBy(p=>Math.Abs(board.D(axle,p)-16)+Math.Abs(axle%board.W-p%board.W))
      .FirstOrDefault(p=>{enemy.pos=p;return board.Paths(enemy,r.stride).cost.Count(d=>d<=r.stride)>=6;});
     if(nest>0)j.tank=nest;else j.heavy=null;
    }
    if(!eligible)continue;
    if(j.heavy!=null)foreach(int p in board.Cells(new Unit{width=kit.roles[j.heavy].span,height=2},j.tank))reserved.Add(p);
    for(int k=0;k<3;k++){
     var hull=new Unit{width=kit.roles[Assets[k]].span,height=2};
     if(hull.width>maxWidth)continue;
     int park=Enumerable.Range(0,board.N).Where(p=>board.D(p,axle)<=7&&board.Fit(hull,p)>0&&
      board.Cells(hull,p).All(q=>!reserved.Contains(q))&&board.Cells(hull,p).Any(q=>board.zone[q]))
      .OrderBy(p=>board.D(axle,p)).FirstOrDefault(p=>{hull.pos=p;return Approach(board,hull);});
     j.parks[k]=park==0?-1:park;
    }
    if(j.issued)j.parks[0]=j.apc;
    j.parks[3]=j.parks[0];
   }
  }
  public void TrialEnemy(int index){
   string id=Adversaries[index];var f=Families.Single(a=>a.Contains(id));
   J.faction=front.forces[Array.IndexOf(Families,f)];J.heavy=id;J.wave=f[0];
   J.issued=false;
   J.enemies=new[]{f[0],f[0],f[6]};J.kind="Eliminate";J.points=new int[0];J.data=-1;
   J.title="Heavy Metal";J.hook="Live fire at Kestrel. Clear the apron and bring your pilots back before the last lift.";
  }
  // A shared targeting pass evaluates all occupied cells, including hull edges.
  Order MetalAttack(Unit z,List<Unit> live){
   string role=z.role;
   if(role=="Matriarch"&&z.called<2&&s.round>=2+2*z.called&&z.ap==2){
    z.called++;var hatch=Spawn("Guard","Hatchling "+z.called,1);hatch.ap=0;return Use(z,hatch,"Hatch guard");
   }
   int range=Reach[role];
   var line=(from v in live from a in b.Cells(z,z.pos) from q in b.Cells(v,v.pos)
    where b.D(a,q)<=range&&b.Sight(a,q)>=0
    orderby b.D(a,q),b.Sight(a,q) select new{v,a,q}).FirstOrDefault();
   if(line==null)return null;
   var target=line.v;bool touch=b.D(line.a,line.q)==1;
   string key=role=="Titan"?"Acid bombardment":role=="Matriarch"?"Venom lance":
    role=="SiegeBeast"?"Impale":role=="Warframe"?"Psychic crush":
    role=="Engine"?"Mortar":role=="Colossus"?"Bone maul":
    role=="Crab"?(touch?"Crushing claw":"Foam"):role=="Guard"?"Barbed tail":
    role=="Scorcher"?"Flamethrower":"Dirge";
   var o=Use(z,target,key);o.weapon=role=="Scorcher"?"flamer":"bite";o.from=line.a;o.cell=line.q;
   bool area=role=="Titan"||role=="Engine";
   if(role=="Scorcher"){
    for(int y=-6;y<=6;y++)for(int x=-6;x<=6;x++){
     int p=b.P(z.pos%b.W+x,z.pos/b.W+y);
     if(p>=0&&b.Physical(z.pos,p)>=0&&Cone(z,target,new Unit{pos=p}))o.cone.Add(p);
    }
   }
   var victims=area?Blast(line.q,1).ToList():role=="Scorcher"?live.Where(a=>a==target||Distance(z,a)<=6&&Cone(z,target,a)&&b.Physical(z.pos,a.pos)>=0).ToList():new List<Unit>{target};
   foreach(var v in victims){
    if(!v.Ready)continue;
    int n=Test(z,z.stats["Combat"]-(v.tier<z.tier?1:0)-(touch||role=="Scorcher"?0:b.Sight(line.a,line.q)),key)-Math.Max(0,v.dodge);
    v.dodge=-1;if(n<=0)continue;
    bool psychic=role=="Warframe"||role=="Choir";
    if(key!="Foam"){
     int raw=Die(role=="Choir"||role=="Guard"?3:6)+Extra(n);
     if((role=="SiegeBeast"||role=="Colossus")&&v.tier==2)raw+=Die();
     int before=v.hp;Damage(v,raw,z,role=="Warframe",role=="Scorcher",z.tier);
     if(role=="Colossus"&&v.hp<before&&z.burn==0)z.hp=Math.Min(z.max,z.hp+2);
    }
    if(!v.Ready||v.Vehicle||v.Sentry)continue;
    if(role=="Scorcher"||role=="Titan"){Ignite(v,z,role=="Scorcher");continue;}
    if(role=="Engine")continue;
    if(Test(v,v.stats[psychic?"Command":"Control"]-Penalty(v),"Resist "+key)>0)continue;
    if(psychic){Stress(v);if(role=="Warframe")v.stun=true;}
    else if(role=="Matriarch"||role=="Guard")v.poison=Die(3);
    else if(role=="SiegeBeast")v.prone=true;
    else if(key=="Foam")v.weak=1+Die(3);
    else v.stun=true;
   }
   Finish();return o;
  }
 }
}
