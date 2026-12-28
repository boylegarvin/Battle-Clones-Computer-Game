using System;
using System.Linq;
using System.Windows.Input;
namespace BattleClones {
 public partial class Table {
  int focusName=-1;
  bool overwrite;
  Seat[] original;
  Random names;
  void BuildCompany(){
   bio=0;focusName=-1;original=Game.Copy(T.seats);
   names=new Random(S.seed^61731);O.screen="builder";
  }
  void RollName(int index){
   var l=T.seats[index].line;
   do{
    l.first=Dossier.newFirst[names.Next(Dossier.newFirst.Length)];
    l.last=Dossier.newLast[names.Next(Dossier.newLast.Length)];
   }while(T.seats.Any(a=>a.line!=l&&Game.Name(a.line)==Game.Name(l)));
   focusName=-1;
  }
  void CommissionCrew(bool quick,bool heavy=false){
   if(quick)T.seats=Game.Copy(original);
   foreach(var a in T.seats){
    var l=a.line;l.first=l.first.Trim();l.last=l.last.Trim();
    if(!Game.ValidStats(l.stats)){bio=Array.IndexOf(T.seats,a);Notify("Assign all eight dice before continuing");return;}
    if(l.first==""||l.last==""){
     bio=Array.IndexOf(T.seats,a);EditName(l.first==""?0:1);Notify("Enter both names or roll a name");return;
    }
   }
   focusName=-1;bio=0;
   if(!game.Campaign)game.Commission(false,heavy:heavy);else O.screen="course";
   game.Recommend();
  }
  void EditName(int index){focusName=index;overwrite=true;Focus();InvalidateVisual();}
  void EnterText(string text){
   if(focusName<0)return;
   var l=T.seats[bio].line;string value=focusName==0?l.first:l.last;
   foreach(char c in text){
    if(!char.IsLetter(c)&&c!=' '&&c!='-'&&c!='\''&&c!='’')continue;
    if(overwrite)value="";
    overwrite=false;
    if(value.Length<13)value+=c;
   }
   if(focusName==0)l.first=value;else l.last=value;
   InvalidateVisual();
  }
  protected override void OnTextInput(TextCompositionEventArgs e){
   if(O.screen=="builder"&&modal==""&&focusName>=0){EnterText(e.Text);e.Handled=true;}else base.OnTextInput(e);
  }
  void NameKey(KeyEventArgs e){
   var k=e.Key;var l=T.seats[bio].line;
   if(k==Key.Tab){EditName(focusName==0?1:0);}
   else if(k==Key.Escape||k==Key.Enter)focusName=-1;
   else if(focusName<0)return;
   else if(k==Key.Delete||k==Key.Back){
    var text=focusName==0?l.first:l.last;
    text=overwrite||k==Key.Delete||text.Length==0?"":text.Substring(0,text.Length-1);overwrite=false;
    if(focusName==0)l.first=text;else l.last=text;
   }else if(k==Key.A&&(Keyboard.Modifiers&ModifierKeys.Control)!=0)overwrite=true;
   else e.Handled=false;
   InvalidateVisual();
  }
  int[] newStats;
  void StatPanel(double x,double y,int[] stats){
   int remaining=8-stats.Sum();
   Txt("ATTRIBUTES    /    "+remaining+" UNASSIGNED    •    2–4 DICE EACH",x,y,15,remaining==0?mint:amber,"mono");
   for(int i=0;i<3;i++){
    int j=i;double left=x+192*i;
    Txt(new[]{"Combat","Control","Command"}[i],left,y+26,15);
    Button(left,y+52,46,38,"−",()=>{focusName=-1;if(stats[j]>2)stats[j]--;else Notify("Minimum 2 dice");});
    Txt(stats[i].ToString(),left+73,y+58,19,amber,"mono");
    Button(left+111,y+52,46,38,"+",()=>{focusName=-1;if(stats.Sum()<8&&stats[j]<4)stats[j]++;else Notify("Remove a die first • maximum 4");});
   }
  }
  void Builder(){
   double x=W-620;
   Box(0,0,W,68,dark);Image("title.png",26,21,239,22);Txt("2",274,15,28,amber,"title");
   Txt("NEW CAMPAIGN    /    "+O.ship.ToUpperInvariant(),326,23,17,white,"mono");
   Button(W-197,14,165,40,"FIELD GUIDE",()=>ShowModal("help"));
   Txt("Build your squad",32,90,36,white,"title");
   Txt("Select a clone to edit. You can assign the same role more than once.",34,139,16,soft,"normal",x-52);
   for(int i=0;i<6;i++){
    int n=i;var a=T.seats[i];var p=a.line;double t=182+i*74;
    Box(32,t,x-56,66,bio==i?"303A40":panel,bio==i?amber:line);
    Portrait(new Unit{role=p.role,line=p},35,t+3,62,60);
    Txt("0"+(i+1),112,t+20,17,bio==i?amber:soft,"mono");
    Txt(Game.Name(p),156,t+8,18,white,"bold",x-345);
    Txt(p.role.ToUpperInvariant()+"    /    "+a.hp+" HP",156,t+36,14,mint,"mono");
    Txt("CMB "+p.stats[0]+"   CTL "+p.stats[1]+"   CMD "+p.stats[2],x-226,t+23,14,soft,"mono");
    Hit(32,t,x-56,66,()=>{focusName=-1;bio=n;});
   }
   var l=T.seats[bio].line;
   Box(x,68,620,H-171,panel);Cover("clonegearingup.jpg",x,68,620,146);
   Shade(x,68,620,146,"281A2229","FF1A2229",90);
   Portrait(new Unit{role=l.role,line=l},x+28,92,94,103);
   Txt("PERSONNEL    /    0"+(bio+1),x+145,114,16,amber,"mono");
   Txt(l.role,x+145,142,32,white,"title");
   x+=28;
   for(int i=0;i<2;i++){
    int n=i;double xx=x+216*i;bool active=i==focusName;
    Txt(i==0?"FIRST NAME":"LAST NAME",xx,222,14,active?amber:soft,"mono");
    Box(xx,248,202,46,active&&overwrite?"365363":ink,active?amber:line);
    Txt((i==0?l.first:l.last)+(active&&!overwrite?"|":""),xx+11,258,17,white,"normal",181);
    Hit(xx,248,202,46,()=>EditName(n));
   }
   Button(x+432,248,130,46,"ROLL NAME",()=>RollName(bio));
   Txt("Click a name to replace it. Tab switches fields. Up to 13 characters each.",x,305,14,soft,"normal");
   Txt("SPECIALIST ROLE",x,356,15,mint,"mono");
   for(int i=0;i<Game.Roles.Length;i++){
    string role=Game.Roles[i];Button(x+i*114,382,106,44,role.ToUpperInvariant(),()=>{game.SetRole(bio,role);focusName=-1;},false,"",l.role==role);
   }
   string[] notes={"Assault rifle specialist. Reroll a failed combat roll once per level each encounter. Carries four grenades.","Carry ten Stimgel packs. Heal in one action. Stabilizing a bleeding clone takes two.","Technical training adds a Control die. Choose a kit for another die or a portable sentry for covering fire.","Fire heavy weapons without penalty. Throw grenades with an extra die. Tortoise armour costs 1 LP.","Aimed shots hit harder. Deadly Focus rerolls misses once per encounter. Auto pistol included."};
   Txt(notes[Array.IndexOf(Game.Roles,l.role)],x,452,17,white,"normal",552,false,true);
   Line(x,519,x+562,519,line);
   StatPanel(x,531,l.stats);
   Line(32,H-104,W-30,H-104,line);
   Button(32,H-80,129,46,"BACK",()=>New());
   Button(177,H-80,192,46,"ROLL ALL NAMES",()=>{for(int i=0;i<6;i++)RollName(i);});
   Button(385,H-80,200,46,"HEAVY CONTACT",()=>CommissionCrew(false,true),false,"Use this squad • open with an APC against a Shock Tank at Kestrel");
   Button(W-532,H-80,229,46,"QUICK START   /   DEFAULT",()=>CommissionCrew(true),false,"Use the original squad");
   Button(W-287,H-82,256,50,"USE MY SQUAD   ›",()=>CommissionCrew(false),true);
  }
 }
}
