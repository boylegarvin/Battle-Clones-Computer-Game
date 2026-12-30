using System;
using System.Linq;

namespace BattleClones {
 // The operation owns issue choices. Individual bodies own ammunition and
 // charges, so a second insertion cannot issue another suit or refill one.
 public static class Rig {
  public const int Grunt=1, Hammer=2, Shadow=3, Medic=4, Limit=2;
  public static readonly string[] Name={"Standard","Grunt-X4","Starhammer-X55","Shadow-VX","Medic-MKII"};
  public static readonly string[] Code={"","X4","X55","VX","MKII"};
  public static readonly string[] Weapon={"","flamer","missile","blaster","pulse"};
  public static readonly string[] Protection={"","frame","warsuit","lightframe","lightframe"};
  public static readonly int[] Cost={0,4,6,4,4}, Health={0,3,6,2,4};
  public static readonly string[] Rating={"","2/6","2/5","1/6","1/6"};
  public static readonly string[] Accent={"","F7B45E","FFDC65","CFA7FF","70E5D9"};
  public static readonly string[] Specialty={"","Infantry","Assault","Infiltration","Medical"};
  public static readonly string[] Systems={
   "",
   "Flamer • 10 fuel, range 6. Jump 12 squares once. Two extra grenades and two free self-injections.",
   "Two missiles • range 18, blast 3. Plasma blade, heavy weapon stabilizers and two 5-point shields.",
   "Silent blaster • 20 shots, range 16. +1 die on Aim. Cloak twice until you attack or take damage.",
   "Pulse rifle • 30 rounds, range 20. Five treatments for adjacent allies. +1 die on medical Control."};
 }
 public partial class Game {
  public int Suits{get{return Op.frames.Count(x=>x!=0);}}
  public string SuitBlock(int slot){
   if(!Online(Frames))return "Requires Battleframe Fabrication";
   if(!Outdoor)return "Outdoor drops only";
   if(!Op.chosen[slot])return "Assign this clone first";
   return Op.frames[slot]==0&&Suits>=Rig.Limit?"Two suits assigned • remove one first":"";
  }
  public bool SelectSuit(int slot,int type){
   if(!Field||Op.locked||Op.paid||slot<0||slot>=6||type<0||type>Rig.Medic)return false;
   if(type!=0&&SuitBlock(slot)!="")return false;
   Op.frames[slot]=type;Op.wraith[slot]=Op.shells[slot]=false;
   if(type!=0)Op.auto[slot]=Op.grenadier[slot]=false;
   return true;
  }
  bool ValidFrames(){
   return Op.frames!=null&&Op.frames.Length==6&&Suits<=Rig.Limit&&
    Enumerable.Range(0,6).All(i=>Op.frames[i]==0||Op.frames[i]>0&&Op.frames[i]<=Rig.Medic&&SuitBlock(i)=="");
  }
  public void Suit(Unit u,int type=Rig.Grunt){
   if(type==0||u.frame)return;
   u.rig=type;u.hp+=Rig.Health[type];u.max+=Rig.Health[type];
   u.kit.armour=Rig.Protection[type];
   string id=Rig.Weapon[type];
   u.kit.guns[1]=new Gun{id=id,rounds=kit.weapons[id].capacity};
   u.charges=type==Rig.Medic?5:2;
   if(type==Rig.Grunt){u.kit.frags+=2;u.kit.gel++;}
  }
  public static string FrameState(Unit u){
   if(!u.frame)return "";
   if(u.rig==Rig.Grunt)return "X4 • "+(u.jet?"JET USED":"JET")+" • GEL "+u.charges;
   if(u.rig==Rig.Hammer)return "X55 • "+(u.shield?"SHIELD ON":"SHIELD")+" • "+u.charges;
   if(u.rig==Rig.Shadow)return "VX • "+(u.cloaked?"CLOAKED":"CLOAK")+" • "+u.charges;
   return "MKII • TREATMENTS "+u.charges;
  }
  void Uncloak(Unit u){
   if(!u.cloaked)return;
   u.cloaked=false;Log(u.name+" • cloak disengaged");
  }
  void EngageCloak(Unit u){
   u.charges--;u.cloaked=true;
   foreach(var enemy in Pack)enemy.spotted.Remove(u.id);
   Log(u.name+" • cloaked until attack or damage");
  }
  void Heal(Unit patient,Unit user,bool personal){
   int roll=Die(),bonus=!personal&&user.Has("Field Medic")?5:3;
   int points=Math.Min(patient.max-patient.hp,roll+bonus);
   patient.hp+=points;Log(patient.name+" • Stimgel ["+roll+"] + "+bonus+" → "+points+" HP restored");
  }
 }
}
