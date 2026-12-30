using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public static readonly string[][] Families={
   new[]{"Canine","Raptor","Brute","Marksman","Behemoth","Vitarch","Crab","SiegeBeast","Warframe"},
   new[]{"Drone","Purifier","Fabricator","Assassin","Suppressor","Nexus","Scorcher","ShockTank","SiegeWalker"},
   new[]{"Thrall","Wight","Hound","Blight","Weaver","Shaper","Choir","Engine","Colossus"},
   new[]{"Spider","Pede","Stalker","Spitter","Tank","Queen","Guard","Titan","Matriarch"}};
  public static string[] Family(string faction){return Families[Array.IndexOf(new[]{"Remade","Convergence","Lamentarii","Star Spiders"},faction)];}
  public static readonly Dictionary<string,string> Names=new Dictionary<string,string>{
   {"MBT","UCMC Battle Tank"},{"Manticore","Manticore"},{"Goliath","Goliath"},{"SiegeWalker","NEXUS Siege Walker"},{"Titan","Titan Tank Bug"},{"Matriarch","Star Spider Queen"},{"SiegeBeast","Siege Behemoth"},{"Warframe","Vitarch Warframe"},{"Engine","Corpse Engine"},{"Colossus","Ossuary Colossus"},{"Crab","Crabomination"},{"Guard","Brood Guardian"},{"Scorcher","Purifier Scorcher"},{"Choir","Chorister"},{"APC","UCMC Combat APC"},
   {"ShockTank","NEXUS Shock Tank"},{"Spider","Star Spider"},{"Pede","Arachnopede"},{"Vitarch","Vitarch Overseer"},{"Purifier","Purifier Soldier"},{"Canine","Remade Canine"},{"Raptor","Remade Raptor"},{"Behemoth","Remade Behemoth"},
   {"Tank","Tank Bug"},{"Spitter","Spitter"},{"Stalker","Stalker"},{"Queen","Brood Mother"},{"Brute","Remade Brute"},{"Marksman","Remade Marksman"},{"Drone","Security Drone"},{"Assassin","Purifier Assassin"},{"Fabricator","Fabricator Drone"},{"Suppressor","Suppression Automaton"},{"Nexus","NEXUS Exterminator"},{"Thrall","Thrall"},{"Hound","Bone Hound"},{"Blight","Blightbearer"},{"Weaver","Fleshweaver"},{"Shaper","Lamentarii Shaper"}
  };
  public static string ContactName(string r){return Names.ContainsKey(r)?Names[r]:r;}
  static string SupportRole(int f){return Families[f][0];}
  static string[] Roster(int f,int act,bool overseer,Random rnd){
   var family=Families[f];var a=new List<string>{family[0],family[1]};
   if(overseer)a.Add("Vitarch");
   int[][] strength={new[]{9,12,15,18},new[]{5,6,8,10},new[]{6,8,10,13},new[]{9,12,16,20}};
   int size=strength[f][act]+rnd.Next((f==0||f==3)?(act<2?4:5):f==1&&act==0?2:3);
   if(act>=1)a.Add(family[rnd.Next(2,act>=2?5:4)]);
   if(act==3&&!overseer&&rnd.Next(3)==0)a.Add(family[5]);
   while(a.Count<size){
    // Specialist support in small numbers. Retain a screen of rank and file.
    int pick=rnd.Next(10);
    int index=pick<6?0:pick<9||act==0?1:rnd.Next(2,4);
    if(f==1&&act==0)index=0;
    a.Add(family[index]);
   }
   return a.OrderByDescending(r=>r=="Queen"||r=="Tank"||r=="Nexus"||r=="Behemoth").ToArray();
  }
  // Keep approach lanes clear of objectives. Reserve each entire footprint.
  void PlaceContacts(Job j,Board board,List<int> open){
   var zone=Enumerable.Range(0,board.N).Where(q=>board.zone[q]).ToArray();
   var taken=new HashSet<int>(j.points);taken.Add(j.cache);
   var cells=open.Where(p=>p/board.W<=14&&zone.All(z=>board.D(z,p)>=8)).ToList();
   var starts=new List<int>();
   // Rotate through three approaches without sacrificing footprint safety.
   int lane=j.forecast%3;
   Routes large=null;
   foreach(var r in j.enemies){
    int w=kit.roles[r].size;
    var body=new Unit{width=w,height=w};
    if(w==2&&large==null)large=board.LandingRoutes(body);
    Func<int,bool> fits=q=>(w!=2||large.cost[q]!=int.MaxValue)&&board.Cells(body,q).All(v=>!board.Solid(v)&&!taken.Contains(v)&&zone.All(z=>board.D(v,z)>=8));
    int p=0;
    if(j.faction=="Convergence"&&j.boss==null){
     // Start most machines behind cover. They must manoeuvre to acquire the landing zone.
     p=cells.FirstOrDefault(q=>(q%board.W)*3/board.W==lane&&fits(q)&&zone.All(z=>board.D(z,q)>(r=="Purifier"?20:15)||board.Sight(q,z)<0));
    }
    if(p==0&&j.boss==null&&w==1)p=cells.FirstOrDefault(q=>(q%board.W)*3/board.W==lane&&fits(q));
    if(p==0)p=cells.FirstOrDefault(fits);
    lane=(lane+1)%3;
    if(p==0)throw new Exception("No entry for "+r+" at "+j.title);
    starts.Add(p);taken.UnionWith(board.Cells(body,p));
   }
   j.starts=starts.ToArray();
  }
  void RecordContacts(){
   if(T==null)return;
   foreach(var z in s.units.Where(v=>v.enemy&&(!Field||v.seen))){
    if(!T.archive.ContainsKey(z.role)){
     T.archive[z.role]=new int[3];T.firstContact[z.role]="#"+Op.number.ToString("00")+"  "+Assignment;
     Op.discoveries.Add(z.role);
    }
    var totals=T.archive[z.role];totals[0]++;if(z.dead)totals[1]++;totals[2]+=z.slain;
   }
  }
  Order Ability(Unit z,List<Unit> live){
   string r=z.role;var ally=Pack.Where(a=>a!=z&&a.burn==0&&a.hp<a.max&&Distance(z,a)<=6&&b.Sight(z.pos,a.pos)>=0).OrderBy(a=>a.hp).FirstOrDefault();
   if((r=="Fabricator"||r=="Weaver")&&ally!=null&&z.ap==2){
    ally.hp=Math.Min(ally.max,ally.hp+Die(3)+1);return Use(z,ally,"Restore");
   }
   if(r=="Drone"&&z.burn==0&&z.hp<=2&&z.ap==2){z.hp=Math.Min(z.max,z.hp+Die(3));return Use(z,z,"Self repair");}
   if((r=="Queen"||r=="Shaper")&&z.called<2&&s.round>=2+2*z.called&&z.ap==2){
    z.called++;var a=Spawn(r=="Queen"?"Spider":"Thrall","Spawn "+z.called,1);a.ap=0;return Use(z,a,"Summon");
   }
   if((r=="Pede"||r=="Assassin")&&!z.hidden&&z.ap==2&&s.round%3==1&&live.All(v=>Distance(z,v)>2)){
    z.hidden=true;if(r=="Pede")z.buried=1;return Use(z,z,r=="Pede"?"Burrow":"Cloak");
   }
   return null;
  }
  Order Use(Unit z,Unit a,string key){
   z.ap--;Log(z.name+" • "+key+" • "+a.name);return new Order{actor=z,target=a,from=z.pos,cell=a.pos,key=key};
  }
  public static readonly Dictionary<string,int> Reach=new Dictionary<string,int>{
   {"Crab",5},{"Scorcher",6},{"Guard",3},{"Choir",10},{"Titan",10},{"Matriarch",12},{"SiegeBeast",1},{"Warframe",14},{"Engine",20},{"Colossus",1},{"SiegeWalker",40},
   {"Tank",8},{"Spitter",10},{"Marksman",19},{"Drone",15},{"Assassin",12},{"Suppressor",14},{"Nexus",16},{"Shaper",12},{"Blight",6}};
  Order Variant(Unit z,List<Unit> live){
   string r=z.role;int range;if(!Reach.TryGetValue(r,out range))range=1;
   var v=live.Where(a=>Distance(z,a)<=range&&b.Cells(z,z.pos).Any(q=>b.Sight(q,a.pos)>=0)).OrderBy(a=>Distance(z,a)).FirstOrDefault();
   if(v==null)return null;
   int distance=Distance(z,v);bool close=distance==1;
   string key=r=="Tank"?(close?"Chitinous ram":"Acid spray"):r=="Assassin"?(close?"Laser blade":"Silenced blaster"):r=="Drone"?(distance<=10&&z.ap==2?"Stun beam":"Plasma blaster"):r=="Nexus"?"Missile":r=="Marksman"?"Long rifle":r=="Spitter"?"Acid glob":r=="Shaper"?"Dread":r=="Suppressor"?"Pinning burst":r=="Hound"?"Trip":r=="Brute"?"Hammer":r=="Blight"?"Blight":"Claw";
   if(z.mark==null)z.mark=v.id;
   if(key!="Silenced blaster")z.hidden=false;
   var hit=Use(z,v,key);hit.weapon="bite";
   var victims=live.Where(a=>a==v||r=="Nexus"&&b.D(v.pos,a.pos)<=1||r=="Tank"&&!close&&Cone(z,v,a)).ToList();
   foreach(var a in victims){
    int sight=b.Cells(z,z.pos).Select(q=>b.Sight(q,a.pos)).Where(q=>q>=0).DefaultIfEmpty(-1).Min();if(sight<0)continue;
    int n=Test(z,z.stats["Combat"]+(r=="Assassin"&&z.mark==a.id?1:0)-(close?0:sight),key)-(a.dodge<0?0:a.dodge);a.dodge=-1;
    if(n<1)continue;
    bool stun=key=="Stun beam";
    int raw=(r=="Tank"&&close?Die()+Die():Die(stun||close&&r!="Brute"||r=="Blight"?3:6))+Extra(n);
    Damage(a,stun?Math.Min(a.hp-1,raw):raw,z,key=="Laser blade");
    if(!a.Ready||a.Sentry||a.Vehicle)continue;
    if(r=="Shaper")Stress(a);
    if(Test(a,a.stats["Control"]-Penalty(a),"Resist "+key)>0)continue;
    if(r=="Spitter"||r=="Tank"&&!close)a.burn=2;
    if(r=="Tank"&&close||r=="Brute")Knockback(z,a);
    if(stun||r=="Suppressor")a.stun=true;
    if(r=="Hound")a.prone=true;
    if(r=="Blight")a.weak=3;
   }
   Finish();return hit;
  }
  bool Cone(Unit z,Unit v,Unit a){
   int x=v.pos%b.W-z.pos%b.W,y=v.pos/b.W-z.pos/b.W,i=a.pos%b.W-z.pos%b.W,j=a.pos/b.W-z.pos/b.W;
   return Distance(z,a)<=8&&x*i+y*j>2*Math.Abs(x*j-y*i);
  }
 }
}
