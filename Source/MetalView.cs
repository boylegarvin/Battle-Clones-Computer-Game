using System;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
namespace BattleClones {
 public partial class Table {
  bool metalTrial;
  int foe;
  public void MetalTrials(){
   New(47);metalTrial=true;foe=Array.IndexOf(Game.Adversaries,"SiegeWalker");T.research=Game.Projects.Length;
   game.Commission(false,heavy:true);game.TrialEnemy(foe);game.Recommend();O.screen="kit";
   game.Requisition("Goliath");bio=0;
  }
  void MetalArt(){
   Slice("machines53",new[]{"MBT","Manticore","Goliath","SiegeWalker"},new[]{0,628,1254},627);
   Slice("troops53",new[]{"Crab","Guard","Scorcher","Choir"},new[]{0,576,1254},635);
   Slice("giants53",new[]{"Titan","Matriarch","SiegeBeast","Warframe","Engine","Colossus"},new[]{0,453,959,1536},512);
  }
  void Slice(string name,string[] keys,int[] rows,int mid){
   var sheet=art[name+".png"];
   for(int i=0;i<keys.Length;i++){
    int r=i/2,x=i%2*mid;
    var crop=new CroppedBitmap(sheet,new Int32Rect(x,rows[r],x==0?mid:sheet.PixelWidth-mid,rows[r+1]-rows[r]));
    crop.Freeze();art[keys[i]+".png"]=crop;
   }
  }
  static string[] assetName={"Combat APC","Battle Tank","Manticore","Goliath"};
  static string[] assetRole={"TRANSPORT","MAIN BATTLE TANK","ASSAULT WALKER","SIEGE WALKER"};
  static string[] loadouts={
   "Autocannon • range 20\nSalvo fires six rounds for +1 die. Passengers may board beside the hull.",
   "Shock cannon • range 30\n2d6 and stun, once per round. Coaxial MG fires a six-round burst at range 16.",
   "Autocannon • range 20\nSalvo or single shot. Twelve missiles, range 30, 2d6 in radius 3. One per round.",
   "Railgun • range 40\n3d6 piercing. Cycle for 2 AP. Four missile pairs, 2d6 in radius 2, range 30."};
  string HullStats(string id){
   var r=game.kit.roles[id];
   return r.hp+(Game.Assets.Contains(id)||id=="SiegeWalker"||id=="ShockTank"?" Hull":" HP")+"   /   "+(r.armour=="siege"?"4/5":r.armour=="plate"?"3/5":"2/6")+"   /   Move "+r.stride;
  }
  void MotorPool(){
   double x=W/2-548,y=H/2-316;
   Box(0,0,W,H,"D0071016");Box(x,y,1096,632,panel,line);Box(x,y,1096,4,amber);
   Txt("Heavy support",x+22,y+15,30,white,"title");
   Txt("ONE HULL   /   "+(O.lp-game.Price+game.AssetCost)+" LP AVAILABLE",x+327,y+28,16,mint,"mono");
   Button(x+962,y+17,109,39,"CLOSE",Cancel);
   Txt("Crew use their own AP. Suited clones stay on foot. The crew can leave the vehicle and fight on foot.",x+24,y+65,16,soft);
   for(int i=0;i<4;i++){
    int n=i;string id=Game.Assets[i];double l=x+22+i*266;
    bool picked=O.asset==id,can=game.CanAsset(id);
    string hue=picked?amber:can?mint:soft;
    Box(l,y+103,254,435,"0E181F",picked?amber:line);Box(l,y+103,254,3,hue);
    Txt(assetRole[i],l+12,y+117,14,hue,"mono");
    Image(id+".png",l+38,y+139,178,161);
    Txt(assetName[i],l+12,y+303,22,white,"title");
    Txt(HullStats(id),l+13,y+338,14,hue,"mono");
    Txt(i<2?"Driver + gunner":"One pilot • stabilized",l+13,y+361,15,white);
    Txt(loadouts[i],l+13,y+392,15,soft,"normal",229,false,true);
    string label=O.job.parks[i]<0?"NO CLEARANCE":!can?"PROJECT 0"+(i<2?8:9):picked?"ASSIGNED":game.Rate(i)==0?"ISSUED":"DEPLOY   /   "+game.Rate(i)+" LP";
    Button(l+12,y+483,230,41,label,()=>{
     if(game.Requisition(Game.Assets[n])){Cancel();return;}
     Notify("Check research, clearance and LP");
    },picked,"Select one heavy asset",picked);
   }
   Button(x+22,y+559,218,48,"INFANTRY ONLY",()=>{game.Requisition("");Cancel();});
   if(metalTrial&&O.number==1){
    Txt("TRIAL TARGET",x+313,y+574,15,amber,"mono");
    Button(x+473,y+559,59,48,"‹",()=>CycleFoe(-1));Button(x+1012,y+559,59,48,"›",()=>CycleFoe(1));
    string id=Game.Adversaries[foe];Image(id+".png",x+554,y+549,67,71);
    Txt(Game.ContactName(id)+"   /   "+O.job.faction,x+633,y+571,17,white,"bold",370);
   }else Txt("Touch the mint zone with any hull square to extract the crew.",x+311,y+573,16,mint);
  }
  void CycleFoe(int delta){
   foe=(foe+delta+Game.Adversaries.Length)%Game.Adversaries.Length;game.TrialEnemy(foe);
  }
  void HeavyCatalogue(double x,int id){
   Txt("UCMC   /   PROJECT 0"+(id+1)+"     •     "+(game.Online(id)?"OPERATIONAL":"LOCKED"),x+26,89,14,game.Online(id)?mint:amber,"mono");
   Txt(Game.Projects[id],x+25,112,29,white,"title");
   Txt("One hull per eligible outdoor drop. Assign the crew at landing.",x+26,155,16,soft);
   for(int i=0;i<2;i++){
    int k=i+(id==Game.Vehicles?0:2);string role=Game.Assets[k];double y=201+212*i;
    Box(x+21,y,562,200,dark);Box(x+21,y,4,200,mint);
    Image(role+".png",x+32,y+14,173,168);
    Txt(assetName[k],x+217,y+14,22,white,"title");Txt(Game.Rates[k]+" LP",x+496,y+21,16,amber,"mono");
    Txt(HullStats(role),x+218,y+50,15,mint,"mono");
    Txt((k<2?"Two crew":"Solo pilot • ignores rough terrain")+"\n"+loadouts[k],x+218,y+83,16,soft,"normal",346,false,true);
   }
  }
  void HeavyBrief(Job j){
   if(j.heavy==null&&O.asset=="")return;
   double left=24,top=game.FindPlans()<0?139:235;
   foreach(string id in new[]{j.heavy,O.asset}){
    if(string.IsNullOrEmpty(id))continue;
    bool ours=Game.Assets.Contains(id);string hue=ours?mint:amber;
    Box(left,top,436,98,"F20E171D",line);Box(left,top,4,98,hue);
    Image(id+".png",left+12,top+6,94,86);
    Txt(Game.ContactName(id),left+120,top+9,19,hue,"title");
    Txt(HullStats(id),left+120,top+39,15,white,"mono");
    Txt(ours?(id=="Goliath"||id=="Manticore"?"Pilot drives and fires.":"Driver and gunner use their own AP."):"T2 • free AMR and LATW for this drop",left+120,top+64,15,soft);
    top+=104;
   }
  }
  string CrewBrief(){
   var pair=game.DropCrew();
   return (pair.Length==1?"Pilot   /   "+pair[0].name:"Driver   /   "+pair[0].name+"   Gunner   /   "+pair[1].name)+"\nAssign seats on the map. Any hull square in the mint zone extracts everyone inside.";
  }
 }
}
