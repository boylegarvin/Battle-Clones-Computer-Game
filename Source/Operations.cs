using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Game {
  public bool Transfer{get{return Field&&J.next!=null;}}
  public bool BossStage{get{return Field&&J.boss!=null;}}
  // Choose one operation per faction, spacing out the double deployments.
  bool Schedule(List<int> chosen,int[] pool){
   if(chosen.Count==4)return true;
   foreach(int i in pool){
    if(chosen.Any(p=>Math.Abs(i-p)<2||T.route[p].faction==T.route[i].faction))continue;
    chosen.Add(i);if(Schedule(chosen,pool))return true;chosen.RemoveAt(chosen.Count-1);
   }
   return false;
  }
  void Operations(Random rnd){
   var picks=new List<int>();
   var pool=Enumerable.Range(2,16).OrderBy(v=>rnd.Next()).ToArray();
   if(!Schedule(picks,pool))picks=new List<int>{3,7,11,16};
   foreach(int i in picks){
    var j=T.route[i];int f=Array.IndexOf(front.forces,j.faction);
    string boss=new[]{"Behemoth","Nexus","Shaper","Queen"}[f];
    var sites=new[]{new[]{6,2,5,8},new[]{2,5,6,8},new[]{8,0,4,1},new[]{3,8,6,1}}[f];
    int k=sites.First(v=>v!=j.site&&v!=T.route[i+1].site);
    string[] reveal={
     "The trail ends at a conversion plant. Something has torn the loading doors off their hinges. Kill the Behemoth before it reaches the ship.",
     "The last drone transmitted a wake command. An Exterminator has come online. Break the link by destroying the machine.",
     "The voices in the recording belong to our own crew. Stop the Shaper before it learns how to answer us.",
     "The drones were carrying food home. Follow the trail to the nest and kill the Brood Mother before she seeds another colony."};
    var second=new Job{site=k,title=j.title,boss=boss,faction=j.faction,kind="Eliminate",hook=reveal[f],
      enemies=new[]{boss}.Concat(Enumerable.Range(0,3+i/5).Select(a=>Families[f][a%2])).ToArray(),
      points=new int[0],wave=j.wave,patrol=new Wave{round=i<9?5:4},forecast=2};
    var board=new Board(maps[k]);var form=k==6?spec.formations:maps[k].formations;
    var route=board.Paths(new Unit{pos=board.P(form[0][0],form[0][1])},board.N*2);
    var open=Enumerable.Range(0,board.N).Where(q=>q/36>=4&&q/36<=16&&route.cost[q]!=int.MaxValue&&!board.zone[q]).OrderBy(q=>rnd.Next()).ToList();
    second.points=new[]{open.Where(p=>p/36>=7&&p/36<=12).OrderBy(p=>Math.Abs(route.cost[p]-14)).First()};
    open.Remove(second.points[0]);
    second.cache=open.First(q=>q/36>=13);
    // The boss needs a continuous route from its initial footprint to the approach.
    if(kit.roles[boss].size==2){
     var mobile=new Unit{width=2,height=2};
     int start=Enumerable.Range(0,board.N).First(p=>board.zone[p]&&board.Fit(mobile,p)>0);
     mobile.pos=start;var reach=board.Paths(mobile,board.N*2);
     open=open.OrderBy(q=>reach.cost[q]==int.MaxValue?1:0).ToList();
     PlaceContacts(second,board,open);
     if(reach.cost[second.starts[0]]==int.MaxValue)throw new Exception("Boss blocked at "+maps[k].name);
    }else PlaceContacts(second,board,open);
    j.next=second;
   }
  }
  void Transition(){
   alerts.Clear();var second=J.next;second.supply=J.supply;second.pilot=J.pilot;
   Op.firstReward=Op.cache?J.salvage:0;
   Op.firstWaves=WaveReport(J);
   foreach(var v in Squad){
    if(!v.dead&&!Aboard(v)){v.left=true;v.dead=true;v.hp=0;Log(v.name+" • missed transfer");}
    if(!v.dead&&!v.Ready){v.hp=1;v.prone=true;v.stun=true;Log(v.name+" • medevac stabilization");}
    v.ap=0;v.dodge=-1;
   }
   RecordContacts();s.units.RemoveAll(u=>u.enemy||u.Sentry);s.corpses.Clear();
   Op.cache=Op.triggered=false;Op.strike=Op.core=-1;Op.carrier="";Op.job=second;
   s.phase="deploy";s.round=0;s.packFirst=false;s.selected=s.units.FindIndex(v=>v.Ready);
   Bind(maps[J.site]);Formation(0);Op.screen="drop";
   for(int i=0;i<J.enemies.Length;i++)Create(ContactName(J.enemies[i])+" "+(i+1),J.enemies[i],J.starts[i],null);
   b.Index(s);InitializeField();Log("Second insertion • "+m.name+" • ten rounds • "+ContactName(J.boss));
  }
 }
}
