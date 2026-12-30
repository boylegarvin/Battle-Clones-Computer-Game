using System;
using System.Collections.Generic;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  void PlanStealth(){
   var rng=new Random(s.seed^47371);
   var ranked=T.route.Take(19).OrderBy(j=>rng.NextDouble()+(j.kind=="Defend"?2:j.kind=="Recon"?-1:0)).ToArray();
   for(int i=0;i<19;i++)ranked[i].landing=i<10?"Covert":i<16?"Contested":"Hot";
   for(int i=0;i<19;i++){
    var j=T.route[i];
    PlanResponse(j,i/5,rng);
    if(j.next!=null){j.next.landing="Hot";PlanResponse(j.next,i/5,rng);}
   }
   T.route[19].landing="Hot";
  }
  void PlanResponse(Job j,int act,Random rng){
   j.patrol.enabled=rng.Next(100)<new[]{65,75,80,90}[act];
   j.response.enabled=rng.Next(100)<new[]{35,45,55,65}[act];
   j.distress.enabled=rng.Next(100)<new[]{15,25,35,45}[act];
   if(!j.patrol.enabled){j.patrol.round=0;j.jammer=false;}
   if(j.distress.enabled){
     var map=maps[j.site];var board=new Board(map);
     var f=j.site==6?spec.formations[0]:map.formations[0];
     var paths=board.Paths(new Unit{pos=board.P(f[0],f[1])},board.N*2);
     j.relay=Enumerable.Range(0,board.N).Where(p=>p/board.W>=7&&p/board.W<=15&&paths.cost[p]!=int.MaxValue&&!board.zone[p]&&
      board.D(p,j.cache)>3&&(j.data<0||board.D(p,j.data)>3)&&j.points.All(a=>board.D(a,p)>3)&&
      j.starts.All(a=>board.D(p,a)>1)).OrderBy(p=>Math.Abs(paths.cost[p]-12)+rng.NextDouble()).First();
    }
  }
  public string LinkName{get{return J.faction=="Star Spiders"?"Hive node":J.faction=="Convergence"?"Uplink":J.faction=="Remade"?"Pack beacon":"Choir relay";}}
  public bool LinkLive{get{return Field&&J.distress.Pending&&J.distress.round==0;}}
  public string WaveState(Wave w){
   if(!w.enabled)return "—";
   if(w.cut)return "CUT";
   if(w.sent)return "IN";
   if(w.round>J.limit)return "LATE";
   if(w.round>0)return "R"+w.round;
   if(w==J.distress){
    if(J.dueSignal<0)return "IDLE";
    var caller=Pack.FirstOrDefault(v=>v.caller);
    return caller!=null&&b.D(caller.pos,J.relay)<=1&&b.Physical(caller.pos,J.relay)>=0?"AT LINK":"RUNNER";
   }
   return "QUIET";
  }
  public Queue<string[]> alerts=new Queue<string[]>();
  public string WaveReport(Job job){
   if(Op.number==20)return "TRANSPORT EVACUATION   /   SCRIPTED REINFORCEMENTS";
   Func<Wave,string> show=w=>!w.enabled?"—":w.cut?"CUT":w.sent?"+"+job.enemies.Length+" R"+w.round:w.round>job.limit?"LATE":w.round>0?"PENDING":"QUIET";
   return "PATROL "+show(job.patrol)+"   /   ALARM "+show(job.response)+"   /   SOS "+show(job.distress);
  }
  public string WaveSummary(){
   var lines=new List<string>();
   if(J.patrol.enabled)lines.Add("Patrol "+WaveState(J.patrol)+(J.jammer&&J.patrol.Pending?" (tag LP cache to stop)":""));
   if(J.response.enabled)lines.Add("Alarm "+(J.response.round==0?"+2 rounds":WaveState(J.response)));
   if(J.distress.enabled)lines.Add(LinkLive?(J.dueSignal<0?"SOS +2 • stop caller or "+LinkName:"SOS can send end R"+Math.Max(s.round,J.dueSignal)+" • then +2"):"SOS "+WaveState(J.distress));
   return lines.Count==0?"No incoming waves. Lift R10.":WaveSize+" per wave   /   "+string.Join("   /   ",lines);
  }
  public string Incoming(){
   var a=new List<string>();
   if(J.patrol.Pending&&J.patrol.round==s.round+1)a.Add("PATROL");
   if(J.response.Pending&&J.response.round==s.round+1)a.Add("ALARM");
   if(J.distress.Pending&&J.distress.round==s.round+1)a.Add("SOS");
   return string.Join(" + ",a);
  }
  public bool AtLink(Unit u){return LinkLive&&b.D(J.relay,u.pos)<=1&&b.Physical(J.relay,u.pos)>=0;}
  public void InitializeField(bool committed=false){
   if(!Field)return;
   J.quiet=J.landing=="Covert";J.insertion=J.quiet?1:0;
   int i=0;
   foreach(var u in Squad)u.exposed=false;
   foreach(var z in Pack){
    z.spotted.Clear();z.caller=false;z.home=z.pos;z.watch=i++;z.marker=z.memory=-1;z.seen=false;z.awareness=J.quiet?0:J.landing=="Hot"?2:1;
    z.hidden=z.role=="Assassin"||z.role=="Stalker"||z.role=="Pede"||
      z.role=="Raptor"&&z.watch%2==1||z.role=="Wight"&&z.watch%2==1||z.role=="Spider"&&z.watch%3==1;
    if(z.role=="Pede")z.buried=1;
    if(z.awareness==2)z.interest=Squad.First(v=>v.Ready).pos;
    else if(z.awareness==1)z.interest=J.points.Length>0?J.points[0]:J.cache;
   }
   if(LinkLive){
    var caller=Pack.Where(z=>z.width==1&&z.role!="Pede").OrderBy(z=>z.role==J.boss||z.role=="Vitarch"?2:z.role=="Drone"||z.role=="Wight"||z.role=="Spider"||z.role=="Marksman"?0:1).ThenBy(z=>b.D(z.pos,J.relay)).First();
    caller.caller=true;caller.hidden=false;
   }
   foreach(var gun in Squad.SelectMany(u=>u.kit.packed))gun.hold=J.quiet;
   UpdateSight();
   if(committed&&J.landing=="Hot")foreach(var e in Pack)foreach(var u in Ground.Where(v=>Sighted(e,v.pos)))Spot(e,u);
  }
  void AlarmRaised(int p){
   if(!Field||J.alarm)return;
   J.alarm=true;
   if(J.response.Pending&&J.response.round==0){
    J.response.round=Math.Max(1,s.round)+2;
    alerts.Enqueue(new[]{"ALARM RAISED",J.response.round>J.limit?"Response after lift departure":"Response expected in round "+J.response.round+"   /   "+WaveSize+" contacts"});Log(J.response.round>J.limit?"ALARM • arrival after evacuation":"ALARM • reinforcements R"+J.response.round);
   }
   if(LinkLive){
    J.dueSignal=Math.Max(1,s.round)+1;
    Log("DISTRESS • stop the caller or destroy "+LinkName+" before transmission");
   }
  }
  public void StopSignal(){
   if(!LinkLive)return;
   J.distress.cut=true;J.dueSignal=-1;
   Log(LinkName+" silenced • SOS prevented");
   alerts.Enqueue(new[]{LinkName.ToUpperInvariant()+" SILENCED","SOS prevented    /    PATROL "+WaveState(J.patrol)+"    /    ALARM "+WaveState(J.response)});
  }
  void HitLink(int damage){
   if(!LinkLive)return;
   J.relayHP=Math.Max(0,J.relayHP-damage);Log(LinkName+" • "+J.relayHP+" HP");
   if(J.relayHP==0)StopSignal();
  }
  void LinkAction(Order o){
   if(o.cone.Count>0){ConeAttack(o);return;}
   if(o.key=="Cut link"){
    if(Test(o.actor,o.pool,"Disable "+LinkName,false,false,Need)>=Need){StopSignal();Score(o.actor,"Signal cut");}
   }else{
    o.actor.Gun.rounds--;
    int hits=Test(o.actor,o.pool,"Attack "+LinkName);
    if(hits>0)HitLink(DamageRoll(kit.weapons[o.actor.Gun.id],Silent(o.actor)&&o.actor.role!="Sniper"?0:Extra(hits)));
    else if(o.actor.Gun.id=="beam")o.actor.kit.hot=true;
   }
  }
  void SignalTurn(){
   if(!LinkLive)return;
   var caller=Pack.FirstOrDefault(z=>z.caller);
   if(caller==null){StopSignal();return;}
   if(J.dueSignal>=0&&s.round>=J.dueSignal&&b.D(caller.pos,J.relay)<=1&&b.Physical(caller.pos,J.relay)>=0){
    J.distress.round=s.round+2;alerts.Enqueue(new[]{"SOS TRANSMITTED","Distress response    /    "+WaveState(J.distress)});J.dueSignal=-1;
    Log(J.distress.round>J.limit?"SOS too late • arrival after evacuation":"SOS transmitted • reinforcements R"+J.distress.round);
   }
  }
  public void StartContact(bool ambush){
   if(!Inserting)return;
   J.quiet=false;J.insertion=0;s.round=0;
   Log(ambush?"Opening attack • first combat activation":"Infiltration complete • combat clock started");
   foreach(var v in s.units)v.ap=0;
   Initiative(ambush);
   J.initiativePending=s.packFirst;
  }
  void AfterOrder(Order o){
   if(!Field)return;
   if(!o.actor.enemy){
    Observe(o.actor.Mounted?APC:o.actor,o);
    if(Walk(o.key)||o.key=="Drive"||o.key=="Jet"||o.key=="Exit")Overwatch(o);
   }
   UpdateSight();
   if(Inserting&&(J.contact||J.alarm||o.key=="Work"&&J.progress>0||o.key=="Plans"||o.key=="Salvage"||o.key=="Cut link"&&J.distress.cut))StartContact(false);
  }
  void InfiltrationEnd(bool pack){
   foreach(var u in s.units.Where(v=>v.enemy==pack))u.ap=0;
   if(!pack){Begin(true);return;}
   Op.clock++;ClearSmoke();
   if(J.insertion>=3||J.contact||J.alarm){StartContact(false);return;}
   J.insertion++;Begin(false);
  }
  void ClearSmoke(){for(int i=0;i<b.N;i++)if(b.smoke[i]>0)b.smoke[i]--;UpdateSight();}
  Order Investigate(Unit z){
   bool call=z.caller&&LinkLive&&J.alarm;
   if(z.buried>0){
    if(Inserting||z.awareness==0&&s.round<6&&!Squad.Any(v=>v.Ready&&!v.cloaked&&Distance(z,v)<=4)){z.ap=0;return null;}
    z.buried=0;z.hidden=false;return Use(z,z,"Surface");
   }
   if(!call&&z.awareness>0&&z.interest>=0&&b.D(z.pos,z.interest)<=2){
    z.searchAge++;z.ap=0;
    if(z.searchAge>=2){z.interest=-1;z.awareness=0;z.searchAge=0;}
    return new Order{key="Search",actor=z,cell=z.pos,from=z.pos};
   }
   int goal=call?J.relay:z.interest;
   bool patrol=goal<0;
   if(call&&b.D(z.pos,goal)<=1&&b.Physical(z.pos,goal)>=0){z.ap=0;return null;}
   if(patrol){
    if(z.watch%3==0||z.role=="Wight"||z.role=="Spider"&&z.hidden){z.ap=0;return null;}
    goal=z.home<0?z.pos:z.home;
   }
   int steps=patrol?2:Math.Min(Role(z).stride,call?6:4);
   int start=z.pos;
   var routes=b.Paths(z,patrol?steps:b.N*2);
   int dir=((z.watch+J.insertion+s.round)/2)%2==0?1:-1;
   int dest=Enumerable.Range(0,b.N).Where(p=>routes.cost[p]!=int.MaxValue).
    OrderBy(p=>patrol?Math.Abs(p%b.W-goal%b.W-dir*3)+Math.Abs(p/b.W-goal/b.W):
      (call&&b.D(p,goal)<=1&&b.Physical(p,goal)>=0?0:1+b.D(p,goal))*(2*b.N+1)+routes.cost[p]).First();
   int end=routes.Path(dest).TakeWhile(p=>routes.cost[p]<=steps).DefaultIfEmpty(start).Last();
   z.ap=0;
   if(end==start)return null;
   var stepsTaken=routes.Path(end);Travel(z,stepsTaken);end=z.pos;
   if(!z.Ready){Finish();return null;}
   foreach(var v in Ground.Where(t=>!t.cloaked&&Sighted(z,t.pos)&&b.D(z.pos,t.pos)<=6)){
    if(Distance(z,v)<=1||Beats(z,v,v.pos,false,0))Spot(z,v);
   }
   return new Order{key=call?"Signal run":patrol?"Patrol":"Investigate",actor=z,from=start,cell=end,path=routes.Path(end)};
  }
 }
}
