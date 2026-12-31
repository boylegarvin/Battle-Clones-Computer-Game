using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public class WatchRules {
  public int spares,production,projectCost;
  public int[] milestones,wave;
  public int[][] relay,contacts;
  public string[] voice,newFirst,newLast,donors,tokens,whispers;
 }
 public class Seat {
  public List<string> implants=new List<string>();
  public Line line;
  public int hp,losses,shock,broken;
  public bool lost,ended,trauma,frozen,panic;
  public string note="Cleared for duty";
 }
 public class Record {
  public string body,name,role,status,token,whisper,donor,lineId;
  public int site=-1,stabilized;
  public int kills,hp,stress,level,xp,objectives;
 }
 public class Entry {
  public int number,spent,earned,balance,hostiles,grenades,grenadeCost;
  public string title,result,story,assessment,highlight,faction;
  public int firstSite=-1,finalSite=-1,kills,caches;
  public bool recovered,data;
  public List<Record> crew=new List<Record>();
  public List<string> log=new List<string>();
 }
 public class Tour {
  public int research;
  public int labSpent;
  public bool patrol,opener;
  public string ending="";
  public List<Job> route=new List<Job>();
  public Dictionary<string,string> firstContact=new Dictionary<string,string>();
  public Dictionary<string,int[]> archive=new Dictionary<string,int[]>();
  public int[] calendar=Enumerable.Repeat(-1,21).ToArray();
  public List<DecisionLog> decisions=new List<DecisionLog>();
  public List<Seat> retired=new List<Seat>();
  public int decants;
  public string dispatch="";
  public int spare,won,failed,newLines;
  public Seat[] seats=new Seat[6];
  public bool ordnance,winch;
  public List<Entry> journal=new List<Entry>();
  public List<string> ledger=new List<string>();
 }
 public partial class Game {
  public WatchRules rules;
  public Tour T{get{return s.tour;}}
  public bool ReturnDrop{get{return Op!=null&&!Campaign&&(Op.signal||Op.number>1);}}
  public string Assignment{get{return Field?J.title:ReturnDrop?"Dead Air":"Colony Dust";}}
  public static string Name(Line v){return v.first+"-"+v.iteration+" "+v.last;}
  public static int Limit(Line l){return l.stats[2]+(l.feats.Contains("Veteran of War")?2:0)-l.decay;}
  public bool Treat(int i){
   if(Op==null||T==null||Op.screen!="kit"||Op.locked||Op.paid||T.ending!=""||Op.lp<1||i<0||i>=T.seats.Length)return false;
   var seat=T.seats[i];int max=Maximum(seat.line);
   if(seat.lost||seat.ended||seat.hp<=0||seat.hp>=max)return false;
   seat.hp=max;Op.lp--;T.labSpent++;
   T.ledger.Add(Name(seat.line)+" • medbay to full HP • −1 LP • "+Op.lp+" left");return true;
  }
  public int Maximum(Line l){return kit.roles[l.role].hp+2*(l.level-1)+(l.feats.Contains("Tough as Nails")?4:0);}
  public int ReadyCount{get{return T.seats.Count(p=>!p.lost);}}
  public bool Stranded{get{return ReadyCount+T.spare<4;}}
  public bool CanRocket{get{return Field?(Online(Ordnance)||J.tank>=0):(!ReturnDrop||T.ordnance);}}
  public static V Copy<V>(V v){return Files.Json.Deserialize<V>(Files.Json.Serialize(v));}
  public void UpgradeRecord(){
   bool old=s.version<4;
   AttachTour(true);
   if(Field)UpgradeSupply();
   if(old&&Op.screen=="drop"&&!Prepare())throw new System.IO.InvalidDataException("Legacy manifest cannot deploy");
   if(old&&Op.screen=="vault"){
    // The old map has three guards. Preserve all clone bodies, kit and rolls.
    s.units.RemoveAll(u=>u.enemy);
    for(int i=0;i<vault.hostiles.Length;i+=2)
     Create("Raptor "+(i/2+1),"Raptor",b.P(vault.hostiles[i],vault.hostiles[i+1]),null);
    b.Index(s);
   }
   s.version=4;
  }
  public void AttachTour(bool imported=false){
   if(T!=null)return;
   s.version=4;s.tour=new Tour{spare=rules.spares};
   var random=new Random(s.seed^7855);
   for(int i=0;i<6;i++){
    var l=Copy(spec.roster[i]);
    if(!imported&&i>=4){
     int k=random.Next(6)+6*(i-4);
     l.first=rules.newFirst[k];l.last=rules.newLast[k];l.donor=rules.donors[k%6];l.token=rules.tokens[k%6];l.whisper=rules.whispers[k%6];
     l.id="reserve-"+i;
    }
    T.seats[i]=new Seat{line=l,hp=Maximum(l)};
   }
   T.ledger.Add("Commissioned • "+Op.ship+" • "+T.spare+" spares • "+Op.lp+" LP");
   if(Op.paid)Settle();
  }
  public void Recommend(){
   Op.asset=Field&&J.issued?"APC":"";
   Op.frames=new int[6];Op.incendiary=new bool[6];Op.grenadier=new bool[6];Op.chosen=new bool[6];Op.extra=new int[6];Op.alt=new bool[6];Op.special=new string[6];Op.auto=new bool[6];Op.wraith=new bool[6];Op.sentries=new bool[6];Op.shells=new bool[6];
   foreach(int i in Enumerable.Range(0,6).Where(i=>!T.seats[i].lost)
     .OrderByDescending(i=>T.seats[i].line.role=="Tech"||T.seats[i].line.role=="Medic")
     .ThenByDescending(i=>(double)T.seats[i].hp/Maximum(T.seats[i].line)).ThenBy(i=>T.seats[i].line.stress).Take(4))Op.chosen[i]=true;
   if(Field&&J.tank>=0)ArmourIssue();
  }
  public bool Research(){
   if(Field)return false;
   if(!ReturnDrop&&!Field||Op.locked||Op.paid||T.ordnance||Op.lp<rules.projectCost)return false;
   Op.lp-=rules.projectCost;T.ordnance=true;
   T.ledger.Add("Specialist ordnance  −"+rules.projectCost+" LP • balance "+Op.lp);return true;
  }
  public void Settle(){
   if(T==null||!Op.paid||T.journal.Count!=Op.number-1)return;
   bool win=s.phase=="won";
   if(Field){
    Op.grenadeCost=Math.Min(Op.lp,Op.grenades/3);
    Op.lp-=Op.grenadeCost;Op.spend+=Op.grenadeCost;
    Log("Grenades expended • "+Op.grenades+" • replenishment −"+Op.grenadeCost+" LP");
    if(win){
     foreach(var v in Squad.Where(t=>Op.salvagers.Contains(t.id)))Score(v,"Salvage");
     if(Op.delivered)Score(Squad.First(t=>t.id==Op.courier),"Research data delivered");
    }
   }
   var entry=new Entry{number=Op.number,grenades=Op.grenades,grenadeCost=Op.grenadeCost,title=Assignment,result=Op.result,earned=Op.earned,spent=Op.spend,balance=Op.lp,
    story=Op.story,assessment=Op.assessment,recovered=Op.returned,hostiles=Op.remaining};
   if(Field){
    entry.data=Op.delivered;entry.faction=J.faction;entry.firstSite=BossStage?T.route[Op.number-1].site:J.site;
    entry.finalSite=J.site;entry.kills=Op.defeated;
    entry.caches=(Op.cache?1:0)+(win&&Op.firstReward>0?1:0);
   }
   if(win)T.won++;else T.failed++;
   if(!Field&&!ReturnDrop&&Op.earned>0)T.winch=true;
   foreach(var seat in T.seats){
    var l=seat.line;
    var u=Squad.FirstOrDefault(z=>z.line.id==l.id);
    if(u==null){
     if(seat.lost)continue;
     int old=seat.hp,stress=l.stress;
     seat.hp=Maximum(l);l.stress=Math.Max(0,l.stress-1);
     seat.shock=seat.broken=0;seat.panic=seat.frozen=seat.trauma=false;
     seat.note="Rested • +"+(seat.hp-old)+" HP • −"+(stress-l.stress)+" stress";
     continue;
    }
    bool back=Op.evac.Contains(u.id)&&!u.dead;
    // The seat retains the pre-drop line through both maps. Settlement runs once.
    if(Field&&back&&l.stress>0&&u.line.stress==l.stress){
     u.stressRoll=Die();
     if(u.stressRoll>=4)u.line.stress--;
     Log(u.name+" • Stress recovery ["+u.stressRoll+"] "+(u.stressRoll>=4?"−1 Stress":"no change")+" • "+u.line.stress+" remaining");
    }
    int rescues=u.line.stabilized-l.stabilized;
    seat.line=l=Copy(u.line);
    seat.lost=!back;seat.hp=back?Math.Max(1,Math.Min(Maximum(l),u.hp)):0;
    if(!back){seat.losses++;seat.implants.Clear();}
    int before=l.XP;
    l.drops++;l.kills+=u.kills;l.objectives+=u.objectives;
    if(win&&back)l.wins++;
    u.xpEarned=l.XP-before;
    entry.crew.Add(new Record{site=u.lostAt>=0?u.lostAt:entry.finalSite,stabilized=rescues,lineId=l.id,body=u.id,name=u.name,role=u.role,kills=u.kills,xp=u.xpEarned,objectives=u.objectives,hp=u.hp,status=StatusOf(u),stress=l.stress,level=l.level,donor=l.donor,token=l.token,whisper=l.whisper});
    if(Campaign)Log(u.name+" • +"+u.xpEarned+" XP • "+l.XP+" total • "+u.objectives+" objectives");
    seat.trauma=u.trauma;seat.panic=u.panic;seat.shock=u.shock;seat.broken=u.broken;seat.frozen=u.frozen;
    seat.note=StatusOf(u)+" • "+Assignment+" • "+u.kills+" kills"+(Campaign?" • +"+u.xpEarned+" XP":"");
    if(u.stressRoll>=4)seat.note="−1 Stress • "+seat.note;
    if(l.level==2&&Milestone(l)){l.level++;l.promotedOn=l.drops;if(back)seat.hp+=2;seat.note+=" • Level 3";}
   }
   if(Campaign){
    T.ending=Outcome(Op.number,T.won,T.failed,win,Stranded);
    entry.highlight=MilestoneNote(entry);if(entry.highlight!="")Log(entry.highlight);
   }
   entry.log=new List<string>(s.events);T.journal.Add(entry);
   T.ledger.Add("#"+Op.number+"  "+Assignment+"  −"+Op.spend+" LP  +"+Op.earned+" LP • balance "+Op.lp);
  }
  public bool Dock(){
   if(T==null||!Op.paid||T.journal.Count!=Op.number)return false;
   if(Campaign&&T.ending!=""){Op.screen="ending";return true;}
   var old=Op;var state=s;var tour=T;
   m=yard;b=new Board(yard);Start(state.seed,0);
   s.rng=state.rng;s.version=4;s.tour=tour;
   s.op=new Operation{ship=old.ship,voice=old.voice,lp=old.lp,number=old.number+1,screen="bay"};
   if(!Stranded){Op.lp+=rules.production;T.ledger.Add("Fabrication  +"+rules.production+" LP • balance "+Op.lp);}
   if(Campaign){Assign();T.dispatch=T.journal.Last().highlight;}Recommend();return true;
  }
  // Stable per body. Reopening an earlier snapshot or changing decant order
  // cannot change the result for a particular line and designator.
  int BodyRoll(int slot,Line l){
   int seed=s.seed;
   unchecked{foreach(char ch in l.id)seed=seed*31+ch;seed=seed*101+slot*13+l.iteration;}
   return new Random(seed).Next(1,7);
  }
  public static bool Decays(int roll,int number){return roll<number;}
  public bool Replace(int i){
   var a=T.seats[i];
   if(!a.lost||T.spare==0||Op.locked||Op.paid||Op.screen!="bay")return false;
   var l=a.line;T.spare--;T.decants++;
   if(a.ended){
    T.retired.Add(a);
    int k=(T.newLines++ + 12)%rules.newFirst.Length;
    var fresh=Copy(spec.roster.First(q=>q.role==l.role));fresh.id="new-"+T.newLines;
    fresh.first=rules.newFirst[k];fresh.last=rules.newLast[k];fresh.donor=rules.donors[k%6];
    fresh.token=rules.tokens[k%6];fresh.whisper=rules.whispers[k%6];
    T.seats[i]=a=new Seat{line=fresh,hp=Maximum(fresh),note="New line • fresh body"};
   }else{
    l.iteration++;int roll=BodyRoll(i,l);bool less=Decays(roll,l.iteration);if(less)l.decay++;
    a.ended=Limit(l)<=0;a.lost=a.ended;a.hp=a.ended?0:Maximum(l);
    a.panic=false;a.frozen=false;a.shock=a.broken=0;
    a.note="Decant ["+roll+"] vs "+l.iteration+(less?" • decay −1":" • stable")+(a.ended?" • line ended":"");
   }
   if(Campaign&&Stranded)T.ending="Crew depleted";
   if(Campaign&&!a.ended)T.dispatch=MentorNote(a.line,false);
   T.ledger.Add(Name(a.line)+" • "+a.note+" • "+T.spare+" spares");return true;
  }
  public bool Threshold(Line l){return l.level<4&&(Campaign?l.XP>=l.level*4:l.wins>=rules.milestones[l.level-1]);}
  public bool Milestone(Line l){return l.drops>l.promotedOn&&Threshold(l);}
  public bool Eligible(Seat a){
   int level=a.line.level;
   return !a.lost&&(level==1||level==3)&&Milestone(a.line);
  }
  public List<string> Options(Line l){
   var list=new List<string>{"Quick Reflexes","Tough as Nails","Rapid Reload","Unshakable Will"};
   if(l.stats[2]>=3)list.Add("Veteran of War");
   if(l.role=="Sniper")list.Add("Follow Through");
   if(l.role=="Assault")list.Add("Burst Mastery");
   if(l.role=="Tech")list.Add("Tech Savvy");
   if(l.role=="Medic")list.Add("Field Medic");
   if(Campaign){
    if(l.stats[1]>=3){list.Add("Stealth Specialist");list.Add("Enhanced Detection");}
    if(l.stats[1]>=4||l.role=="Sniper")list.Add("Stealth Master");
    if(l.stats[1]>=2)list.Add("Alertness");
   }
   return list.Except(l.feats).ToList();
  }
  public bool Promote(int slot,int die,string feat){
   var a=T.seats[slot];var l=a.line;
   if(Op.screen!="bay"||!Eligible(a)||die<0||die>2||l.improved.Contains(die)||!Options(l).Contains(feat))return false;
   int before=Maximum(l);l.level++;l.feats.Add(feat);l.stats[die]++;l.improved.Add(die);
   l.promotedOn=l.drops;
   a.hp+=Maximum(l)-before;a.note="Level "+l.level+" • "+feat;
   if(Campaign)T.dispatch=MentorNote(l,true);
   T.ledger.Add(Name(l)+" • "+a.note);return true;
  }
  public void FitCrew(int i,Unit u){
   if(T==null)return;
   var a=T.seats[i];u.hp=a.hp;u.max=Maximum(u.line);
   u.trauma=a.trauma;u.shock=a.shock;u.broken=a.broken;u.panic=a.panic;u.frozen=a.frozen;
   u.reroll=Role(u).reroll*u.line.level;
  }
  public int Relay(int i){return PointAt(rules.relay[i]);}
  public int NearRelay(Unit u){
   for(int i=0;i<2;i++)if(!Op.offline[i]&&b.D(u.pos,Relay(i))<=1&&b.Sight(u.pos,Relay(i))>=0)return i;
   return -1;
  }
  public void SignalWave(bool pack){
   if(!ReturnDrop||pack==s.packFirst)return;
   for(int i=0;i<2;i++)if(s.round==rules.wave[i]&&!Op.wave[i]&&!Op.offline[i]){
    Op.wave[i]=true;Spawn("Raptor","Raptor "+(rules.contacts.Length-3+i),i);
   }
  }
  public void SignalReport(bool win,bool wipe){
   Op.assessment=win?"Both relays are dark. The recorder is in isolation. Good work.":wipe?spec.wipe[Op.voice]:"Signal containment failed. The recorder and crew have been accounted for separately.";
   if(!wipe&&Squad.All(z=>Op.evac.Contains(z.id)&&!z.rescued))
    Op.story=win?Squad.First().name+" asks Mentor to play the recording once. In the galley, a voice from the yard is already answering a question nobody has asked yet.":"The order to withdraw plays again over the mess speakers. Mentor pulls the plug. The order plays once more.";
  }
 }
}
