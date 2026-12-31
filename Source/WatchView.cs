using System;
using System.Linq;
using System.Windows;

namespace BattleClones {
 public partial class Table {
  int signing=-1,serviceIndex,decisionIndex;
  string DeckArt(string department){
   switch(department){
    case "Galley":case "Discipline":return "cloneseatingsupper.jpg";
    case "Medical":case "Memory":return "memorywall1.jpg";
    case "Supply":case "Engineering":return "clonegearingup.jpg";
    case "Research":case "Signals":return "mentor.jpg";
    default:return "mentorclasscruiser.jpg";
   }
  }
  void IncidentView(){
   var done=T.decisions.LastOrDefault(r=>r.number==O.number);
   int id=done!=null?done.card:game.Incident;
   if(id<0){Cancel();return;}
   var card=Game.Deck[id];
   double x=W/2-491,y=H/2-267,a=x+339;
   Box(0,0,W,H,"D2070C11");Box(x,y,982,534,panel,line);
   Cover(DeckArt(card.dept),x,y,310,534);
   Shade(x,y+215,310,319,"00081016","FF081016",90);
   Box(x,y,982,4,amber);
   Txt("MENTOR    /    "+Mentor.ToUpperInvariant(),x+22,y+366,16,mint,"mono");
   Txt("“"+game.Voice(card.dept)+"”",x+22,y+398,19,white,"normal",270,false,true);
   Txt("SHIP INCIDENT    /    "+card.dept.ToUpperInvariant()+"    /    DROP "+O.number.ToString("00"),a,y+27,16,mint,"mono");
   Txt(card.title,a,y+58,34,white,"title",610);
   Txt(done==null?game.SceneText(id):done.scene,a,y+113,18,soft,"normal",595,false,true);
   if(done!=null){
    Box(a,y+220,605,176,ink);Box(a,y+220,4,176,mint);
    Txt("LOGGED   /   "+done.order.ToUpperInvariant(),a+18,y+237,16,mint,"mono",570);
    Txt(done.after,a+18,y+270,18,white,"normal",560,false,true);
    Txt(done.effects,a+18,y+353,16,amber,"bold",568);
    Button(a+343,y+451,262,49,"RETURN TO CREW",Cancel,true);return;
   }
   for(int j=0;j<2;j++){
    int k=j;var offer=card.choices[j];string unavailable=game.Refusal(offer);
    double top=y+214+91*j;bool on=signing==j;
    bool hover=new Rect(a,top,605,81).Contains(pointer);
    Box(a,top,605,81,on?"314344":hover?"27343D":ink,on?mint:line);
    Box(a,top,4,81,on?mint:line);
    Txt((char)('A'+j)+"  /",a+16,top+14,16,on?mint:soft,"mono");
    Txt(offer.label,a+65,top+10,19,unavailable==""?white:soft,"bold",325);
    bool waste=game.Recovery(offer)=="No recovery needed";
    Txt(game.PreviewOrder(offer),a+65,top+44,16,unavailable!=""?soft:waste?red:amber,"normal",520);
    if(unavailable=="")Hit(a,top,605,81,()=>signing=k);
    else Txt(unavailable,a+370,top+14,14,red,"bold",225);
   }
   Txt(O.lp+" LP   /   "+T.spare+" SPARES     •     Deferred orders expire at launch.",a,y+406,14,soft,"mono");
   Button(a,y+451,152,49,"LATER",Cancel);
   if(signing>=0)Button(a+335,y+451,270,49,"CONFIRM ORDER   ›",()=>{
    if(game.Respond(signing)){signing=-1;Save("auto");}
   },true);
   else Txt("Select an order to confirm",a+381,y+466,16,soft,"normal");
  }
  void ServiceNav(bool records){
   bool end=T.ending!="";
   Line(30,H-98,W-30,H-98,line);
   Button(30,H-76,211,46,"SERVICE RECORDS",()=>O.screen="muster",false,"",records);
   Button(254,H-76,179,46,"SHIP’S LOG",()=>{decisionIndex=T.decisions.Count-1;O.screen="decisions";},false,"",!records);
   Button(W-294,H-78,264,49,end?"TOUR RESULTS":"RETURN TO CREW",()=>O.screen=end?"ending":"bay",true);
  }
  void Decisions(){
   Txt("Ship’s log",30,26,36,white,"title");
   Txt(O.ship.ToUpperInvariant()+"   /   "+Mentor.ToUpperInvariant(),32,81,16,mint,"mono");
   if(T.decisions.Count==0){
    Cover("mentorclasscruiser.jpg",30,131,W-60,H-256);
    Shade(30,131,W-60,H-256,"E40B1015","090B1015",0);
    Txt("No orders logged yet.",61,202,26,white,"title");
    Txt("Watch for Ship Incident on the crew screen between assignments.",63,254,18,white,"normal",357,false,true);
   }else{
    decisionIndex=Math.Max(0,Math.Min(T.decisions.Count-1,decisionIndex));
    for(int i=0;i<T.decisions.Count;i++){
     int n=i;var q=T.decisions[i];double y=123+i*63;
     Box(30,y,407,56,n==decisionIndex?"314044":panel,n==decisionIndex?amber:line);
     Txt(q.number.ToString("00"),47,y+16,17,amber,"mono");
     Txt(Game.Deck[q.card].title,93,y+14,18,white,"bold",330);
     Hit(30,y,407,56,()=>decisionIndex=n);
    }
    var v=T.decisions[decisionIndex];var card=Game.Deck[v.card];
    double a=465,w=W-a-30;
    Box(a,32,w,H-151,panel);
    Cover(DeckArt(card.dept),a,32,w,233);Shade(a,70,w,195,"001A2229","FF1A2229",90);
    Txt("DROP "+v.number.ToString("00")+"    /    "+card.dept.ToUpperInvariant(),a+25,186,16,mint,"mono");
    Txt(card.title,a+24,214,33,white,"title");
    Txt(v.scene,a+26,274,19,white,"normal",w-60,false,true);
    Line(a+26,380,W-56,380,line);Txt(v.order,a+26,402,26,amber,"title");
    Txt(v.after,a+26,460,19,white,"normal",w-60,false,true);
    Txt(v.effects,a+26,561,17,mint,"mono",w-65,false,true);
   }
   ServiceNav(false);
  }
  void TourResults(){
   double w=W-732,x=w+29;
   bool victory=T.ending=="Tour complete";
   Cover(victory?"cloneseatingsupper.jpg":"memorywall2.jpg",0,68,w,H-68);
   Shade(0,68,w,170,"C5081016","00081016",90);
   Shade(0,H-481,w,481,"00081016","FF081016",90);
   Txt("UCMC    /    END OF WATCH",32,100,17,mint,"mono");
   Txt(T.ending,30,134,39,white,"title",w-45);
   Txt("MENTOR    /    "+Mentor.ToUpperInvariant(),32,H-303,16,amber,"mono");
   Txt("“"+game.Voice(victory?"home":"lost")+"”",31,H-269,22,white,"normal",w-70,false,true);
   Txt(game.Closing(),32,H-181,17,white,"normal",w-72,false,true);
   Track(32,H-62,w-68);
   Box(w,68,W-w,H-68,panel);Box(w,68,4,H-68,victory?mint:red);
   Txt("SERVICE RATING",x,96,16,mint,"mono");
   Txt(game.Grade,x,119,34,white,"title");Txt(game.Rating+" PTS",x+512,119,29,amber,"title");
   Txt(T.won+" wins × 5   +   "+game.Bonuses+" bonuses × 2   +   "+game.Originals+" original lines   −   "+game.LostBodies+" lost",x,168,15,soft,"mono");
   Line(x,201,W-30,201,line);
   string[] labels={"WON","FAILED","OBJECTIVES","PROJECTS","DECANTS","SPARES"};
   int[] data={T.won,T.failed,T.journal.Sum(e=>e.crew.Sum(v=>v.objectives)),T.research,T.decants,T.spare};
   for(int i=0;i<6;i++){
    double col=x+111*i;
    Txt(labels[i],col,220,14,soft,"mono");Txt(data[i].ToString(),col,242,27,white,"title");
   }
   Txt("HOSTILES KILLED    /    "+T.journal.Sum(e=>e.kills),x,303,16,amber,"mono");
   for(int i=0;i<4;i++){
    string name=game.front.forces[i];int kills=T.journal.Where(e=>e.faction==name).Sum(e=>e.kills);
    double col=x+i*167;
    Txt(name,col,340,16,white,"bold");Txt(kills.ToString(),col,367,22,mint,"title");
   }
   Line(x,410,W-30,410,line);
   int dead=T.journal.Sum(e=>e.crew.Count(v=>v.status=="KIA"));
   Txt("PERSONNEL",x,430,15,soft,"mono");
   Txt(dead+" KIA    /    "+(game.LostBodies-dead)+" left behind    /    "+game.ReadyCount+" active",x+141,426,17,white);
   Txt("LOGISTICS",x,468,15,soft,"mono");Txt(game.Expenses+" LP spent    /    "+O.lp+" LP remaining",x+141,464,17,white);
   Txt("BONUSES",x,506,15,soft,"mono");Txt(T.journal.Sum(e=>e.caches)+" caches    /    "+T.journal.Count(e=>e.data)+" research recoveries",x+141,502,17,white);
   Button(x,562,207,46,"SERVICE RECORDS   ›",()=>{serviceIndex=0;O.screen="muster";},true);
   Button(x+220,562,168,46,"SHIP’S LOG",()=>{decisionIndex=T.decisions.Count-1;O.screen="decisions";});
   Button(x+401,562,169,46,"MEMORY WALL",()=>{page=T.journal.Count-1;ledgerPage=0;O.screen="archive";});
   Line(x,H-105,W-30,H-105,line);
   if(T.archive.Count>0)Button(x,H-82,207,46,"CONTACT FILES",()=>{contact=0;O.screen="contacts";});
   Button(W-257,H-82,226,46,"NEW WATCH",Proceed);
  }
  void Ribbon(int i,double x,double y){
   string[] field={"8A3440","D8E4E5","2E7D70","5C5084","92552B","48668D","A82939"};
   string[] stripe={"E7DAB8","B02032","FFCD70","F2DFBD","181C23","BECFE1","FDC368"};
   Box(x-1,y-1,47,22,"070D11");Box(x,y,45,20,field[i]);
   for(int k=0;k<=i%3;k++)Box(x+19-i%3*6+k*12,y,6,20,stripe[i]);
   Box(x+2,y,2,20,stripe[i]);Box(x+41,y,2,20,stripe[i]);
   for(int k=1;k<20;k+=3)Box(x,y+k,45,1,"44071015");
   Box(x,y,45,2,"70FFFFFF");
  }
  void Muster(){
   var all=game.Lines.ToArray();
   serviceIndex=Math.Max(0,Math.Min(all.Length-1,serviceIndex));
   int start=serviceIndex/6*6;
   Txt("Service records",30,25,36,white,"title");
   Txt(O.ship.ToUpperInvariant()+"    /    "+T.journal.Count+" OF 20",32,78,16,mint,"mono");
   for(int n=start;n<Math.Min(start+6,all.Length);n++){
    int slot=n;var seat=all[n];var p=seat.line;double y=117+79*(n-start);
    Box(30,y,411,70,n==serviceIndex?"304044":panel,n==serviceIndex?amber:line);
    Portrait(new Unit{line=p,role=p.role},34,y+3,65,63);
    Txt(Game.Name(p),109,y+8,18,white,"bold",316);
    Txt(p.role.ToUpperInvariant()+"   /   "+(seat.ended?"LINE ENDED":seat.lost?"BODY LOST":p.drops+" DROPS"),109,y+39,15,seat.lost?red:mint,"mono");
    Hit(30,y,411,70,()=>serviceIndex=slot);
   }
   if(start>0)Button(30,593,188,39,"‹    PREVIOUS",()=>serviceIndex=start-6);
   if(all.Length>start+6)Button(235,593,206,39,"ENDED LINES    ›",()=>serviceIndex=start+6);
   var a=all[serviceIndex];var l=a.line;
   double x=465,w=W-x-30;
   Box(x,32,w,H-150,panel);
   Cover(a.lost?"memorywall2.jpg":"clonegearingup.jpg",x,32,w,146);
   Shade(x,32,w,146,"FF0A1217","260A1217",0);
   Shade(x,105,w,73,"001A2229","FF1A2229",90);
   Txt("UCMC    /    "+l.role.ToUpperInvariant()+"    /    LEVEL "+l.level+"    /    "+l.XP+" XP",x+24,51,16,mint,"mono");
   Txt(Game.Name(l),x+22,79,33,white,"title",w-43);
   Txt(l.feats.Count==0?"No feats assigned":string.Join("    /    ",l.feats),x+24,129,16,white);
   string[] header={"DROPS","WINS","KILLS","OBJECTIVES","STABILIZED","REPLACEMENTS"};
   int[] values={l.drops,l.wins,l.kills,l.objectives,l.stabilized,l.iteration-1};
   for(int i=0;i<6;i++){
    double u=x+25+(w-42)*i/6;Txt(header[i],u,187,14,soft,"mono");Txt(values[i].ToString(),u,210,27,white,"title");
   }
   Line(x+24,256,W-56,256,line);
   var medals=game.Honours(a).ToArray();
   Txt("COMMENDATIONS    /    "+medals.Length,x+24,271,16,amber,"mono");
   Txt(l.spiders+" SPIDERS    /    "+l.tierKills+" TIER 2    /    "+a.losses+" LOST",x+w-369,271,14,soft,"mono");
   for(int i=0;i<Game.Medals.Length;i++){
    double u=x+25+i%2*(w-45)/2,y=309+i/2*43;bool earned=medals.Contains(i);
    if(earned)Ribbon(i,u,y);else Box(u,y,45,19,ink,line);
    Txt(Game.Medals[i],u+59,y-7,16,earned?white:soft);
    Txt(Game.Citations[i],u+59,y+13,13,earned?mint:soft,"normal",(w-45)/2-65);
   }
   Line(x+24,487,W-56,487,line);
   Txt((T.ending==""?"SERVICE NOTE":"EPILOGUE")+"    /    "+l.token,x+25,503,15,amber,"mono",w-48);
   Txt(game.Biography(a),x+25,538,18,white,"normal",w-55,false,true);
   ServiceNav(true);
  }
 }
}
