using System;
using System.Linq;
using System.Collections.Generic;

namespace BattleClones {
 public partial class Game {
  public static readonly Dictionary<string,string[]> Dialogue=ReadDeck("mentor.txt").ToDictionary(r=>r[0],r=>r.Skip(1).ToArray());
  public string Voice(string cue,params object[] args){return string.Format(Dialogue[cue][Op.voice],args);}
  public static bool Fallen(Record r){return r.status=="KIA"||r.status=="Left behind";}
  public IEnumerable<Seat> Lines{get{return T.seats.Concat(T.retired);}}
  public int LostBodies{get{return T.journal.Sum(e=>e.crew.Count(Fallen));}}
  public int Originals{get{return T.seats.Count(a=>!a.lost&&!a.line.id.StartsWith("new-"));}}
  public int Bonuses{get{return T.journal.Sum(e=>e.caches+(e.data?1:0));}}
  public int Expenses{get{return T.journal.Sum(e=>e.spent)+T.labSpent+T.decisions.Sum(v=>v.paid);}}
  public int Rating{get{return T.won*5+2*Bonuses+Originals-LostBodies;}}
  public string Grade{get{return Rating>=120?"Distinguished":Rating>=100?"Exemplary":Rating>=80?"Meritorious":Rating>=60?"Satisfactory":"Under review";}}
  public Entry Earlier(int site){
   return T.journal.LastOrDefault(e=>e.number<Op.number&&(e.firstSite==site||e.finalSite==site));
  }
  public string BriefVoice(){
   if(Op.number==20)return Voice("final");
   if(BossStage)return Voice("boss");
   if(J.heavy!=null)return Voice("heavy",ContactName(J.heavy));
   if(J.enemies.Contains("Vitarch"))return Voice("vitarch");
   if(T.spare<4)return Voice("low");
   var past=Earlier(J.site);
   if(past!=null){
    var loss=past.crew.FirstOrDefault(v=>v.site==J.site&&Fallen(v));
    return loss!=null?Voice("mourning",loss.name):Voice("return");
   }
   if(T.seats.Count(a=>!a.lost&&a.line.stress>=Limit(a.line))>=2)return Voice("strain");
   if(Op.number>=17)return Voice("late");
   if(front.darkSites.Contains(J.site))return Voice("night");
   return Voice(J.landing.ToLowerInvariant());
  }
  public string IntelMemory(){
   var past=Earlier(J.site);
   if(past!=null){
    var lost=past.crew.FirstOrDefault(v=>v.site==J.site&&Fallen(v));
    return "Drop "+past.number+"   /   "+maps[J.site].name+"   /   "+(lost!=null?Voice("mourning",lost.name):past.result+". "+Voice("return"));
   }
   var prior=J.enemies.Reverse().FirstOrDefault(k=>T.firstContact.ContainsKey(k)&&kit.roles[k].size>1);
   if(prior!=null)return Voice("repeat",ContactName(prior),T.firstContact[prior].Substring(1,2));
   return "";
  }
  string MilestoneNote(Entry entry){
   var ten=Squad.FirstOrDefault(z=>z.line.drops==9&&Op.evac.Contains(z.id));
   if(ten!=null)return Voice("ten",ten.name);
   if(entry.crew.Any(Fallen))return "";
   var promoted=T.seats.FirstOrDefault(a=>a.line.level==3&&a.line.promotedOn==a.line.drops&&
    entry.crew.Any(r=>r.lineId==a.line.id&&r.level==2));
   if(promoted!=null)return Voice("stripe",Name(promoted.line));
   var first=Squad.FirstOrDefault(z=>z.kills>0&&z.line.kills==0);
   if(first!=null)return Voice("kill",first.name);
   if(Op.discoveriesMade>0)return Voice(Op.discoveriesMade==2?"double":"research");
   if(T.spare<4)return Voice("low");
   return "";
  }
  string HomeStory(Unit first){
   if(Op.number==20)return "Six cabin lights dwindle into the dark. The last transport sends a picture of a sleeping child. Mentor saves it beside the casualty list.";
   var veteran=Squad.FirstOrDefault(v=>v.line.drops==9);
   if(veteran!=null)return "The mess lights go out. Ten candles come through the hatch on a dented tray. "+veteran.name+" blows out one for each deployment. Someone pockets the stubs.";
   var back=Squad.FirstOrDefault(z=>z.line.iteration>1&&T.journal.All(e=>e.crew.All(r=>r.body!=z.id)));
   if(back!=null)return back.name+" reaches for a cup with the old number on it. The crew hold their breath. A thumbnail scrapes the last digit off. Conversation resumes.";
   var previous=Earlier(J.site);
   if(previous!=null){
    var lost=previous.crew.FirstOrDefault(r=>r.site==J.site&&Fallen(r));
    if(lost!=null)return first.name+" pins a fresh print of "+m.name+" beside the old one. The inscription still reads “"+lost.name+"”. There is nothing more to add.";
   }
   var courier=Squad.FirstOrDefault(z=>Op.delivered&&z.id==Op.courier);
   if(courier!=null)return courier.name+" left a thumbprint on the data case. The lab has stamped it onto the inside cover of the new manual.";
   var remembered=T.decisions.LastOrDefault(v=>v.number==Op.number&&v.order!="No intervention");
   if(remembered!=null)return "The table is still arguing over “"+remembered.order+"”. "+first.name+" turns the duty slate over and writes the coordinates of "+m.name+" on the back.";
   switch(Op.number%4){
    case 0:return first.name+" scratches the outline of "+m.name+" into the mess table. A spoon marks the lift. Everyone remembers it a little farther away.";
    case 1:return first.name+" writes "+m.name+" on a strip of tape above the mess table. By lights out every returning clone has signed it.";
    case 2:return "On the recording from "+m.name+", a voice starts counting helmets as they pass through the hatch. "+first.name+" plays it again just to hear the last number.";
    default:return "The squad wash the dust of "+m.name+" out of their gear. "+first.name+" saves a pinch in a folded square of paper for the wall.";
   }
  }
  public string Closing(){
   var names=T.journal.SelectMany(e=>e.crew).Where(Fallen).ToArray();
   string last=names.Length==0?"The casualty page is blank. The crew sign it anyway.":"The last name entered on the wall is "+names.Last().name+". The crew leave the light above it on.";
   return (T.ending=="Tour complete"?"The last transport clears Kestrel. ":T.journal.Count==20?"Kestrel goes quiet on the command channel. ":"The recall comes before Kestrel. ")+last;
  }
  public static readonly string[] Medals={"Iron Cross","Guardian Angel","Original Equipment","Frequent Flyer","Exterminator","Tin Opener","The Long Watch"};
  public static readonly string[] Citations={"25 confirmed kills","3 successful stabilizations","Complete the patrol in your original body","Serve in five different bodies","15 Star Spider faction kills","2 Tier 2 kills","Deploy on all 20 assignments"};
  public IEnumerable<int> Honours(Seat a){
   var l=a.line;
   if(l.kills>=25)yield return 0;
   if(l.stabilized>=3)yield return 1;
   if(T.ending=="Tour complete"&&!a.lost&&l.iteration==1&&l.drops>0&&!l.id.StartsWith("new-"))yield return 2;
   if(T.journal.SelectMany(e=>e.crew).Where(v=>v.lineId==l.id).Select(v=>v.body).Distinct().Count()>=5)yield return 3;
   if(l.spiders>=15)yield return 4;
   if(l.tierKills>=2)yield return 5;
   if(l.drops==20)yield return 6;
  }
  public string Biography(Seat a){
   var l=a.line;
   var record=T.journal.Where(e=>e.crew.Any(r=>r.lineId==l.id)).ToArray();
   var best=record.OrderByDescending(e=>e.crew.First(v=>v.lineId==l.id).kills).FirstOrDefault();
   if(a.lost)return (a.ended?"The line ended. ":"This body never came home. ")+(record.Length>0?"Last deployment • "+record.Last().title+". ":"")+"“"+l.whisper+"”";
   if(l.drops==0)return "The creases in the spare uniform are still sharp. The name on the locker is in the original hand.";
   if(l.iteration>1)return l.first+" has kept every nameplate. They hang in order, each number one higher than the last. There is still a little space on the wire.";
   if(l.stabilized>0)return "In the medical ledger "+l.first+" has drawn a small star beside each successful stabilization. The last one is still smudged.";
   if(best!=null&&l.kills>0){
    int count=best.crew.First(v=>v.lineId==l.id).kills;
    return "Asked which drop stays with them, "+l.first+" names "+best.title+". The file records "+count+(count==1?" kill.":" kills.")+" The story starts with the ride back.";
   }
   return l.first+" keeps the orders from "+(best==null?"the first landing":record[0].title)+" folded in a pocket. The ink has worn away along the creases.";
  }
 }
}
