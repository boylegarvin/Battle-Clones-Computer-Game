using System;
using System.IO;
using System.Linq;
using System.Windows;
namespace BattleClones {
 public partial class Table {
  void Armoury(){
   double x=W/2-384,y=H/2-294;
   var l=T.seats[bio].line;bool heavy=l.role=="Heavy",sniper=l.role=="Sniper";
   Box(0,0,W,H,"D0071016");Box(x,y,768,588,panel,line);Box(x,y,768,4,amber);
   Txt("PRIMARY WEAPON   /   "+Game.Name(l),x+24,y+21,23,white,"title",600);
   Button(x+649,y+17,94,36,"CLOSE",Cancel);
   Txt("ISSUE PER DROP    /    "+O.lp+" LP AVAILABLE",x+24,y+61,15,mint,"mono");
   var choices=new[]{"","alt","shotgun","flamer","psycho","amr"};
   var labels=new[]{game.kit.weapons[game.kit.roles[l.role].primary].name,heavy?"Heavy beam laser":"Laser carbine","Combat shotgun","Flamer","Psycho Incendiary Auto Shotgun","Anti-materiel rifle    /    T2"};
   var detail=new[]{heavy?"16 squares • 64 rounds • 2d6 and burst":sniper?"30 squares • aimed fire • +3 per extra":"16 squares • 36 rounds • burst and grenade tube",
    heavy?"30 squares • pierces armour • misses overheat":"20 squares • silent • extra die on Aim",
    "6 squares • 8 shells • Spread pushes targets back one square",
    "6 squares • 10 fuel • ignores cover • cauterizes Star Spiders",
    "12 squares • 18 shells • incendiary burst • double at one square",
    "Aim only • 40 sq • 5 rounds • d6+2 + extras • −1 die unless Heavy"};
   for(int i=0;i<choices.Length;i++){
    if(i==1&&sniper)continue;
    int n=i;double t=y+102+(i-(sniper&&i>1?1:0))*79;
    bool selected=(O.alt[bio]?"alt":O.special[bio]??"")==choices[i];
    bool locked=i==1&&!game.Online(Game.Energy)||i==4&&!game.Online(Game.Incendiaries)||i==5&&!game.AntiIssue;
    string price=i==5?(game.FreeRifle(bio)?"ISSUED":"2 LP"):i==4||i==1&&heavy?"2 LP":i==3?"1 LP":"FREE";
    Box(x+24,t,720,70,selected?"243E41":dark,selected?mint:line);
    Txt(labels[i],x+42,t+8,18,locked?soft:selected?mint:white);
    Txt(detail[i],x+42,t+37,15,soft,"normal",538);
    Txt(locked?"RESEARCH":selected?"EQUIPPED":price+"   ›",x+623,t+23,16,locked?soft:selected?mint:amber,"mono");
    Hit(x+24,t,720,70,()=>{if(game.SelectPrimary(bio,choices[n]))Cancel();else Notify("Recover research data to unlock this weapon");},locked?"Requires "+Game.Projects[i==1?Game.Energy:i==4?Game.Incendiaries:Game.Ordnance]:price+" per drop");
   }
  }
  void Dialog(){
   if(modal=="armoury"){Armoury();return;}
   if(modal=="initiative"||modal=="audio"){PlaybackPanel();return;}
   if(modal=="recollection"){
    var e=T.journal[page];double l=W/2-378,t=H/2-223;
    Box(0,0,W,H,"CA080E14");Box(l,t,756,446,panel,line);Box(l,t,756,4,mint);
    Txt("DROP "+e.number.ToString("00")+"    /    "+e.title.ToUpperInvariant(),l+32,t+28,18,amber,"mono");
    Txt(e.result,l+30,t+65,30,white,"title");
    Txt(Mentor+"   /   “"+e.assessment+"”",l+32,t+123,19,mint,"normal",678,false,true);
    Txt(e.story,l+32,t+211,18,white,"normal",680,false,true);
    Txt(e.highlight??"",l+32,t+317,16,soft,"normal",680,false,true);
    Button(l+520,t+380,201,43,"CLOSE",Cancel);return;
   }
   if(modal=="incident"){IncidentView();return;}
   if(modal=="motor"){MotorPool();return;}
   if(modal=="equipment"){EquipmentChoices();return;}
   if(modal=="saveError"){
    Box(0,0,W,H,"DA070C10");double left=W/2-280,top=H/2-133;Box(left,top,560,266,panel,line);
    Txt("CHECKPOINT WRITE FAILED",left+26,top+25,22,red,"title");
    Txt(saveError,left+26,top+76,16,white,"normal",504,false,true);
    Button(left+26,top+194,235,44,"RETRY SAVE",()=>{modal="";Save("auto");},true);return;
   }
   if(modal=="record"){BodyRecord();return;}
   if(modal=="replace"||modal=="train"||modal=="research"){CrewDialog();return;}
   if(modal=="lift"||modal=="advance"||modal=="ops"){MissionDialog();return;}
   Box(0,0,W,H,"B6070C10");bool log=modal=="log",help=modal=="help";
   double w=log||help?920:590,h=log||help?664:245,x=(W-w)/2,y=(H-h)/2;
   Box(x,y,w,h,panel,line);Box(x,y,w,3,amber);
   string title=help?"FIELD GUIDE":log?"COMBAT LOG":modal=="fresh"?"BEGIN A NEW WATCH?":modal=="load"?"RESTORE POSITION?":modal=="restart"?"RETURN TO MAIN MENU?":"END SQUAD TURN?";
   Txt(title,x+26,y+20,24,white,"title");Button(x+w-111,y+17,86,34,"CLOSE",Cancel);
   Line(x+25,y+67,x+w-25,y+67,line);
   if(log){
    int last=S.events.Count-scroll;double top=y+h-90;
    if(S.events.Count==0)Txt("The log starts at deployment.",x+28,y+90,16,soft);
    for(int j=last-1;j>=0&&top>=y+77;j--){
     string row=S.events[j];if(row.Length>94)top-=22;
     if(top<y+70)break;
     Txt((j+1).ToString("000"),x+27,top,14,soft,"mono");
     Txt(row,x+80,top,15,row.Contains("Round ")?amber:row.Contains("damage")?red:row.Contains("eliminated")?mint:white,"mono",w-110,false,true);
     top-=25;
    }
    Button(x+25,y+h-51,111,33,"OLDER",()=>scroll=Math.Min(Math.Max(0,S.events.Count-1),scroll+12));
    Button(x+145,y+h-51,111,33,"NEWER",()=>scroll=Math.Max(0,scroll-12));
    Txt("5–6 = success     /     Scroll wheel for history     /     Seed "+S.seed,x+285,y+h-43,14,soft,"mono");
   }else if(help){
    bool infiltration=scroll==1;
    string[] topics={"01   /   COMMAND","02   /   FIRE","03   /   COVER","04   /   GRENADES","05   /   AMMO","06   /   RESCUE","07   /   CONTROLS"};
    string[] body={
     "Use Orders for mission actions. Each clone gets two actions. Select a portrait or press 1–6. Choose an order and a square. Confirm with another click or Enter. Right-click or Esc cancels.",
     "Roll Combat. The first 5 or 6 hits. Each extra adds 1 damage. Burst adds one die. Aim costs 2 AP for +1 die. Follow Through refunds 1 AP on an Aim kill. Switch costs 1 AP.",
     "Solid machinery blocks movement and fire. Amber marks low cover (−1 die). Slashes mark slow ground. Fences also conceal (−1 die). Move up to six, with no diagonal corner cuts.",
     "Throw up to 12 squares (−1 die past 6). Launch up to 20 by rifle or 12 by pistol. Blast radius 3. Incendiaries leave fire for d3 rounds. Each full set of three costs 1 LP at debrief.",
     "Pick frag or incendiary for the whole allocation. A grenade pistol takes one first, then the rifle takes up to two. Throw loose rounds or reload for 2 AP. Smoke is separate.",
     "At zero HP, rescue before End turn or risk death on 1–3. Stabilize for 2 AP and one gel. A Control success puts out flames. Stimgel heals conscious clones for 1d6+3 HP (+5 with Field Medic).",
     "Drag to pan. Wheel to zoom. C centers, G toggles grid, L opens the log. Tab cycles clones. F5 saves and F9 restores between maps. Space toggles fast turns. Click Orders for objectives."
    };
    if(infiltration){
     topics=new[]{"01   /   LANDING","02   /   SNEAK","03   /   CONTACT","04   /   NOISE","05   /   HUNT","06   /   SMOKE","07   /   RESPONSE"};
     body=new[]{
      "Covert gives up to three approach rounds. A sighting, an attack or securing an objective starts ten combat rounds. Contested and Hot go straight to initiative. Hot enemies know the landing area.",
      "Sneak 3 for 1 AP, or 4 with Stealth Master. One square adds a die. Opposed Control, ties favour the sneaker. Cover helps. Snipers and Wraith suits each add one die. Move normally and anyone watching spots you.",
      "A hidden opening shot takes initiative unless heightened senses force a Command roll. The shot uses combat AP. If the enemy wins, the shot is held. Confirm before they act.",
      "N previews normal hearing in amber. Ordinary movement carries 5, Tortoise 7. Walls cost 5. Canines hear two farther. Bursts carry 16, blasts 24. Suppressors lose bonus damage except on Snipers.",
      "Dots are unaware, ? suspicious, ! alerted. A lone ? marks old intel. Search 8 squares for 1 AP. A tracker replaces Search with Scan (12). One success detects, two count and three locate. Buried targets must surface.",
      "Smoke screens block sight beyond adjacency for 2–4 rounds. Sneak into cover or choose Sneak and tap your own square in cover to hide. Exposed means tracked by an observer. Concealed means contact was lost. Guards investigate your last location.",
      "Patrol, Alarm and SOS can all arrive. Marked salvage stops only the patrol. Alarm brings backup two rounds after detection or loud fire. Stop the SOS caller or destroy its link before it sends."
     };
    }
    if(scroll==2){
     topics=new[]{"01   /   ARMOURY","02   /   FLAMER","03   /   SHOTGUN","04   /   PSYCHO","05   /   BURNING","06   /   GRUNT-X4","07   /   INTELLIGENCE"};
     body=new[]{"In the manifest, select the primary weapon to see issue options. One LP buys a flamer. The combat shotgun is free. Neither has a rifle launcher.",
      "Fire along a six-square cone. Solid walls stop the flame. Cover gives no protection. Fire cauterizes Star Spider wounds. Arachnopedes still explode.",
      "Choose Fire or Aim for one target. Spread spends one shell and rolls once across a cone. Failed Control pushes targets one square. Red rings mark allies in danger.",
      "Recover research data to unlock Incendiary Weapons. Issue costs 2 LP. A three-shell burst adds one die. Damage doubles at one square. Failed Control ignites the target.",
      "Burning deals d3 at the start of each turn and prevents regeneration. Select Extinguish for 1 AP to roll Control. One success puts out the flames.",
      "Jet jumps up to twelve squares for 1 AP once per deployment. The landing must be clear. Jets and both cone weapons can raise an alarm.",
      "Open Contact Files in Ship’s company after a mission. Identified creatures enter the record for this watch. Only the SOS response is stopped by cutting a relay."};
    }
    if(scroll==3){
     topics=new[]{"01   /   CREW","02   /   DRIVE","03   /   CANNON","04   /   TIER 2","05   /   NEXUS","06   /   REPAIR","07   /   EVAC"};
     body=new[]{
      "Project 08 unlocks tanks and APCs. Project 09 unlocks walkers. Pick one hull on a cleared drop. Assign pilot or crew before landing. Battleframes stay outside.",
      "Drive for 1 AP. Choose the top left of the hull. Rough terrain needs Control unless piloting a walker. Driving and firing raise alarms. Board or Exit for 1 AP.",
      "Gunners use Combat. Walker pilots also fire. Shock and Rockets fire once a round. Railguns must cycle for 2 AP. Coax and Salvo spend six rounds for +1 die.",
      "The autocannon, LATW and anti-materiel rifle are T2. Against infantry, lose a die but double damage and ignore armour. Against vehicles, halve T1 damage before armour. The rifle needs Aim.",
      "Armour 3/5 blocks all damage on 5–6 and absorbs three otherwise. Shock hits can stun the crew. The coaxial MG reacts once each round to movement ending within twelve squares.",
      "APC armour is 2/6. A Tech aboard or adjacent can Patch once per drop for 2 AP. Each success restores d6 Hull. At zero the crew bails out. On a 1 the wreck explodes and can set them on fire.",
      "Any part of a hull in the mint zone extracts all riders. Check the driver’s EVAC indicator. Leave the vehicle to work sites, collect supplies, use personal weapons or give medical aid."
     };
    }
    if(scroll==4){
     topics=new[]{"01   /   ISSUE","02   /   ARMOUR","03   /   GRUNT-X4","04   /   STARHAMMER","05   /   SHADOW-VX","06   /   MEDIC-MKII","07   /   ENDURANCE"};
     body=new[]{
      "Project 07 unlocks all four suits. In the manifest select Armour. Assign any two clones on an outdoor mission. A frame replaces their armour and sidearm. Select Standard to remove it.",
      "A frame adds HP but stays Tier 1. Armour 2/5 blocks a hit on a 5 or 6 and reduces other hits by two. Tier 2 fire bypasses armour. Suits cannot board vehicles.",
      "4 LP. Switch to a flamer with ten fuel. Jet once up to twelve spaces. Inject twice for free, each restoring d6+3 HP. Two extra grenades use your selected type.",
      "6 LP. Missile fires once per round, twice per mission, up to 18 squares for 2d6 in radius 3. Plasma replaces Knife. Shield absorbs up to five damage from the next hit, twice. No heavy weapon penalty.",
      "4 LP. Cloak twice for 1 AP each. An attack or damage ends it. Footsteps can still draw attention. Switch to a silent 20-shot blaster with range 16. Aim gains an extra die on either gun.",
      "4 LP. Switch to a 30-round pulse rifle with Burst and range 20. Dispense five treatments to adjacent allies for 1 AP each. Bleeding allies need Stabilize and a gel pack. The scanner adds one die.",
      "Equipment costs and suit charges apply across both maps of a major operation. Supply pods cannot replace missiles or ability charges. Suit HP above normal maximum is removed on return."
     };
    }
    Button(x+378,y+17,160,34,scroll==3?"‹   ORDERS":"HEAVY CONTACT",()=>scroll=scroll==3?0:3);
    Button(x+192,y+17,172,34,scroll==2?"‹   BASIC ORDERS":"FIRE & STEEL",()=>scroll=scroll==2?0:2);
    Button(x+550,y+17,143,34,infiltration?"‹   ORDERS":"STEALTH",()=>scroll=infiltration?0:1);
    Button(x+705,y+17,92,34,scroll==4?"‹ BACK":"SUITS",()=>scroll=scroll==4?0:4);
    for(int i=0;i<topics.Length;i++){
     Txt(topics[i],x+24,y+90+i*75,15,amber,"title");
     Txt(body[i],x+200,y+86+i*75,15,white,"normal",685,false,true);
    }
    Txt("BATTLE CLONES 2   /   David Boyle   •   Eldritch Tides Games   /   High5 by Jonathan Hicks",x+26,y+h-42,14,soft,"mono");
   }else{
    string msg=modal=="fresh"?"The first save or deployment will replace your current checkpoint. Continue with a fresh crew?":modal=="restart"?"Return to the opening screen? Your checkpoint remains until you save or deploy another crew.":modal=="load"?(slot.StartsWith("../")?"Replace your Stage 3.5 watch with this checkpoint? Earlier versions keep their saves.":"Restore the latest checkpoint? Unsaved loadout changes will be lost."):
     "Pass "+game.Squad.Sum(z=>z.ap)+" unused actions to the pack?"+(game.Squad.Any(z=>z.hp==0&&!z.dead)?" Bleeding clones must roll now. A 1–3 means death.":"");
    Txt(msg,x+26,y+88,17,white,"normal",w-52,false,true);
    Button(x+26,y+h-67,147,41,"CANCEL",Cancel);
    Button(x+w-202,y+h-67,176,41,"CONFIRM",()=>{if(modal=="fresh"){modal="";OpenWatch();}else if(modal=="restart")New();else if(modal=="load")LoadRecord();else End();},true);
   }
  }
 }
}
