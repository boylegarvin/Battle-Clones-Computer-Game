using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
namespace BattleClones {
 public partial class Table {
  void Header(){
   Box(0,0,W,58,ink);Image("title.png",18,16,246,22);Txt("2",270,11,26,amber,"title");
   Line(306,13,306,45,line);Txt(game.Field?O.job.kind.ToUpperInvariant()+"   /   "+O.number+" OF 20":game.ReturnDrop?"DEAD AIR":!game.Inside?"THE PACK":O.triggered?"THE RHINO CHARGES":"RAPTORS IN THE RUINS",328,9,19,white,"title");
   if(game.Field||game.ReturnDrop){
    Txt(CurrentGoal(),328,33,13,mint,"bold",278);
    Hit(322,7,284,45,()=>ShowModal("ops"),"Open mission orders");
   }else Txt(game.Field?game.m.name.ToUpperInvariant():game.Inside?"VESPER-3   /   DATA VAULT":"VESPER-3   /   UCMC DRILLING YARD",328,32,12,soft,"mono");
   double a=W*.465;
   Box(a,15,3,28,S.phase=="pack"?red:amber);
   Txt(deploy?"DEPLOYMENT":over?"AFTER ACTION":S.phase=="pack"?(game.Field?"HOSTILE TURN":"REMADE TURN"):"SQUAD TURN",a+13,17,17,S.phase=="pack"?red:amber,"title");
   if(!deploy)Txt(game.Inserting?"INF "+O.job.insertion+"/3":"RND "+S.round.ToString("00") +(game.Field?"/10":""),a+162,20,15,white,"mono");
   if(game.Field&&O.number==20){
    for(int i=0;i<6;i++){
     double left=W-383+39*i;
     Image("shuttle.png",left,9,28,32);
     Box(left,45,29,3,i<O.job.progress?mint:amber);
     if(i>=O.job.progress)Box(left,8,28,34,"8C11171C");
    }
   }else if(game.Field){
    var waves=new[]{O.job.patrol,O.job.response,O.job.distress};
    for(int i=0;i<3;i++){
     var wave=waves[i];double x=W-393+i*86;
     string tint=!wave.enabled?soft:wave.cut||wave.round>10?mint:wave.sent?soft:wave.round>0&&wave.round<=S.round+1||i==2&&game.LinkLive&&O.job.alarm?red:amber;
     Box(x,7,80,44,box,line);Txt(new[]{"PATROL","ALARM","SOS"}[i],x+40,9,12,soft,"mono",0,true);
     Txt(game.WaveState(wave),x+40,25,15,tint,"bold",0,true);
    }
   }else Txt("CHECKPOINTS ONLY",W-357,20,15,soft,"mono");
   if(game.Field&&O.number<20)Hit(W-398,6,262,46,()=>ShowModal("ops"),game.WaveSummary());else Hit(W-405,10,264,38,()=>Notify("Leave mid-map and resume from map entry"),"The next checkpoint is at map exit or mission resolution.");
   Button(W-129,12,110,33,"FIELD GUIDE",()=>ShowModal("help"));
   Box(0,57,W,1,line);
   MissionBanner();
   if(game.Field)Button(bw-324,73,75,32,"NOISE",()=>noiseView=!noiseView,false,"N   /   Sound footprint • amber • regular hearing",noiseView);
   Button(bw-242,73,61,32,"GRID",()=>grid=!grid,false,"G   /   Toggle grid",grid);
   Button(bw-175,73,78,32,"CENTER",Home,false,"C   /   Recenter camera");
   Button(bw-91,73,76,32,fast?"FAST":"1× PLAY",()=>{if(S.phase=="pack")fast=!fast;else Notify("Speed applies during enemy turns");},false,"Space   /   Toggle fast enemy turns",fast);
   if(hover>=0&&modal==""){
    var u=game.SeenAt(hover);
    string terrain=B.terrain[hover];
    string info=u==null?B.title[hover]+(terrain=="wall"||terrain=="water"?"   /   blocked":terrain=="low"?"   /   partial cover":terrain=="fence"?"   /   concealment • cost 2":B.Cost(hover)==2?"   /   cost 2":"   /   cost 1"):
     u.name+"   "+u.hp+"/"+u.max+" HP   "+(u.enemy?(u.role=="Raptor"?"Pounce 3":u.role=="Behemoth"?"Hide 5+ • Gore":game.Hunter(u)?"Pack Hunter +1":u.role=="Canine"?"Isolated":u.hidden?"Concealed":u.Status)+"   /   "+game.Distance(U,u)+" squares":u.Sentry?u.Gun.rounds+" rounds   /   range 12":u.Status);
    if(game.Field&&u!=null)info=u.name+"  "+u.hp+" HP  /  "+(u.enemy?Game.Awareness(u)+(u.caller&&game.LinkLive?" • Caller":"")+" • "+game.Distance(U,u)+" sq":u.Sentry?u.hold?"Hold fire":"Weapons free":game.Visibility(u));
    if(u!=null&&u.tier==2)info=u.dead?"Wreck • blocks movement":Game.ContactName(u.role)+" • "+u.hp+"/"+u.max+" • T2 • "+(u.role=="ShockTank"?"MG watch "+(u.reaction==S.round?"used":"12"):u.enemy?notes[u.role].Split('|')[0]:u.Gun.rounds+" rds");
    if(game.Field&&game.FindPlans()>=0&&hover==O.job.data)info="Research data • 2 AP • win and extract carrier";
    if(game.Field&&!O.cache&&hover==O.job.cache)info=Game.SupplyNames[O.job.salvage-3]+" +"+O.job.salvage+" LP on victory • 1 AP"+(O.job.jammer&&O.job.patrol.Pending?" • cancels patrol":"");
    if(game.LinkLive&&hover==O.job.relay)info=game.LinkName+" • "+O.job.relayHP+" HP • Cut link or Sabotage";
    if(B.fire[hover]>0)info="FIRE "+B.fire[hover]+" • d3 on entry / turn start    "+info;
    if(B.smoke[hover]>0)info+="  /  Smoke "+B.smoke[hover];
    double hx=pointer.X<bw/2?bw-490:15;
    Box(hx,58+bh-41,475,30,"E811171C");Txt(B.Label(hover),hx+10,58+bh-34,14,amber,"mono");Txt(info,hx+90,58+bh-36,14,white,"bold",380);
   }
  }
  void PlansPrompt(double x,double y){
   string lilac="CEABFF";
   Box(x+13,y,292,146,"201D31","796595");
   d.DrawImage(fieldPieces[1],new Rect(x+22,y+8,47,47));
   Txt("FIELD RECOVERY",x+78,y+10,12,lilac,"mono");
   Txt("Research data",x+78,y+28,15,white,"bold",220);
   Txt("Win and extract this clone to deliver.",x+25,y+59,14,white,"normal",272);
   Txt(O.cache?"LP cache already tagged.":"The LP cache is a separate pickup.",x+25,y+80,13,soft,"normal",268);
   bool ready=U.ap>=2;
   Button(x+24,y+104,270,32,ready?"TAKE DATA   /   2 AP":"NEED 2 AP   /   "+U.ap+" AVAILABLE",()=>{if(ready)Choose("Plans");else Notify("Return with 2 AP to collect data");},false,"Recover research data",ready);
  }
  void Side(){
   double x=bw,y=58;
   Box(x,y,318,H-y,panel);Box(x,y,1,H-y,line);
   Txt("FIRETEAM   /   "+O.number.ToString("00"),x+17,y+13,15,white,"title");
   Button(x+169,y+8,68,26,audioOn?"SFX ON":"SFX OFF",()=>ShowModal("audio"),false,"S   /   Toggle sound");
   Txt(game.Squad.Sum(z=>z.ap)+" AP",W-70,y+13,15,mint,"mono");
   y+=43;
   bool compact=game.Squad.Count()>4;
   foreach(var v in game.Squad){
    if(compact){CompactRow(v,x,y);y+=55;continue;}
    int i=S.units.IndexOf(v);bool sel=U==v;
    Box(x+13,y,292,75,sel?"34373A":box,sel?amber:line);
    if(sel)Box(x+13,y,4,75,amber);
    Portrait(v,x+19,y+5,59,65);
    Box(x+19,y+50,20,20,ink);Txt((i+1).ToString(),x+29,y+51,13,white,"bold",0,true);
    Txt(v.name,x+89,y+6,15,sel?amber:white,"bold",157);
    string badge=game.Role(v).badge;
    Txt(badge,x+89,y+29,13,v.role=="Medic"?red:soft,"icon");
    Txt(v.role.ToUpperInvariant(),x+109,y+29,13,soft,"mono");
    string st=game.CarrierStatus(v);
    if(st=="")st=game.Visibility(v);
    if(st!="")Txt(st,x+184,y+28,12,v.Mounted||v.shield||v.cloaked||st=="HIDDEN"?mint:st=="CONCEALED"?amber:red,"bold",118);
    else Txt(v.Gun.rounds+" / "+game.kit.weapons[v.Gun.id].capacity,x+230,y+29,13,soft,"mono");
    for(int j=0;j<Math.Max(2,v.ap);j++)Box(x+249+17*j,y+12,14,9,v.ap>j?mint:ink);
    Box(x+89,y+56,132,6,dark);Box(x+89,y+56,132*v.hp/v.max,6,v.hp<=3?red:mint);
    Txt(v.hp+"/"+v.max+" HP",x+230,y+50,13,white,"mono");
    Hit(x+13,y,292,75,()=>{if(S.phase!="pack")Select(i);},
     (v.frame?Rig.Name[v.rig]+"   •   ":"")+v.role+"   •   "+(st==""?"Ready":st)+"   •   Stress "+v.line.stress+"/"+Game.Limit(v.line)+"   •   "+v.kit.gel+" gel");
    y+=82;
   }
   y+=4;
   Button(x+14,y,138,33,"LOG  /  "+S.events.Count+"  +",()=>ShowModal("log"),false,"L   /   Inspect every roll and modifier");
   Button(x+158,y,146,33,"ORDERS   +",()=>ShowModal("ops"),false,"Reinforcements, strike, salvage and objectives",true);y+=42;
   if(deploy){
    Txt("MENTOR   //   LIVE TRANSMISSION",x+18,y+4,13,amber,"mono");
    Txt("“"+(game.Field?Alarm:game.ReturnDrop?Dossier.voice[O.voice]:game.m.transmission)+"”",x+18,y+29,15,white,"normal",283,false,true);
   }else if(ours&&!U.Mounted&&U.Ready&&game.PlansHere(U))PlansPrompt(x,y);
   else{
    if(S.lastDice!=null&&S.lastDice.Length>0){
     Txt("LAST ROLL",x+18,y+4,12,soft,"mono");
     for(int j=0;j<Math.Min(7,S.lastDice.Length);j++){
      double a=x+103+28*j;int roll=S.lastDice[j];
      Box(a,y,23,23,roll>=5?mint:box,line);Txt(roll.ToString(),a+11.5,y+1,15,roll>=5?ink:white,"bold",0,true);
     }
     y+=30;
    }
    int n=Math.Max(1,(int)((H-y-127)/26));int end=S.events.Count;
    for(int i=0;i<n&&i<end;i++){
     string ev=S.events[end-1-i];
     var c=ev.Contains("damage")||ev.Contains("KIA")?red:ev.Contains("eliminated")?mint:i==0?white:soft;
     if(ev.Length>41&&i<2&&y+60<H-130){
      Txt(ev,x+18,y,13,c,"normal",282,false,true);
      int rows=ev.Length>80?3:2;y+=rows*19;n-=rows-1;
     }else{Txt(ev,x+18,y,13,c,"normal",282);y+=25;}
    }
   }
   if(!deploy)MissionButtons(x);
   bool enemy=S.phase=="pack";
   string label=deploy?"DEPLOY SQUAD":over?"NEW ENCOUNTER":enemy?(paused?"RESUME   /   P":"PAUSE   /   P"):"END TURN   ›";
   
   Button(x+14,H-64,290,49,label,()=>{if(deploy)Deploy();else if(over)New();else if(enemy)paused=!paused;else AskEnd();},!enemy);
  }
  string Hint(string key){
   switch(key){
    case "Drive":return "Choose the hull’s top left • move "+game.Stride(game.APC)+" • loud";
    case "Coax":return "MG • T1 • 6 rounds • +1 die • range 16";
    case "Breech":return "Cycle the railgun for the next shot";
    case "Rockets":return game.APC.kit.guns[1].rounds+" missiles left • range 30 • blast "+(game.APC.role=="Manticore"?"3":"2")+" • hits allies";
    case "Cannon":return game.APC.role=="MBT"?"Shock • 2d6 • range 30 • once per round":game.APC.role=="Goliath"?"Piercing railgun • 3d6 • range 40":"Autocannon • T2 • 1 round • range 20";
    case "Salvo":return "Autocannon • T2 • 6 rounds • +1 die • range 20";
    case "Driver":case "Gunner":return "Move to an empty station";
    case "Exit":return "Choose a highlighted square beside the hull";
    case "Board":return "Enter the first vacant station or ride as a passenger";
    case "Patch":return "Tech • one attempt per hull • restore d6 Hull per hit";
    case "Set up":return "Place a sentry beside the Tech. Fires at round end. Range 12.";
    case "Pack up":return "Select an adjacent sentry to carry it to the vault.";
    case "Shield":return "Negate up to 5 damage on the next hit. Two charges per operation.";
    case "Missile":return "18 squares • blast 3 • 2d6 • one per round • allies can be hit";
    case "Plasma":return "Melee • d3 + successes • ignore armour • Control or burn";
    case "Cloak":return "Invisible until attack or damage. Enemies can still hear you.";
    case "Inject":return "Restore d6+3 HP to yourself. Free • two per operation.";
    case "Dispense":return "Treat an adjacent ally for d6+3 HP. Uses suit gel.";
    case "Jet":return "Jump 12 spaces over cover once per drop.";
    case "Work":return game.Requirement;
    case "Strike":return "Choose a visible target. 5 LP + 5 SP, splash radius 1.";
    case "LATW":return "Disposable rocket • range 20, blast 2, d6+1 plus successes.";
    case "Plans":return "2 AP • separate from salvage • win and extract the carrier.";
    case "Cool":return "Vent the beam laser before firing again.";
    case "Scan":return "Detect concealed contacts within 12. Three successes reveal them.";
    case "Boost":return "Free • +1 AP for d3 turns, then −1 die for d3 turns.";
    case "Sneak":return "Sneak "+game.SneakRange(U)+" • end in cover or tap yourself there to hide";
     case "Search":return "Use Control to spot hidden contacts within 8";
     case "Smoke":return "Block sight in radius 3 for d3+1 rounds";
     case "Sabotage":return "Fire at the distress link";
     case "Cut link":return "Use Control to disable the distress link";
     case "Hold":return "Order your sentries to hold fire";
     case "Release":return "Weapons free at the end of combat rounds";
    case "Move":return "Move up to "+game.Stride(U)+". Rubble and fences cost 2 per cell.";
    case "Break":return "Roll Control to disengage and move up to "+game.Stride(U)+".";
    case "Force":return "Disengage with +1 Control, then move up to "+game.Stride(U)+".";
    case "Spread":return "Six squares • 1 shell • shared roll • push 1 • check for friendlies";
    case "Extinguish":return "Control check to extinguish fire. Costs 1 AP.";
    case "Fire":return U.Gun.id=="flamer"?"Six squares • ignores cover • ignites • avoid allies":"One round • adjacent targets give +1 die.";
    case "Aim":return "+1 die or cancel one cover penalty. Costs both actions.";
    case "Burst":return "+1 die • spends "+game.kit.weapons[U.Gun.id].burst+" rounds.";
    case "Throw":return "Range 12 • radius 3 • scatter d6 • allies can be hit.";
    case "Launch":return U.Gun.id=="grenadier"?"Grenade pistol • range 12 • blast 3 • scatter d3":"Range 20 • radius 3 • scatter d3 • allies can be hit.";
    case "Reload":return U.Gun.id=="grenadier"?"Load one loose grenade for 2 AP":U.Gun.spares+" spares. Discard remaining rounds.";
    case "Switch":return "Equip "+game.kit.weapons[U.kit.guns[1-U.kit.slot].id].name+".";
    case "Dodge":return "Cancel hits on the next incoming attack with Control.";
    case "Stabilize":return "1 gel • Control to stabilize and put out flames.";
    case "Stimgel":return "Heal yourself or an adjacent clone for 1d6 + 3 HP.";
    case "Knife":return "Melee • 1d3 + successes • no ammunition.";
    case "Assist":return "Adjacent ally gains +1 die to disengage.";
    case "Stand":return "Recover from prone. Costs one action.";
    case "Load tube":return "Load up to 2 grenades from your hand supply.";
    default:return "Help an adjacent ally recover from a mental break.";
   }
  }
  void Orders(Order o){
   double y=H-162;
   Box(0,y,bw,162,ink);Box(0,y,bw,1,line);
   if(deploy||over){
    Image("mentor.jpg",15,y+13,204,136);
    Txt(deploy?(game.Field?game.m.name.ToUpperInvariant():game.Inside?"VAULT ACCESS LIFT":"SOUTH LANDING ZONE"):S.phase=="won"?"YARD SECURE":"SQUAD LOST",240,y+16,26,deploy?white:S.phase=="won"?mint:red,"title");
    string body=deploy?"Choose a formation or select a clone and click a highlighted square.":S.phase=="won"?"“That’s the last of them. Take a breath, clones. I’ll keep watch.”":"“All four signals lost. I’ll remember your names.”";
    string risk=deploy?OpeningRisk():"";
    if(deploy&&game.APC!=null)risk=Game.Walker(game.APC)?"Select a clone and click Pilot. One pilot drives and fires.":"Select a clone, then Drive or Gun to assign seats. Other clones start on foot.";
    Txt(risk==""?body:risk,240,y+54,15,risk==""?white:amber,"normal",bw-248);
    if(deploy){
     Button(240,y+94,152,40,"01   /   CENTER",()=>game.Formation(0),false,"Keep the squad close",S.formation==0);
     Button(402,y+94,152,40,"02   /   SPLIT",()=>game.Formation(1),false,"Cover both flanks",S.formation==1);
     if(game.APC==null)Txt("Wheel to zoom    •    Drag to pan",580,y+103,15,soft,"normal",bw-590);
     else{
      var crew=game.DropCrew();
      for(int i=0;i<crew.Length;i++){
       int k=i;
       Button(569+i*196,y+94,188,40,(crew.Length==1?"PILOT":i==0?"DRIVE":"GUN")+"   /   "+crew[i].line.last,()=>{
        if(U.frame)Notify("Battleframes cannot board vehicles");else game.AssignPost(U,k);
       },false,"Select a clone, then assign this station",crew[i]==U);
      }
     }
    }else{
     Txt("ROUNDS  "+S.round+"      KILLS  "+(6-game.Pack.Count())+"      KIA  "+game.Squad.Count(z=>z.dead)+"      BLEEDING  "+game.Squad.Count(z=>!z.dead&&!z.Ready),240,y+95,16,soft,"mono");
     Button(bw-172,y+91,151,37,"REVIEW LOG",()=>ShowModal("log"));
    }
    return;
   }
   Box(0,y,bw,41,"1C262D");
   if(S.phase=="pack"){
    Txt((game.Field?game.J.faction:"Remade")+"  /  "+game.Visible.Count()+" visible",17,y+10,15,red);
    Txt(readout,245,y+9,16,white,"normal",bw-260);
   }else if(U.ap==0&&pending==null)Txt(game.Squad.Any(z=>z.ap>0)?"Select another clone with actions left.":"No actions left. End the turn to continue.",18,y+10,15,amber);
   else{
    string label=(mode=="Work"?game.Verb:mode=="Plans"?"Data":mode).ToUpperInvariant()+"   /   "+(o!=null&&o.Valid?o.ap:Game.Cost(U,game.Role(U),mode))+" AP";
    if(o!=null&&o.Valid&&o.key!=mode)label=o.key.ToUpperInvariant()+"   /   "+o.ap+" AP";
    Txt(label,17,y+10,15,amber,"title");
    string msg=mode==""?"Choose an order":Hint(mode);
    if(o!=null)msg=o.Valid?(o.weapon==null?o.info:o.pool+"d6   "+o.mods+"   •   "+o.info):o.error;
    if(o!=null&&o.Valid&&o.cone.Count>0)msg=o.info+" • "+o.pool+"d6";
    else if(o!=null&&o.Valid&&o.weapon!=null&&!Game.Explosive(o.key))msg+="   •   "+Math.Round(100*(1-Math.Pow(2.0/3,o.pool)))+"% base hit";
    if(game.Field&&mode!=""){
     string action=o!=null&&o.Valid?o.key:mode;
     int radius=game.Radius(U,action);
     msg=(game.Inserting&&game.Hostile(action)?"CONTACT  /  ":"")+(Game.Explosive(action)?"BLAST 24":radius==0?"QUIET":radius>=50?"MAP WIDE":"NOISE "+radius)+"   •   "+msg;
    }
    bool danger=game.ReactionRisk(o);if(danger)msg="MG OVERWATCH   /   "+msg;
    if(o!=null&&o.Valid&&(Game.Walk(o.key)||o.key=="Jet"||o.key=="Exit")&&game.CrossesFire(U,o.path.Count>0?o.path:new System.Collections.Generic.List<int>{o.cell})){msg="FIRE   /   d3 on entry   •   "+msg;danger=true;}
    Txt(msg,196,y+10,14,danger?amber:white,"normal",bw-(pending==null?220:414));
    if(pending!=null){
     Button(bw-206,y+4,77,32,"CANCEL",Cancel);
     Button(bw-122,y+4,110,32,"CONFIRM",Commit,true);
    }else Txt(" ",bw-100,y+12,14);
   }
   var gun=game.kit.weapons[U.Gun.id];
   Txt(U.name,16,y+51,18,white,"title",225);
   if(U.Mounted){
    var hull=game.APC;
    Txt(hull.role.ToUpperInvariant()+" / "+(Game.Walker(hull)?"PILOT":U.station.ToUpperInvariant()),16,y+77,14,mint,"mono");
    Txt(hull.hp+" HULL  •  "+hull.Gun.rounds+(hull.role=="APC"?"":" + "+hull.kit.guns[1].rounds)+" RDS",16,y+99,14,amber,"mono");
    Txt(game.Aboard(U)?"IN EVAC ZONE":"OUTSIDE EVAC",16,y+141,12,game.Aboard(U)?mint:amber,"mono");
   }else{
   Txt(gun.name,16,y+77,14,soft);
   Txt(U.Gun.id=="grenadier"?U.Gun.rounds+" LOADED • "+U.kit.frags+" LOOSE":U.Gun.rounds+" / "+gun.capacity+"   •   "+U.Gun.spares+" SPARE",16,y+99,14,amber,"mono");}
   Txt("STRESS "+U.line.stress+"/"+Game.Limit(U.line)+"   "+U.ap+" AP",16,y+120,14,mint,"mono");
   if(U.frame)Txt(Game.FrameState(U)+(U.kit.incendiary?" • INC":""),16,y+141,12,Rig.Accent[U.rig],"mono",188);
   else if(!U.Mounted&&U.kit.incendiary)Txt("INCENDIARY   /   "+U.kit.LooseOrLoaded+" LEFT",16,y+141,12,amber,"mono");
   else if(!U.Mounted&&U.role=="Tech"&&U.kit.gear=="Sentry")Txt(U.kit.packed.Count+" PACKED • "+(U.fieldAction?"TECH +1":"TECH USED"),16,y+141,12,amber,"mono");
   string[] menu=game.Menu(U);int cols=(menu.Length+1)/2;
   double w=U.Mounted?Math.Min(176,(bw-222)/cols):(bw-222)/cols;
   if(U.Mounted){double x=208+w*cols+12;Txt("TIER 2   /   UCMC",x,y+58,15,mint,"mono");Txt(Game.Walker(game.APC)?(game.APC.breech?"Cycle the railgun for 2 AP.":"One pilot drives and fires."):U.station=="Driver"?"Pick the top left of the hull.":U.station=="Gunner"?game.APC.role=="MBT"?"Coax fires six MG rounds.":"Salvo spends six rounds.":"Exit beside the hull to use personal gear.",x,y+85,15,white,"normal",bw-x-12);Txt("Any part of the hull in the mint zone extracts all crew.",x,y+109,14,soft,"normal",bw-x-12,false,true);}
   if(menu.Length%2==1)Button(208+(cols-1)*w,y+103,w-6,47,"NEXT  ›",Cycle,false,"Tab   /   Next ready clone");
   for(int i=0;i<menu.Length;i++){
    string key=menu[i];int ap=Game.Cost(U,game.Role(U),key);
    double x=208+i%cols*w,t=y+49+(i/cols)*54;
    bool selected=key==mode&&ours&&(U.ap>0||key=="Inject");
    string why=U.ap<=0&&key!="Inject"?"Select a ready clone":U.ap<ap?"Requires "+ap+" actions":!ours?"Enemy turn":"";
    if(Game.Immediate(key)&&why=="")why=game.Preview(U,key,U.pos).error;
    if(U.Mounted&&(key=="Rockets"||key=="Cannon"&&game.APC.role=="MBT")&&game.APC.fired==S.round)why="Already fired this round";
    if(U.Mounted&&(key=="Rockets"||key=="Coax")&&game.APC.kit.guns[1].rounds<(key=="Coax"?6:1))why="Insufficient ammo";
    if(U.Mounted&&(key=="Cannon"||key=="Salvo")&&game.APC.Gun.rounds<(key=="Salvo"?6:1))why="Insufficient ammo";
    if((key=="Burst"&&U.Gun.rounds<gun.burst)||((key=="Spread"||key=="Fire"||key=="Aim")&&U.Gun.rounds==0))why="Insufficient ammo";
    if(U.Gun.id=="beam"&&U.kit.hot&&(key=="Fire"||key=="Aim"))why="Overheated • Cool first";
    if(key=="Reload"&&U.Gun.id=="grenadier"&&U.kit.frags==0)why="No loose grenades";
    if(key=="Throw"&&U.kit.frags==0)why="No grenades";
    if((key=="Stimgel"||key=="Stabilize")&&U.kit.gel==0)why="Out of Stimgel";
    bool hot=new Rect(x,t,w-6,47).Contains(pointer);
    Box(x,t,w-6,47,selected?"44392C":hot?"37434A":box,selected?amber:line,selected?1.6:1);
    bool system=key=="Plasma"||key=="Missile"||key=="Cloak"||key=="Shield"||key=="Inject"||key=="Dispense"||key=="Jet";
    string c=why!=""?"819098":selected?amber:system?Rig.Accent[U.rig]:white;
    string label=(key=="Plans"?"Data":key=="Breech"?"Cycle rail":key=="Cannon"&&game.APC.role=="Goliath"?"Railgun":key=="Cannon"&&game.APC.role=="MBT"?"Shock":key)+(key=="Missile"?" ×"+U.kit.guns[1].rounds:system&&key!="Plasma"&&key!="Jet"?" ×"+U.charges:key=="Smoke"?" ×"+U.kit.smoke:key=="Throw"?" ×"+U.kit.frags:key=="Launch"?" ×"+(U.Gun.id=="grenadier"?U.Gun.rounds:U.kit.loaded):key=="Stimgel"?" ×"+U.kit.gel:"");
    if(w<104){}else if(key=="Set up"||key=="Pack up")Image("sentry.png",x+8,t+1,21,26);else Symbol(key,x+19,t+16,selected?amber:c);
    if(w<89&&label.Length>=9)label=label.Replace(" ×"," ").Replace("Stabilize","Stabil.").Replace("Dispense","Treat").Replace("Extinguish","Douse").Replace("Stimgel","Gel");
    Txt(label,x+(w<104?6:32),t+5,w<89?12:cols>6?13:14,c,"bold",w-(w<104?12:40));
    for(int j=0;j<ap&&w>=83;j++)Box(x+11+j*13,t+31,10,6,why==""?amber:"62717A");
    Txt(ap+" AP",x+w-48,t+25,12,c,"mono");
    Hit(x,t,w-6,47,()=>{if(why=="")Choose(key);else Notify(why);},why!=""?why:Hint(key));
   }
  }
 }
}
