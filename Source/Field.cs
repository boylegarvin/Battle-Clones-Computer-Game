using System;
using System.Windows;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Table {
  void CompactRow(Unit v,double x,double y){
   int n=S.units.IndexOf(v);bool sel=v==U;
   Box(x+13,y,292,51,sel?"373735":box,sel?amber:line);
   Portrait(v,x+17,y+2,47,47);
   Txt((n+1)+"   "+v.name,x+72,y+3,14,sel?amber:white,"bold",168);
   Txt(v.hp+"/"+v.max,x+246,y+5,14,v.hp<=3?red:mint,"mono");
   string status=game.CarrierStatus(v);
   if(status=="")status=game.Visibility(v);
   Txt(v.role+"   "+(status!=""?status:v.Gun.rounds+" rounds"),x+72,y+24,13,status!=""?amber:soft,"mono",165);
   for(int j=0;j<Math.Max(2,v.ap);j++)Box(x+247+j*16,y+30,13,8,j<v.ap?mint:ink);
   Hit(x+13,y,292,51,()=>{if(S.phase!="pack")Select(n);},v.Status+"   "+v.Gun.rounds+" rounds • "+v.kit.gel+" gel • Stress "+v.line.stress);
  }
  void VehiclePiece(Unit u){
   var pos=Moving(u);double x=pos.X+cell*(u.width-1)/2,y=pos.Y+cell*.5;
   double width=cell*u.width;
   string hue=u.dead?"9B9892":u.enemy?red:mint;
   Box(x-width/2,y-cell,width,cell*2,u.dead?"B5191D20":u.enemy?"5F55171B":"5C0F474B",hue,1.7);
   var file=game.Role(u).sprite+".png";var im=art[file];
   double k=Math.Min((width+cell*.28)/im.PixelWidth,cell*2.35/im.PixelHeight);
   if(u.dead)d.PushOpacity(.40);
   Oval(x,y+cell*.28,width*.45,cell*.5,"AE090E12");
   Image(file,x-im.PixelWidth*k/2,y-im.PixelHeight*k/2-cell*.24,im.PixelWidth*k,im.PixelHeight*k);
   if(u.dead)d.Pop();
   Box(x-width*.5,y+cell-16,width,16,"EB0A0E12");
   if(!u.dead)Box(x-width*.5,y+cell-2,width*u.hp/u.max,3,hue);
   Txt(u.dead?"WRECK":(u.enemy?"T2 "+u.hp+"/"+u.max:(u.role=="Manticore"?"M":u.role=="Goliath"?"G":u.role)+" "+u.hp),x,y+cell-17,12,white,"bold",width,true);
  }
  void BigStandee(Unit u){
   var a=Moving(u);double x=a.X+cell*(u.width-1)*.5,y=a.Y+cell*.5;
   foreach(int p in B.Cells(u,u.pos))Tile(p,"57C42B18",red,2);
   Oval(x,y+cell*.47,cell*.98,cell*.31,ink,red,3);
   var file=game.Role(u).sprite+".png";var im=art[file];double h=cell*2.44,w=h*im.PixelWidth/im.PixelHeight;
   d.PushOpacity(hover==u.pos-B.W||hover==u.pos-B.W+1?.4:1);
   Image(file,x-w/2,y+cell*.5-h,w,h);d.Pop();
   Box(x-cell,y+cell*.8,2*cell,7,dark);Box(x-cell+1,y+cell*.8+1,(cell*2-2)*u.hp/u.max,5,red);
   Box(x-32,y+cell*.57-11,64,20,ink);Txt(u.hp+"/"+u.max,x,y+cell*.57-10,14,white,"bold",0,true);
  }
  void Marker(int p,string label,string c){
   Point t=Center(p);double w=label.Length*7.8+16;
   Box(t.X-w/2,t.Y-10,w,21,"F010171E",c);
   Txt(label,t.X,t.Y-8,13,c,"mono",w-3,true);
  }
  readonly System.Windows.Media.Imaging.BitmapSource[] fieldPieces=new System.Windows.Media.Imaging.BitmapSource[6];
  void FieldPiece(int p,int id,string label,string tint){
   var t=Center(p);double size=cell*1.04;
   Tile(p,"33"+tint,tint,1.3);
   d.DrawImage(fieldPieces[id],new Rect(t.X-size/2,t.Y-size/2,size,size));
   double width=label.Length*7.3+12;
   double left=t.X-width/2,top=t.Y-size*.48-17;
   Box(left,top,width,17,"EF0E161F",tint);
   Txt(label,t.X,top,12,tint,"mono",0,true);
  }
  void MissionTiles(){
   var zone=game.m.zones[0];int mark=game.Field?B.P((zone[0]+zone[2])/2,zone[1]):B.P(18,19);
   if(!deploy){
    for(int p=0;p<B.N;p++)if(B.zone[p])Tile(p,"1E78E0D3","7478E0D3");
    Marker(game.Inside?B.P(4,18):mark,"EVAC",mint);
   }
   if(game.Field){
    if(B.activeFire>0)for(int p=0;p<B.N;p++)if(B.fire[p]>0){
    Tile(p,"79DB380C","77FF983E");
    var t=Center(p);double time=DateTime.UtcNow.TimeOfDay.TotalSeconds;
    for(int i=-1;i<2;i++){
     double x=t.X+cell*.19*i,h=cell*(.23+.07*Math.Sin(time*9+p*17+i*2)-Math.Abs(i)*.055);
     double y=t.Y+cell*.24;
     Oval(x,y-h*.7,cell*.135,h,"DFEF4B15");Oval(x,y-h*.4,cell*.073,h*.64,"FFFFCC55");
    }
   }
   for(int p=0;p<B.N;p++)if(B.smoke[p]>0){Tile(p,"91A0AEBB");var t=Center(p);Oval(t.X,t.Y,cell*.58,cell*.53,"759BA6B5");}
    if(game.LinkLive){
     string f=game.J.faction;
     FieldPiece(game.J.relay,f=="Remade"?2:f=="Convergence"?3:f=="Star Spiders"?4:5,"SOS "+game.J.relayHP,red);
    }
    foreach(var z in game.Pack.Where(v=>v.unseen&&v.marker>=0))Marker(z.marker,z.tracked>=O.clock?"PING":"?",amber);
   }
   var enemy=game.SeenAt(hover);
   if(enemy!=null&&enemy.Vehicle&&enemy.enemy){
    for(int p=0;p<B.N;p++)if(!B.Solid(p)&&game.ReactionZone(enemy,p))Tile(p,"2BF94D43");
   }else if(enemy!=null&&enemy.enemy)foreach(int p in game.Danger(enemy))Tile(p,"49F94D43","5BFF9E71");
   if(game.Field){
    if(game.FindPlans()>=0)FieldPiece(O.job.data,1,"DATA","CEABFF");
    if(!O.cache)FieldPiece(O.job.cache,0,"+"+O.job.salvage+" LP",amber);
    if(O.core>=0)Marker(O.core,"RECOVER",mint);
    for(int i=O.job.progress;i<O.job.points.Length;i++){
     int cellId=O.job.points[i];Point t=Center(cellId);
     Tile(cellId,"5530D5CC",mint,2);
     Image(game.BossStage?"bomb.png":O.job.kind=="Rescue"?"settler.png":O.job.kind=="Recover"?"pod.png":O.job.kind=="Demolish"?"bomb.png":"relay.png",t.X-cell*.46,t.Y-cell*.5,cell*.92,cell);
     Marker(cellId-B.W,(i==0?"A   ":"B   ")+game.Verb.ToUpperInvariant(),i==O.job.progress?mint:soft);
    }
    if(deploy){
     var starts=new HashSet<int>();
     int n=game.m.entries.Length;
     for(int i=0;i<Math.Min(game.WaveSize,n);i++){
      if(O.number==20||O.job.distress.enabled)starts.Add(i);
      if(O.job.patrol.enabled)starts.Add((1+i)%n);
      if(O.job.response.enabled)starts.Add((2+i)%n);
     }
     foreach(int i in starts)Marker(game.PointAt(game.m.entries[i]),"IN",red);
    }
    if(game.Defense)Marker(mark-B.W,O.number==20?"HOLD PORT":"HOLD",amber);
   }else if(game.ReturnDrop){
    for(int i=0;i<2;i++){
     int p=game.Relay(i);var q=Center(p);
     Tile(p,"3316252A",O.offline[i]?mint:amber,2);
     d.PushOpacity(O.offline[i]?.4:1);
     Image("relay.png",q.X-cell*.46,q.Y-cell*.43,cell*.92,cell*.86);d.Pop();
     Marker(p-B.W,(i==0?"A":"B")+(O.offline[i]?"   OFF":O.wave[i]?"   LIVE":"   R"+Dossier.wave[i]),O.offline[i]?mint:amber);
    }
    if(O.core>=0){Tile(O.core,"6690FFF0",mint,3);Marker(O.core,"DATA",mint);}
    if(T.winch)Marker(game.ConsolePos,"SALVAGED",soft);
   }else if(game.Inside){
    if(!O.triggered){
     for(int p=0;p<B.N;p++)if(B.title[p]=="Vault terminal")Tile(p,"208AF7F5",mint);
     Marker(game.ConsolePos,"LINK "+O.download+"/2",mint);
     if(!O.reinforced){Marker(game.PointAt(game.m.entries[0]),"R4",red);Marker(game.PointAt(game.m.entries[2]),"R4",red);}
     Marker(game.PointAt(game.m.entries[1]),"TUNNEL",amber);
    }
    if(O.core>=0){
     Tile(O.core,"6690FFF0",mint,3);Marker(O.core,"CORE",mint);
    }
   }else if(!O.cache)FieldPiece(game.ConsolePos,0,"+3 LP",amber);
   if(O.strike>=0){for(int p=0;p<B.N;p++)if(B.D(p,O.strike)<=1)Tile(p,"55FF4630",red);Marker(O.strike,"IMPACT",red);}
  }
  string CurrentGoal(){
   if(game.Field)return game.ProgressText;
   if(game.ReturnDrop){
    if(!O.triggered)return "Disable relays   "+O.offline.Count(v=>v)+" / 2    •    Hostiles  "+game.Pack.Count();
    if(O.core>=0)return "Recover recorder   /   "+B.Label(O.core);
    return "Recorder   /   "+game.Squad.First(z=>z.id==O.carrier).line.last+"    •   EVAC  "+game.Squad.Count(game.Aboard)+"/"+game.Squad.Count(z=>!z.dead);
   }
   if(!game.Inside)return !O.cleared?"Clear the yard   /   Canines  "+game.Pack.Count():O.strike>=0?"Wait for the strike to land":game.Squad.Any(z=>!z.dead&&!z.Ready)?"Resolve bleeding before advancing":"Yard clear   /   Enter vault when ready";
   if(!O.triggered)return "Links  "+O.download+"/2    •    "+(O.reinforced?"Two Raptors arrived":"Two more after R3");
   if(O.core>=0)return "Recover core   /   "+B.Label(O.core);
   var carrier=game.Squad.FirstOrDefault(z=>z.id==O.carrier);
   return "Core   /   "+(carrier==null?"Missing":carrier.line.last)+"   •   "+(game.Pack.Any()?"Hostiles  "+game.Pack.Count():"On lift  "+game.Squad.Count(game.Aboard)+"/"+game.Squad.Count(z=>!z.dead));
  }
  void MissionBanner(){
   if(game.Inserting&&!deploy){
    Box(15,74,333,29,ink);Txt("COVERT   /   Sneak quietly or open fire",26,79,14,mint);
   }else if(game.Field&&!deploy&&S.round>=8){
    Box(15,74,310,28,ink,red);Txt(S.round==10?"FINAL ROUND • EVACUATE NOW":(11-S.round)+" ROUNDS LEFT • MOVE TO EVAC",28,80,14,red);
   }
   if(game.LinkLive&&O.job.alarm){
    Box(15,game.Field&&S.round>=8?144:74,333,29,ink);Txt("SOS   /   Kill caller or disable "+game.LinkName,26,S.round>=8?149:79,14,amber);
   }
   if(game.Field&&!deploy&&game.Incoming()!=""){
    Box(15,110,333,27,ink,amber);Txt("NEXT ROUND   /   "+game.Incoming(),26,115,13,amber,"bold",310);
   }
   if(game.Inside&&S.round==2&&!O.triggered){Box(15,113,338,29,ink);Txt("MENTOR   /   Two signatures closing. Link by R3.",24,118,13,amber);}
   if(game.Field||game.ReturnDrop){
    if(game.Squad.Any(z=>z.hp==0&&!z.dead)){
     Box(15,58+bh-77,310,29,ink);Txt("BLEEDING • rescue before End Turn",25,58+bh-73,14,red);
    }
    return;
   }
   Box(15,73,338,37,"F011171C");Box(15,73,4,37,O.triggered?mint:amber);
   Txt(CurrentGoal(),29,81,14,white,"bold",317);
   Hit(15,73,338,37,()=>ShowModal("ops"),"Click for the full mission orders");
   if(O.triggered&&!game.Pack.Any()&&O.core<0){Box(15,113,338,28,ink);Txt("Fill the back of the lift first. Leave a path in.",25,117,14,mint);}
   else if(O.strike>=0||game.Squad.Any(z=>!z.dead&&!z.Ready)){
    string note=game.Squad.Any(z=>!z.dead&&!z.Ready)?"BLEEDING • rescue before End Turn":"STRIKE   /   "+(O.due-O.clock)+" turns";
    Box(15,113,310,27,ink);Txt(note,26,117,14,amber);
   }
  }
  void MissionButtons(double x){
   string action=game.Field?(game.AtCache(U)&&!game.NearWork(U)&&O.core<0?"Salvage":game.MissionAction):game.ReturnDrop?(O.core>=0?"Recover":!O.triggered?"Disable":""):!game.Inside?(O.cleared?"Advance":O.cache?"":"Salvage"):O.core>=0?"Recover":!O.triggered?"Download":"";
   if(U.Mounted)action="";
   if(action=="Advance")Button(x+14,H-111,154,37,"ENTER VAULT",()=>{if(!ours)return;if(game.CanAdvance)ShowModal("advance");else Notify(CurrentGoal());},false,CurrentGoal(),ours&&game.CanAdvance);
   else if(action!=""){
    var p=game.Preview(U,action,U.pos);
    string label=(action=="Work"?game.Verb:action).ToUpperInvariant()+"  "+(action=="Work"?game.WorkAP:p.ap)+" AP";
    Button(x+14,H-111,154,37,label,()=>{if(ours)Choose(action);},false,p.Valid?p.info:p.error,ours&&p.Valid);
   }else Txt(game.Field?"LIFT   /   R10":"EVAC ZONE",x+24,H-102,14,mint,"mono");
   Button(x+175,H-111,129,37,game.Success?(game.Transfer?"TRANSFER":"EXTRACT"):"WITHDRAW",()=>{if(game.CanLift)ShowModal("lift");else Notify("Move a conscious clone onto the mint evac zone");},false,"Only clones on the marked zone will leave",game.CanLift);
  }
  void MissionDialog(){
   bool ops=modal=="ops",advance=modal=="advance";
   double w=735,h=ops?525:355,x=(W-w)/2,y=(H-h)/2;
   Box(0,0,W,H,"C10A0F15");Box(x,y,w,h,panel,line);Box(x,y,w,4,ops||advance||game.Success?amber:red);
   Txt(ops?"MISSION ORDERS":advance?"BREACH THE VAULT?":game.Success?"CONFIRM EXTRACTION":"WITHDRAW   /   MISSION FAILURE",x+26,y+21,25,white,"title");
   Button(x+w-108,y+18,83,35,"CLOSE",Cancel);
   if(ops){
    Txt(CurrentGoal(),x+28,y+81,19,mint);
    string detail=game.Field?game.TaskText+(game.TestSite?"  "+game.Requirement+".":""):game.ReturnDrop?"Disable both relays with an adjacent two-action technical Control test. A live relay calls a Raptor at the end of its marked round. The second operator takes the recorder. Recover it beside a fallen carrier.":!game.Inside?"Clear all twelve Canines. The optional winch is marked +3 LP. Stand beside it to tag it before entering the vault. You can keep taking turns in the cleared yard.":!O.triggered?"Stand beside any cyan console tile. Each Download requires two AP and a technical Control success. The Tech adds one die plus one with the kit. Finish before round four or two Raptors enter.":"The carrier wears a C marker. If downed, the core drops. Recover it from the same or an adjacent square for one AP. Kill every Remade and bring the carrier to the southwest lift.";
    Txt(detail,x+28,y+123,17,white,"normal",677,false,true);
    Txt(game.Field?Intel+"  •  "+Alarm:game.ReturnDrop?"Return the recorder and a survivor to the southern zone. Leaving threats alive is allowed. Clearing all of them earns an additional 3 LP.":"Move survivors onto the mint zone to extract. Anyone outside stays behind. Leaving without the core or with enemies alive counts as failure.",x+28,y+213,15,soft,"normal",675,false,true);
    Txt(game.FindPlans()>=0?"Purple research data (2 AP). Win and extract the carrier. Amber supplies cost 1 AP and can also be taken.":game.Field?"Optional salvage • stand beside the amber LP marker, choose Salvage for 1 AP and win. All survivors must be in the mint zone to leave.":O.turret?"Tech gets one extra action per round for setup or packing. Sentries fire at the nearest visible enemy within 12 at round end. Pack before entering the vault.":"Hover a hostile for its melee range and rush lanes.",x+28,y+290,16,soft,"normal",672,false,true);
    Txt(!Support?"ORBITAL BLACKOUT   /   UNDERGROUND":"COMMAND   /   "+(game.Leader==null?"—":game.Leader.name)+"     "+O.lp+" LP    "+O.allowance+" SP",x+28,y+355,16,amber,"mono");
    Txt(game.Field&&!Support?"Support unavailable here. Hover a hostile for melee range and rush lanes.":game.Inside?"Talons bypass armour. Pounce stuns. Thick Hide cancels damage on 5–6.":"Strike spends 5 LP and 5 SP, even on failure. Two Command successes. Impact in d2 turns for 3d6 at the target cell and d6 splash within one.",x+28,y+385,15,white,"normal",675,false,true);
    if(ours){
     if(Support){
      Button(x+28,y+454,192,42,"STRIKE   /   2 AP",()=>{Cancel();if(game.Leader!=null)Select(S.units.IndexOf(game.Leader));Choose("Strike");});
      if(game.Field)Button(x+231,y+454,267,42,O.job.supply?"POD USED":"RESUPPLY   /   3 LP + 3 SP",()=>{Cancel();Choose("Supply");});else if(!game.ReturnDrop&&!O.cache)Button(x+231,y+454,165,42,"SALVAGE   /   1 AP",()=>{Cancel();Choose("Salvage");});
     }
    }
   }else{
    if(advance){
     Txt("The yard will close behind you. The lift takes every surviving clone. Wounds, Stress, ammunition and gear carry into the vault.",x+28,y+91,19,white,"normal",650,false,true);
     if(game.Guns.Any())Txt("Deployed sentries stay behind. Pack them before entering.",x+28,y+162,16,red);
     Txt(O.cache?"Salvage tagged. Return alive to collect it.":"Winch untagged. For +3 LP, cancel and use Orders → Salvage first.",x+28,y+196,17,amber);
    }else{
     string names=string.Join(", ",game.Squad.Where(z=>!z.dead&&!game.Aboard(z)).Select(z=>z.name));
     Txt(game.Field?"On lift   "+game.Squad.Count(game.Aboard)+"   /   "+game.ProgressText:"On lift   "+game.Squad.Count(game.Aboard)+(game.ReturnDrop?"     /     Recorder   ":"     /     Core   ")+(game.CoreAboard?"aboard":"missing")+"     /     Active hostiles   "+game.Pack.Count(),x+28,y+83,18,white);
     Txt(names==""?"All living clones are on the lift.":"Left behind   "+names,x+28,y+133,17,names==""?mint:red,"bold",670,false,true);
     Txt(game.Field&&game.Success?game.Transfer?"Advance to "+game.maps[O.job.next.site].name+". Pack sentries first. Anyone outside is lost.":"Assignment secured. Everyone outside the zone will be left behind.":game.Success&&game.ReturnDrop?"Recorder secured. Anyone outside the evacuation zone will be left behind.":game.Success?"Core secured. No active Remade. The lift will depart immediately.":"This ends the assignment as a failure. The lift will not return.",x+28,y+212,17,amber,"normal",669,false,true);
    }
    Button(x+28,y+h-71,155,43,"CANCEL",Cancel);
    Button(x+w-270,y+h-71,242,43,advance?"ENTER VAULT":game.Success?(game.Transfer?"NEXT MAP":"DEPART NOW"):"ACCEPT FAILURE",()=>{
     modal="";pending=null;flash=null;
     if(advance)game.EnterVault();else game.Resolve(false);
     Home();Select(S.selected);Save("auto");
    },true);
   }
  }
 }
}
