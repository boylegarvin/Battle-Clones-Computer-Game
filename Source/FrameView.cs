using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
namespace BattleClones {
 public partial class Table {
  // Optional equipment trial. The executable selects its own save directory
  // before constructing Table so normal patrol and tutorial records stay intact.
  bool suitTrials;
  public void SuitTrials(){
   suitTrials=true;
   New(2);T.research=Game.Projects.Length;
   game.Commission(false);game.Recommend();O.screen="kit";bio=0;
   game.SelectSuit(0,Rig.Hammer);game.SelectSuit(1,Rig.Medic);
  }
  void LoadFrames(){
   var sheet=art["frames.png"];int w=sheet.PixelWidth/2,h=sheet.PixelHeight/2;
   for(int j=0;j<4;j++){
    var sprite=new CroppedBitmap(sheet,new Int32Rect(j%2*w,j/2*h,w,h));
    sprite.Freeze();art["rig"+(j+1)]=sprite;
   }
  }
  void FrameCatalogue(double x){
   Txt("UCMC   /   PROJECT 07     •     "+(game.Online(Game.Frames)?"OPERATIONAL":"LOCKED"),x+26,89,14,game.Online(Game.Frames)?mint:amber,"mono");
   Txt("Battleframe Fabrication",x+25,112,28,white,"title");
   Txt("Outdoor drops • any role • two suits per squad • replaces sidearm",x+26,151,15,soft,"normal",551);
   for(int j=1;j<=4;j++){
    double y=187+(j-1)*115;
    Box(x+21,y,562,106,dark);Box(x+21,y,3,106,Rig.Accent[j]);
    Image("rig"+j,x+28,y+3,99,99);
    Txt(Rig.Name[j],x+138,y+9,19,Rig.Accent[j],"title");
    Txt("+"+Rig.Health[j]+" HP    "+Rig.Rating[j]+" ARM    "+Rig.Cost[j]+" LP",x+367,y+12,14,white,"mono");
    Txt(Rig.Systems[j],x+138,y+39,15,soft,"normal",425,false,true);
   }
  }
  void ArmourChoices(int i){
   double x=W/2-549,y=H/2-330;
   int active=O.frames[i];string block=game.SuitBlock(i);
   var l=T.seats[i].line;bool heavy=l.role=="Heavy",sniper=l.role=="Sniper";
   Box(0,0,W,H,"DF060A10");Box(x,y,1098,660,panel,line);Box(x,y,1098,4,amber);
   Txt("ARMOUR    /    "+Game.Name(l),x+26,y+22,25,white,"title",642);
   Txt(game.Suits+" / 2 SUITS    •    "+O.lp+" LP",x+707,y+28,17,mint,"mono");
   Button(x+975,y+17,98,39,"CLOSE",Cancel);
   bool plain=active==0&&!O.wraith[i]&&!O.shells[i];
   Button(x+26,y+76,254,49,plain?"STANDARD    /    ON":"STANDARD    /    FREE",()=>{game.SelectSuit(i,0);Cancel();},false,"Remove special armour",plain);
   if(heavy||sniper){
    bool selected=O.wraith[i]||O.shells[i];
    Button(x+292,y+76,280,49,(heavy?"TORTOISE":"WRAITH")+"    /    "+(!game.Online(Game.Armour)?"LOCKED":selected?"ON":"1 LP"),()=>{
     if(!game.Online(Game.Armour)){Notify("Requires Advanced Armour");return;}
     game.SelectSuit(i,0);O.wraith[i]=sniper;O.shells[i]=heavy;Cancel();
    },false,heavy?"Negate hits on 5–6 • louder steps":"Extra movement and one stealth die",selected);
   }
   Txt("POWERED INFANTRY",x+26,y+149,17,amber,"mono");
   Txt(block==""?"Outdoor issue   /   Any role   /   Replaces armour and sidearm":block,x+246,y+149,16,block==""?soft:amber,"normal",820);
   for(int j=1;j<=4;j++){
    int id=j;double left=x+26+(j-1)*265,top=y+183;
    bool selected=active==id,hot=new Rect(left,top,251,421).Contains(pointer);
    string accent=Rig.Accent[id];
    Box(left,top,251,421,selected?"23363D":hot?"25313B":"111A21",selected||hot?accent:line,selected?2:1);
    Box(left,top,251,3,accent);
    Txt(Rig.Specialty[id].ToUpperInvariant(),left+14,top+14,14,accent,"mono");
    Txt(Rig.Cost[id]+" LP",left+188,top+14,16,white,"mono");
    Image("rig"+id,left+36,top+39,179,179);
    Txt(Rig.Name[id],left+14,top+222,22,white,"title");
    Txt("+"+Rig.Health[id]+" HP   /   "+Rig.Rating[id]+" ARMOUR",left+15,top+251,14,accent,"mono");
    Txt(Rig.Systems[id],left+15,top+277,14,soft,"normal",221,false,true);
    Box(left+13,top+369,225,39,selected?accent:hot?"354653":"202F3A");
    Txt(selected?"EQUIPPED":block==""?"EQUIP   ›":game.Online(Game.Frames)?"UNAVAILABLE":"LOCKED",left+125,top+378,15,selected?ink:block==""?white:soft,"bold",208,true);
    Hit(left,top,251,421,()=>{if(game.SelectSuit(i,id))Cancel();else Notify(game.SuitBlock(i));},block);
   }
   Txt("Armour X/Y reduces damage by X, or blocks the hit on a roll of Y or higher. Suits cannot board the APC.",x+26,y+621,15,soft,"normal",1034);
  }
 }
}
