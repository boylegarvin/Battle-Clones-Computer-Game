using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
namespace BattleClones {
 public class Wave {
  public bool enabled,sent,cut;
  public int round;
  [System.Web.Script.Serialization.ScriptIgnore] public bool Pending{get{return enabled&&!sent&&!cut;}}
 }
 public class Job {
  public Wave patrol=new Wave(),response=new Wave(),distress=new Wave();
  public string driver,gunner,heavy,trace;
  public bool issued;
  public int[] parks={-1,-1,-1,-1};
  public int apc=-1,tank=-1;
  public int data=-1;
  public string lastKill;
  public string landing="Contested";
  public int insertion,relay=-1,relayHP=6,dueSignal=-1;
  public bool alarm,quiet,contact,initiativePending,siteSecured,network;
  public int salvage,cache, site,turns,progress,hold,forecast,visited;
  public string kind,faction,title,hook,twist,wave;
  public int[] points,starts;
  public string[] enemies;
  public Job next;
  public string boss;
  public bool jammer,timeout;
  public int limit=10;
  public bool supply;
 }
 public class Frontier {
  public string[] kinds,forces,stories,locations,second,voices;
  public int[] fees,interiors,darkSites,maxHullWidth;
  public int[][] followOnSites;
  public string[][] concepts;
 }
 public partial class Game {
  public Frontier front;
  public Mission[] maps;
  public bool Campaign{get{return T!=null&&T.patrol;}}
  public Job J{get{return Op==null?null:Op.job;}}
  public bool Field{get{return J!=null;}}
  public string ActName{get{return Op.number==20?"FINALE":Op.number>15?"CRISIS":Op.number>10?"ATTRITION":Op.number>5?"ESCALATION":"DEPLOYMENT";}}
  public bool Outdoor{get{return !Inside&&(!Field||!front.interiors.Contains(J.site));}}
  public int Fee{get{int n=Op.chosen.Count(x=>x);return n<5?0:n==5?1:3;}}
  public bool AtCache(Unit u){return Field&&!Op.cache&&b.D(u.pos,J.cache)<=1&&b.Sight(u.pos,J.cache)>=0;}
  public bool Carry{get{return Field&&(J.kind=="Recover"||J.kind=="Rescue");}}
  public bool Defense{get{return Field&&J.kind=="Defend";}}
  public string MissionAction{get{return Op.core>=0?"Recover":Op.triggered||J.progress>=J.points.Length?"":"Work";}}
  public string TaskText{get{
   if(BossStage)return "Kill the "+ContactName(J.boss)+" and "+BossTask+" at A (1 AP). Either order. Extract for +6 LP. Other enemies may be bypassed.";
   if(Defense)return "Keep a conscious clone in the mint zone and enemies off it for "+J.hold+" rounds. Watch the marked approaches. Then extract.";
   if(J.kind=="Eliminate")return "Clear all hostiles and extract. If the wave lands before you leave, destroy it too.";
   if(Carry)return "Stand beside the "+(J.kind=="Rescue"?"survivor. Escort":"pod. Secure")+" for 1 AP. Return the marked carrier to the mint zone. If downed, recover the "+CargoName+" at the marker.";
   return (J.kind=="Recon"?"Survey both sites for 1 AP each.":J.kind=="Activate"?"Restore two relays for 2 AP each.":"Plant two charges for 2 AP each. Detonation is remote after liftoff.")+" Work beside A, then B. Return to the evacuation zone and extract.";
  }}
  public string BossTask{get{return J.boss=="Behemoth"?"burn the gene bank":J.boss=="Shaper"?"silence the choir":J.boss=="Queen"?"torch the eggs":"purge the backup";}}
  public string Verb{get{return BossStage?BossTask.Split(' ')[0]:J.kind=="Recover"?"Secure":J.kind=="Rescue"?"Escort":J.kind=="Recon"?"Survey":J.kind=="Activate"?"Link":"Plant";}}
  public string ProgressText{get{
   if(Op.core>=0)return "Recover at "+b.Label(Op.core);
   if(BossStage)return Op.triggered?"Site secure • extract":J.progress==0?Verb+" A • "+b.Label(J.points[0]):"Eliminate "+ContactName(J.boss);
   if(Op.triggered)return Carry?"Return carrier to EVAC":"Objective complete • extract";
   if(Defense)return (Op.number==20?"Transports":"Hold rounds")+"  "+J.progress+" / "+J.hold;
   if(J.kind=="Eliminate")return "Visible hostiles   "+Visible.Count()+(Visible.Any()?"":" • search");
   return Verb+"   "+(J.progress==0?"A":"B")+"   /   "+b.Label(J.points[J.progress]);
  }}
  public void Library(){
   if(maps!=null)return;
   string dir=Path.Combine(Files.Root,"Content");if(!Directory.Exists(dir))dir="Content";
   front=Files.Read<Frontier>(Path.Combine(dir,"frontier.json"));
   if(front.maxHullWidth.Length!=front.locations.Length)throw new InvalidDataException("Missing landing clearance");
   maps=Enumerable.Range(0,front.locations.Length).Select(i=>i==6?yard:Files.Read<Mission>(Path.Combine(dir,"site"+i+".json"))).ToArray();
  }
  public static string Outcome(int number,int wins,int losses,bool won,bool stranded){
   if(number>=20)return won&&wins>=14?"Tour complete":"Finale lost";
   if(losses>=7)return "Seven failures";
   return stranded?"Crew depleted":"";
  }
  public void Commission(bool dust,int site=-1,int task=0,int force=3,bool heavy=false){
   if(heavy){site=5;task=4;force=1;}
   Library();T.patrol=true;T.opener=dust;
   var rnd=new Random(s.seed^33475);
   // The opener draws one of the two survey sectors. Subsequent landings
   // prefer unvisited ground across both sectors. Kestrel hosts the finale.
   int sector=maps.Length/2;
   int opening=new Random(s.seed^0x5401).Next(2)==0?sector:0;
   int last=-1;var visits=new int[maps.Length];
   int offset=rnd.Next(19);
   var kinds=new System.Collections.Generic.List<int>();
   var forces=new System.Collections.Generic.List<int>();
   int vitarch=15+rnd.Next(5);
   for(int n=1;n<=20;n++){
    var choices=(n==1?Enumerable.Range(opening,sector):Enumerable.Range(0,maps.Length)).Where(v=>v!=last&&(n!=19||v!=5)).OrderBy(v=>visits[v]).ThenBy(v=>rnd.Next());
    int k=n==20?5:n==1&&dust?6:n==1&&site>=0?site:choices.First();
    if(kinds.Count==0)kinds.AddRange(Enumerable.Range(0,7).OrderBy(v=>rnd.Next()));
    int index=n==1&&site>=0?task:kinds[0];kinds.Remove(index);
    var here=T.route.Where(v=>v.site==k).ToArray();
    if(n<20&&n>1){
     Func<int,bool> fresh=v=>!(k==5&&v==1)&&!here.Any(q=>q.kind==front.kinds[v]);
     int pick=kinds.FirstOrDefault(fresh);
     if(!fresh(pick))pick=Enumerable.Range(0,7).First(fresh);
     if(!fresh(index)){kinds.Insert(0,index);index=pick;kinds.Remove(index);}
    }
    string kind=n==20?"Defend":front.kinds[index];
    if(forces.Count==0)forces.AddRange(Enumerable.Range(0,4).OrderBy(v=>rnd.Next()));
    int f=n==20?0:n==vitarch?0:n==1&&site>=0?force:forces[0];forces.Remove(f);
    if(n>1&&n<20&&n!=vitarch&&here.Length>0&&here.Last().faction==front.forces[f]){
     forces.Insert(0,f);f=Enumerable.Range(1,3).Select(v=>(f+v)%4).OrderByDescending(v=>forces.Contains(v)).First();
     forces.Remove(f);
    }
    int act=Math.Min(3,(n-1)/5);int size=4+2*act+(f==0||f==3?2:0);
    var job=new Job{site=k,kind=kind,title=n==20?"Last Flight Out":front.locations[k]+" · "+kind,faction=front.forces[f],hold=n==20?6:5+act/2,
     hook=n==20?"Kestrel is the last working port. Six transports are waiting on the apron. The children boarded first. Their parents are still in the queue.":visits[k]==0&&k!=6?maps[k].transmission:front.stories[(n+offset)%19],
     forecast=rnd.Next(1,7),visited=visits[k]++,wave=f==1?"Purifier":f==2?"Wight":f==3?"Spider":"Raptor"};
    rnd.Next(2); // Preserve 4.7 terrain and roster seeds after moving response rolls out of the layout stream.
    if(n<20){
     string[] plot=front.concepts[f][index==5&&(n+offset)%2==0?7:index].Split('|');
     job.title=plot[0];job.hook=plot[1];job.jammer=job.forecast==3;
     job.patrol.round=act>=2||kind=="Defend"?4:4+rnd.Next(2);
    }
    last=k;
    job.twist=job.forecast==1?"Orbital blackout":job.forecast==6?"Priority salvage":act>0?"Incoming patrol":"Clear approach";
    job.enemies=Roster(f,act,n==vitarch,rnd);job.wave=SupportRole(f);
    if(n==20)job.enemies=new[]{"Marksman","Brute","Raptor","Raptor","Raptor","Raptor","Canine","Canine","Canine","Canine","Canine","Canine","Canine","Canine","Canine"};
    var board=new Board(maps[k]);var formations=k!=6?maps[k].formations:spec.formations;int start=board.P(formations[0][0],formations[0][1]);
    var route=board.Paths(new Unit{pos=start},board.N*2);
    var open=Enumerable.Range(0,board.N).Where(q=>q%36>=3&&q%36<=32&&q/36>=4&&q/36<=16&&route.cost[q]!=int.MaxValue&&!board.zone[q]).OrderBy(q=>rnd.Next()).ToList();
    job.points=kind=="Defend"||kind=="Eliminate"?new int[0]:open.Where(q=>q/36>=9&&q%36<15).Take(1).Concat(open.Where(q=>q/36>=7&&q%36>20).Take(1)).Take(kind=="Rescue"||kind=="Recover"?1:2).ToArray();
    if(k!=6){
     var anchors=maps[k].interactions.Select(x=>board.P(x[0],x[1])).OrderBy(x=>rnd.Next()).ToArray();
     if(anchors.Any(p=>p<0||route.cost[p]==int.MaxValue||board.zone[p]))throw new InvalidDataException("Bad objective in "+maps[k].name);
     if(job.points.Length>0)job.points=job.points.Length==1?new[]{anchors[0]}:new[]{anchors[0],anchors.Skip(1).OrderByDescending(q=>board.D(q,anchors[0])).First()};
     job.cache=anchors.First(q=>!job.points.Contains(q));
     open.Remove(job.cache);
    }
    job.starts=open.Where(q=>q/36<=13&&!job.points.Contains(q)).Take(job.enemies.Length).ToArray();
    if(k==6)job.cache=open.First(q=>q/36>8&&!job.starts.Contains(q)&&!job.points.Contains(q));
    PlaceContacts(job,board,open);
    if(job.starts.Length!=job.enemies.Length||job.points.Length!=(kind=="Defend"||kind=="Eliminate"?0:kind=="Rescue"||kind=="Recover"?1:2)||maps[k].entries.Any(x=>route.cost[board.P(x[0],x[1])]==int.MaxValue)||formations.Any(row=>Enumerable.Range(0,6).Any(i=>!board.zone[board.P(row[2*i],row[2*i+1])]||route.cost[board.P(row[2*i],row[2*i+1])]==int.MaxValue)))throw new InvalidDataException("Disconnected route at "+maps[k].name);
    T.route.Add(job);
   }
   Operations(rnd);RollSupplies();PlanDrops();PlanStealth();PlanArmour(heavy);PlanWatch();
   if(!dust)Assign();
   Op.screen="course";
  }
  public void Assign(){
   alerts.Clear();Library();Op.job=Copy(T.route[Op.number-1]);Bind(maps[J.site]);
   if(T.research>=Projects.Length)J.data=-1;
   if(J.visited>0){
    int prior=T.route.FindLastIndex(Op.number-2,Op.number-1,v=>v.site==J.site);
    if(prior>=0&&prior<T.journal.Count){
     Entry e=T.journal[prior];
     bool clear=e.result=="Mission complete";
     if(Op.number<20){
      string[] traces={"The specimen vault has thawed. A trail of wet prints stops at the surgical door.","The clinic has opened again. Its waiting room is full of unattended radios.","The furnace is cold. Someone has routed the fuel line into a buried tanker.","New crystal is growing in the boot prints we left on the bank.","The mess tables are set for six. Our names are on the place cards.","The terminal has become a shelter. Suitcases are stacked against the glass.","The drilling crew have found a second shaft under the rig.","The turbine stopped at dawn. The submarine is still tied up, running on its batteries.","The survey stakes have all moved. Each one is exactly a metre closer to the gate."};
      if(J.visited==1)J.trace=maps[J.site].echo??(J.site<traces.Length?traces[J.site]:null);
     }
     if(Op.number<20&&J.patrol.enabled)J.patrol.round=Math.Max(4,Math.Min(6,J.patrol.round+(clear&&!Defense?1:-1)));
    }
   }
   Op.screen="bay";
  }
  public bool NearWork(Unit u){return Field&&J.progress<J.points.Length&&b.D(u.pos,J.points[J.progress])<=1&&b.Sight(u.pos,J.points[J.progress])>=0;}
  public int WaveSize{get{return J.enemies.Length;}}
  public void PatrolEnd(){
   if(!Field)return;
   if(Defense&&!Op.triggered){
    if(Squad.Any(u=>u.Ready&&Aboard(u))&&!Pack.Any(v=>b.Cells(v,v.pos).Any(p=>b.zone[p]))){
     J.progress++;Log((Op.number==20?"Transport away":"Perimeter held")+" • "+J.progress+" / "+J.hold);
     if(J.progress>=J.hold){
      Op.triggered=true;
      Score(Squad.Where(u=>u.Ready&&Aboard(u)).OrderByDescending(u=>u.stats["Command"]).First(),"Perimeter secure");
     }
    }
    if(Op.number==20&&s.round<=J.hold&&s.round%2==1){
     Spawn(J.wave,(J.wave=="Spider"?"Star Spider":J.wave)+" wave "+s.round,0);
     Spawn(Op.number==20?"Raptor":J.wave,"Flank "+s.round,1);
     Spawn("Raptor","Hunter "+s.round,2);
     if(s.round==3)Spawn("Marksman","Rearguard "+s.round,0);
     Spawn("Canine","Tracker "+s.round,1);
    }
   }
   if(s.round>=J.limit){J.timeout=true;Log("Deadline • lift departs");Resolve(false);return;}
   if(Op.number<20){
    SendWave(J.patrol,"Patrol",1);
    SendWave(J.response,"Alarm",2);
    SendWave(J.distress,"SOS",0);
   }
   if(s.round>=7)Log("Mentor • "+(J.limit-s.round)+" rounds left. Anyone outside EVAC stays behind.");
  }
  void SendWave(Wave w,string name,int offset){
   if(!w.Pending||w.round<=0||w.round>J.limit)return;
   if(s.round+2==w.round)Log("Mentor • "+name+" wave at R"+w.round);
   if(s.round+1!=w.round)return;
   w.sent=true;
   if(J.kind=="Eliminate"&&!BossStage)Op.triggered=false;
   var party=WaveParty();
   alerts.Enqueue(new[]{(name=="Patrol"?"SCHEDULED PATROL":name=="SOS"?"DISTRESS RESPONSE":"ALARM RESPONSE")+"    /    R"+w.round,party.Length+" additional "+J.faction+" contacts detected"});
   Log(name+" • "+party.Length+" reinforcements arriving R"+w.round);
   for(int i=0;i<party.Length;i++){
    string r=party[i];
    Spawn(r,ContactName(r)+" "+name+" "+w.round+"-"+(i+1),(offset+i)%m.entries.Length);
   }
   UpdateSight();
  }
  public void Refill(){
   foreach(var u in Squad.Where(v=>v.Ready)){if(u.Gun.id!="grenadier")u.Gun.rounds=kit.weapons[u.Gun.id].capacity;u.kit.gel++;}
   Op.allowance-=3;Op.lp-=3;Op.spend+=3;J.supply=true;Log("Resupply pod • weapons filled and gel delivered");
  }
 }
}
