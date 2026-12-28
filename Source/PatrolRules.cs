using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public static bool ValidStats(int[] a){return a!=null&&a.Length==3&&a.Sum()==8&&a.All(n=>n>=2&&n<=4);}
  public static readonly string[] Roles={"Assault","Medic","Tech","Heavy","Sniper"};
  public void SetRole(int slot,string role){
   var seat=T.seats[slot];var l=seat.line;
   var template=spec.roster.First(a=>a.role==role);
   l.role=role;l.stats=(int[])template.stats.Clone();l.sprite=null;
   seat.hp=Maximum(l);
  }
  public bool HasSentry(int i){return Field?Op.sentries[i]:Op.turret;}
  public bool HasShell(int i){return Field?Op.shells[i]:Op.tortoise;}
  public void Score(Unit u,string reason){
   if(u==null||u.enemy||u.Sentry)return;
   u.objectives++;Log(u.name+" • "+reason+" • +1 XP");
  }
  public void CreditClear(){
   if(Field&&!BossStage&&J.kind=="Eliminate"&&Op.triggered&&!Pack.Any()&&J.lastKill!=null)
    Score(Squad.FirstOrDefault(v=>v.id==J.lastKill),"Eliminate");
  }
  public bool Leadership{get{return J.kind=="Rescue"||J.kind=="Recon";}}
  public int Need{get{return Op.number>=11?2:1;}}
  public int WorkAP{get{return J.kind=="Activate"||J.kind=="Demolish"?2:1;}}
  public string WorkStat{get{return Leadership?"Command":"Technical Control";}}
  public int WorkDice(Unit u){
   return (Leadership?u.stats["Command"]:u.stats["Control"]+Role(u).tech+(u.kit.gear=="Tech kit"?1:0)+(u.Has("Tech Savvy")?1:0))-Penalty(u);
  }
  public string Requirement{get{return WorkStat+" • "+Need+(Need==1?" success":" successes")+" per site • "+WorkAP+" AP";}}
  public bool TestSite{get{return Field&&J.points.Length>0;}}
  public static readonly string[] SupplyNames={"Field supplies","Ammunition stores","Medical supplies","Military stores","Fabrication materials","Restricted ordnance","Strategic reserves","Colonial logistics depot"};
  public static int SupplyValue(int roll){
   return roll<20?3:roll<40?4:roll<55?5:roll<70?6:roll<80?7:roll<90?8:roll<95?9:10;
  }
  void RollSupplies(){
   var rng=new Random(s.seed^694211);
   foreach(var j in T.route){
    j.salvage=j.forecast==6?8+rng.Next(3):SupplyValue(rng.Next(100));
    if(j.next!=null)j.next.salvage=SupplyValue(rng.Next(100));
   }
  }
  void UpgradeSupply(){
   if(J.salvage!=0)return;
   RollSupplies();
   // Keep the value already briefed. Replace a future repeat offer in legacy campaigns.
   J.salvage=J.forecast==6?6:3;
   var current=T.route[Op.number-1];
   if(J.next!=null&&current.next!=null)J.next.salvage=current.next.salvage;
  }
  public void PlanDrops(){
   // Each four-mission section has three data sites. Keep terrain selection
   // independent of the three late rolls and of the combat RNG.
   var schedule=new Random(s.seed^834511);
   var opportunities=new bool[19];
   for(int block=0;block<16;block+=4){
    int skip=block+schedule.Next(4);
    for(int i=block;i<block+4;i++)opportunities[i]=i!=skip;
   }
   for(int i=16;i<19;i++)opportunities[i]=schedule.Next(2)==0;
   var random=new Random(s.seed^834512);
   for(int i=0;i<19;i++){
    if(!opportunities[i])continue;
    var job=T.route[i];
    var map=maps[job.site];var board=new Board(map);
    var form=job.site==6?spec.formations[0]:map.formations[0];
    var paths=board.Paths(new Unit{pos=board.P(form[0],form[1])},board.N*2);
    var taken=new HashSet<int>(job.points);
    for(int j=0;j<job.starts.Length;j++){
     int w=kit.roles[job.enemies[j]].size;
     taken.UnionWith(board.Cells(new Unit{width=w,height=w},job.starts[j]));
    }
    var spots=Enumerable.Range(0,board.N).Where(p=>p/board.W>=5&&p/board.W<=16&&p%board.W>2&&p%board.W<board.W-3&&
     !board.zone[p]&&paths.cost[p]!=int.MaxValue&&board.D(p,job.cache)>=7&&!taken.Contains(p)&&job.points.All(z=>board.D(z,p)>=4)&&map.entries.All(z=>board.D(board.P(z[0],z[1]),p)>2));
    job.data=spots.OrderBy(p=>random.Next()).First();
   }
  }
  public string[] WaveParty(){
   var family=Family(J.faction);
   // Leave unique commanders, large bodies and bosses in the opening force.
   return J.enemies.Select((r,i)=>r==J.boss||r==family[5]||kit.roles[r].size>1?family[1]:r).ToArray();
  }
 }
}
