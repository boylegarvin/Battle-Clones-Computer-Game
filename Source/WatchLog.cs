using System;
using System.Linq;
namespace BattleClones {
 public partial class Game {
  public string MentorNote(Line l,bool rank){
   var name=Name(l);
   if(rank&&l.level==4)return Voice("stripe",name);
   if(!rank&&l.iteration>2)return Voice("again",name);
   string[] ranks={"I kept your first range card, {0}. You should see it beside this one.","Promotion confirmed, {0}. Take the next briefing.","Good news, {0}. You are now qualified to sign your own write-up.","The next stripe is heavier than it looks, {0}.","Everyone in the mess stood up for you, {0}. Even the cook.","{0}, the new insignia is already printed. Your locker code is unchanged."};
   string[] births={"Your bunk is made, {0}. Take a minute before you go in.","{0}, report to the armoury. Your team has held your place.","Morning, {0}. Your predecessor left you a rifle and some very firm opinions about cover.","You have dreamed this room before, {0}. This time try the other door.","Welcome aboard, {0}. We saved you the window seat.","{0}, motor calibration is complete. Ignore the phantom bruises."};
   return string.Format((rank?ranks:births)[Op.voice],name);
  }
  string FieldReport(Unit casualty,Unit survivor,bool win){
   if(Op.result=="Squad lost")return Voice("wipe");
   if(win&&Squad.Count(z=>!Op.evac.Contains(z.id))>1)return Voice("costly");
   if(casualty!=null)return string.Format(new[]{"I will keep {0} on tonight’s roll. We can change it in the morning.","Record the last position of {0}. Keep that channel clear.","I had a joke about paperwork. Then I saw the name. Rest easy, {0}.","There is a gap in the signal where {0} used to be.","We still have the recording of {0} singing in the galley. I saved a copy.","{0} failed to return. I have retained the entire body record."}[Op.voice],casualty.name);
   if(!win&&Op.number%2==0)return Voice("withdraw");
   if(!win||survivor==null)return spec.retreat[Op.voice];
   if(Squad.Any(u=>u.hp*3<u.max))return string.Format(new[]{"Straight to medical, {0}. I can wait.","{0}, your next order is bed rest.","{0}, I checked. Your warranty does cover this.","The body asks for quiet, {0}.","There’s a warm blanket in medical for you, {0}.","{0}, your vitals require immediate attention."}[Op.voice],Squad.OrderBy(u=>u.hp*1.0/u.max).First().name);
   if(Op.number%2==0)return Voice("success");
   return string.Format(new[]{"Well done, {0}. I saw you check the lift twice.","{0}, keep the helmet footage. We will train on it.","{0}, everyone came home. I owe the quartermaster a drink.","{0}, tonight the ship has all its voices.","You did it, {0}. I put the good coffee on.","{0}, all assigned personnel accounted for. Recording success number {1}."}[Op.voice],survivor.name,T.won+1);
  }
 }
}
