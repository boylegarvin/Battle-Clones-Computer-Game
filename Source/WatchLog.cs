using System;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  public string MentorNote(Line l,bool rank){
   var name=Name(l);
   string[] ranks={"I kept your first range card, {0}. You should see it beside this one.","Promotion confirmed, {0}. Take the next briefing.","Good news, {0}. You are now qualified to sign your own write-up.","The next stripe is heavier than it looks, {0}.","Everyone in the mess stood up for you, {0}. Even the cook.","{0}, the new insignia is already printed. Your locker code is unchanged."};
   string[] births={"Your bunk is made, {0}. Take a minute before you go in.","{0}, report to the armoury. Your team has held your place.","Morning, {0}. Your predecessor left you a rifle and some very firm opinions about cover.","You have dreamed this room before, {0}. This time try the other door.","Welcome aboard, {0}. We saved you the window seat.","{0}, motor calibration is complete. Ignore the phantom bruises."};
   return string.Format((rank?ranks:births)[Op.voice],name);
  }
  string FieldReport(Unit casualty,Unit survivor,bool win){
   if(casualty!=null)return string.Format(new[]{"I will keep {0} on tonight’s roll. We can change it in the morning.","Record the last position of {0}. Keep that channel clear.","I had a joke about paperwork. Then I saw the name. Rest easy, {0}.","There is a gap in the signal where {0} used to be.","We still have the recording of {0} singing in the galley. I saved a copy.","{0} failed to return. I have retained the entire body record."}[Op.voice],casualty.name);
   if(!win||survivor==null)return spec.retreat[Op.voice];
   if(Squad.Any(u=>u.hp*3<u.max))return string.Format(new[]{"Straight to medical, {0}. I can wait.","{0}, your next order is bed rest.","{0}, I checked. Your warranty does cover this.","The body asks for quiet, {0}.","There’s a warm blanket in medical for you, {0}.","{0}, your vitals require immediate attention."}[Op.voice],Squad.OrderBy(u=>u.hp*1.0/u.max).First().name);
   return string.Format(new[]{"Well done, {0}. I saw you check the lift twice.","{0}, keep the helmet footage. We will train on it.","{0}, everyone came home. I owe the quartermaster a drink.","{0}, tonight the ship has all its voices.","You did it, {0}. I put the good coffee on.","{0}, all assigned personnel accounted for. Recording success number {1}."}[Op.voice],survivor.name,T.won+1);
  }
  public int Incident{get{return !Field||Op.paid||Op.screen!="bay"||T.lastIncident==Op.number?-1:Array.IndexOf(new[]{5,10,15,19},Op.number);}}
  public bool Respond(bool care){
   if(Incident<0)return false;
   T.lastIncident=Op.number;
   if(care)foreach(var a in T.seats.Where(a=>!a.lost)){a.line.stress=Math.Max(0,a.line.stress-1);a.hp=Math.Min(Maximum(a.line),a.hp+2);}
   else Op.lp+=4;
   T.ledger.Add("Watch "+Op.number+" • "+(care?"Crew rest, 2 HP and −1 Stress":"Fabrication +4 LP"));return true;
  }
 }
#if !MODEL
 public partial class Table {
  void IncidentView(){
   int i=game.Incident;
   string[] titles={"The spare shift","A quiet frequency","Borrowed power","The last evening"};
   string[] lines={"The decant crew finished early. They can run the fabricator through the night or cover the next watch so the squad can sleep.","A packet of letters has arrived from home. The same aerial guides our salvage drones. We have one pass before the relay sets.","The infirmary has asked for a full cycle on the regeneration beds. Engineering wants the same power to recover armour from the scrap bin.","The crew wants one last meal together before the final push. There is also a crate of damaged weapons waiting to be stripped."};
   Box(0,0,W,H,"D0070D13");double x=W/2-330,y=H/2-175;
   Box(x,y,660,350,panel,line);Box(x,y,660,4,amber);
   Txt("BETWEEN DROPS    /    "+O.ship.ToUpperInvariant(),x+30,y+24,15,mint,"mono");
   Txt(titles[i],x+30,y+62,31,white,"title");Txt(lines[i],x+30,y+122,19,white,"normal",595,false,true);
   Txt("Crew care restores 2 HP and clears 1 Stress for every living clone.",x+30,y+225,16,soft);
   Button(x+30,y+272,242,46,"CREW CARE",()=>Decision(true),true);
   Button(x+285,y+272,220,46,"SALVAGE   /   +4 LP",()=>Decision(false));
   Button(x+515,y+272,112,46,"LATER",Cancel);
  }
  void Decision(bool care){if(game.Respond(care)){Cancel();Save("auto");}}
  void Muster(){
   Txt("FINAL ROLL    /    "+O.ship.ToUpperInvariant(),34,95,23,amber,"title");
   for(int i=0;i<6;i++){
    var a=T.seats[i];var l=a.line;double y=150+80*i;Box(32,y,W-64,72,panel);
    Portrait(new Unit{line=l,role=l.role},40,y+5,62,60);Txt(Game.Name(l),118,y+10,18,a.lost?red:mint);
    Txt(l.drops+" drops   /   "+l.wins+" wins   /   "+l.kills+" kills",118,y+39,15,soft);
    string text=a.lost?"An empty hook in the armoury. The last message still plays. “"+l.whisper+"”":l.drops==0?"The only uniform in the locker still has its factory creases.":l.iteration>1?"On the way out, signs the book "+l.iteration+" times, once for every body that carried the name.":l.stress>Game.Limit(l)?"Gives the rifle back. Keeps the earplugs. The corridor is very quiet.":l.role=="Tech"?"Leaves a folded wiring diagram under the next technician’s pillow.":l.role=="Medic"?"Checks the departing crew for a final time, then lets someone else carry the bag.":l.role=="Heavy"?"The loader’s harness goes back to stores. The dents tell the whole story.":l.role=="Sniper"?"Waits until the last light on the flight deck goes out before leaving the observation port.":i==0?"Writes the names from the first drop inside the helmet before handing it in.":"Takes the long way back through the hangar to count the boots still lined up by the ramp.";
    Txt(text,425,y+14,17,white,"normal",W-490,false,true);
   }
   Button(32,H-84,235,48,"TOUR RESULTS",()=>O.screen="ending",true);
  }
 }
#endif
}
