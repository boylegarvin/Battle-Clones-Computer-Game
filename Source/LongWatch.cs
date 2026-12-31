using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;

namespace BattleClones {
 public class ShipOrder {
  public string label,after;
  public int lp,body,heal,rest,study,kit;
  public ShipOrder(string[] row,int pos){
   label=row[pos];after=row[pos+2];
   foreach(string item in row[pos+1].Split(',')){
    string key=new string(item.TakeWhile(char.IsLetter).ToArray());
    int n=int.Parse(item.Substring(key.Length));
    switch(key){
     case "lp":lp=n;break;
     case "body":body=n;break;
     case "heal":heal=n;break;
     case "rest":rest=n;break;
     case "study":study=n;break;
     case "kit":kit=n;break;
     default:throw new InvalidDataException(item);
    }
   }
  }
  public string Terms{
   get{
    var r=new List<string>();
    if(lp!=0)r.Add(lp.ToString("+0;−0")+" LP");
    if(body!=0)r.Add(body.ToString("+0;−0")+" spare body");
    if(study!=0)r.Add(study+"% chance of next project");
    if(kit!=0)r.Add("Up to "+kit+" LP off kit this drop");
    return string.Join("   /   ",r);
   }
  }
 }
 public class IncidentCard {
  public string dept,title,scene;
  public ShipOrder[] choices;
  public IncidentCard(string[] row){
   if(row.Length!=9)throw new InvalidDataException(row[0]);
   dept=row[0];title=row[1];scene=row[2];
   choices=new[]{new ShipOrder(row,3),new ShipOrder(row,6)};
  }
 }
 public class DecisionLog {
  public int number,card,paid;
  public string scene,order,effects,after;
 }
 public partial class Game {
  static IEnumerable<string[]> ReadDeck(string name){
   var path=Path.Combine(Files.Root,"Content",name);
   if(!File.Exists(path))path=Path.Combine("Content",name);
   return File.ReadLines(path).Where(t=>t!=""&&!t.StartsWith("#")).Select(t=>t.Split('|'));
  }
  public static readonly IncidentCard[] Deck=ReadDeck("watch-events.txt").Select(r=>new IncidentCard(r)).ToArray();
  public void PlanWatch(){
   // This deck and the lab rolls cannot consume combat or route randomness.
   var rand=new Random(s.seed^0x55071);
   var ids=Enumerable.Range(0,Deck.Length).OrderBy(x=>rand.Next())
    .GroupBy(x=>Deck[x].dept).Select(group=>group.First()).ToArray();
   var times=new List<int>{rand.Next(2,4),5,rand.Next(7,9),10,15,19};
   int extra=rand.Next(3);
   if(extra>=1)times.Add(rand.Next(12,14));
   if(extra==2)times.Add(17);
   int n=0;
   foreach(int t in times)T.calendar[t]=ids[n++];
  }
  int Scheduled{
   get{return !Campaign||!Field||Op.number<1||Op.number>=20||T.ending!=""||
    T.decisions.Any(v=>v.number==Op.number)?-1:T.calendar[Op.number];}
  }
  public int Incident{get{return Op.paid||Op.locked||Op.screen!="bay"?-1:Scheduled;}}
  public string SceneText(int id){
   var crew=T.seats.Where(a=>!a.lost).ToArray();
   return string.Format(Deck[id].scene,crew.Length==0?"The duty officer":Name(crew[(id+Op.number)%crew.Length].line));
  }
  public string Refusal(ShipOrder o){
   if(Op.lp+o.lp<0)return "Insufficient LP";
   if(o.body<0&&ReadyCount+T.spare+o.body<4)return "Last deployable reserve";
   if(T.spare+o.body<0)return "No spare body";
   if(o.study>0&&T.research>=Projects.Length)return "Research complete";
   return "";
  }
  public int Restored(Seat seat,ShipOrder order){
   return seat.lost?0:Math.Min(order.heal,Math.Max(0,Maximum(seat.line)-seat.hp));
  }
  public int Relieved(Seat seat,ShipOrder order){
   return seat.lost?0:Math.Min(order.rest,seat.line.stress);
  }
  public string Recovery(ShipOrder o){
   int hp=T.seats.Sum(a=>Restored(a,o)),stress=T.seats.Sum(a=>Relieved(a,o));
   if(o.heal==0&&o.rest==0)return "";
   if(hp+stress==0)return "No recovery needed";
   return "Crew total   "+(hp>0?"+"+hp+" HP   ":"")+(stress>0?"−"+stress+" Stress":"");
  }
  public string PreviewOrder(ShipOrder o){
   return string.Join("   /   ",new[]{o.Terms,Recovery(o)}.Where(k=>k!=""));
  }
  public void PassIncident(){
   int id=Scheduled;if(id<0)return;
   T.decisions.Add(new DecisionLog{number=Op.number,card=id,scene=SceneText(id),order="No intervention",effects="No change",after="The drop takes priority. The file closes without orders."});
  }
  public bool Respond(int choice){
   int id=Incident;if(id<0||choice<0||choice>1)return false;
   var card=Deck[id];var o=card.choices[choice];
   if(Refusal(o)!="")return false;
   var log=new DecisionLog{number=Op.number,card=id,scene=SceneText(id),order=o.label,paid=Math.Max(0,-o.lp),after=o.after};
   var report=new List<string>();
   Op.lp+=o.lp;T.spare+=o.body;Op.kitCredit=o.kit;
   if(o.lp!=0)report.Add(o.lp.ToString("+0;−0")+" LP");
   if(o.body!=0)report.Add(o.body.ToString("+0;−0")+" spare");
   if(o.kit!=0)report.Add(o.kit+" LP kit credit • drop "+Op.number);
   int hp=0,stress=0;
   foreach(var seat in T.seats.Where(a=>!a.lost)){
    int restore=Restored(seat,o),calm=Relieved(seat,o);
    seat.hp+=restore;hp+=restore;seat.line.stress-=calm;stress+=calm;
   }
   if(hp>0)report.Add("+"+hp+" HP total");
   if(stress>0)report.Add("−"+stress+" Stress total");
   if(o.rest+o.heal>0&&hp+stress==0)report.Add("Crew already rested");
   if(o.study>0){
    int roll=new Random(s.seed^(id*57013)^Op.number^0x55D).Next(1,101);
    string result="Rolled "+roll+" vs "+o.study+"% • ";
    if(roll<=o.study){
     result+=Projects[T.research++];if(T.research==Projects.Length)J.data=-1;
     log.after+=" "+spec.mentors[Op.voice]+" • “"+Voice("research")+"”";
    }else result+="No breakthrough";
    report.Add(result);
   }
   log.effects=string.Join("   /   ",report);T.decisions.Add(log);
   T.dispatch=log.after;
   T.ledger.Add(card.title+" • "+log.effects);
   return true;
  }
 }
}
