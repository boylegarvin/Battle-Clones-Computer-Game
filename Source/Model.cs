using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
namespace BattleClones {
 public class Role {
  public int hp, actions=2, mags, grenades=2, gel=1, rifle, aid, healAP=2, tech, throwBonus, precision, focus, reroll, sneak, packRadius;
  public int stride=6,size=1,span,tier=1; public bool heavy,senses,unstoppable;
  public string primary, secondary="pistol",sprite,badge,gear,armour="standard";
  public int[] stats;
 }
 public class Weapon {
  public string name;
  public int range,capacity,burst,tier=1,dice=1,sides=6,blast;
  public int extra; public bool heavy,aimOnly,pierce;
 }
 public class Kit {
  public Dictionary<string,Role> roles;
  public Dictionary<string,Weapon> weapons;
  public Dictionary<string,int[]> armour;
 }
 public class Line {
  public string id,first,last,role,donor,token,whisper,sprite;
  public int[] stats;
  public int wins,drops,kills,objectives,stabilized,spiders,tierKills;
  [ScriptIgnore] public int XP{get{return (wins/3+kills/4)*2+objectives;}}
  // A line's deployment count advances at final settlement, never at a map transfer.
  public int promotedOn=-1;
  public List<int> improved=new List<int>();
  public List<string> feats=new List<string>();
  public int level=1,decay,stress,iteration=1;
 }
 public class Mission {
  public int width,height;
  public string id,floor,name,objective,transmission,detail,echo;
  public int[][] zones,formations,doors,interactions,hazards,exits,entries,coverEdges;
  public object[][] terrain;
  public Line[] squad;
  public int[] hostiles;
 }
 public class Gun { public string id; public int rounds,spares; }
 public class Equipment {
  public string armour="none",gear;
  public List<Unit> packed=new List<Unit>();
  public bool tracker,hot,silenced,incendiary;
  [ScriptIgnore] public int LooseOrLoaded{get{return frags+loaded+(guns!=null&&guns.Length>1&&guns[1].id=="grenadier"?guns[1].rounds:0);}}
  public int smoke;
  public bool rocket; public int gel,frags,slot,loaded;
  public Gun[] guns;
 }
 public class Unit {
  public string id,name,role,vehicleId,station;
  public int reaction=-1,fired=-1;
  public bool patched;
  [ScriptIgnore] public bool Mounted{get{return !string.IsNullOrEmpty(vehicleId);}}
  [ScriptIgnore] public bool Vehicle{get{return Game.Assets.Contains(role)||role=="ShockTank"||role=="SiegeWalker";}}
  public Line line;
  [ScriptIgnore] public bool Sentry {get{return role=="Sentry";}}
  public List<string> implants=new List<string>();
  public int surge,crash;
  public bool boosted;
  public bool left;
  public int rig,charges;
  public bool jet,injured,hidden,shield,cloaked,missileFired;
  [ScriptIgnore] public bool frame{get{return rig!=0;}}
  public List<string> spotted=new List<string>();
  public int awareness,interest=-1,home=-1,memory=-1,tracked=-1,buried,marker=-1,searchAge,watch;
  public bool unseen,seen,exposed,hold,caller,searched;
  public int called,slain,objectives,xpEarned;
  public string mark;
  public string igniter;
  public bool cauterized,triedFire;
  public int weak,burn,poison,shots;
  public bool fieldAction;
  public string owner;
  public bool Has(string feat){return line!=null&&line.feats.Contains(feat);}
  public Equipment kit=new Equipment();
  public int pos,hp,max,ap,tier=1,width=1,height=1,reroll,focus,kills;
  public Dictionary<string,int> stats=new Dictionary<string,int>();
  public int stressRoll;
  public bool breech;
  public int lostAt=-1;
  public bool rescued,unstoppable; public string rescuer; public bool enemy,dead,prone,stun,panic,frozen,trauma,assisted,injury;
  public int dodge=-1,shock,broken;
  [ScriptIgnore] public Gun Gun {get{return kit.guns[kit.slot];}}
  [ScriptIgnore] public bool Ready {get{return hp>0&&!dead;}}
  [ScriptIgnore] public string Status {get{
   if(Vehicle)return dead?"WRECK":"T2 HULL";if(dead)return "KIA";
   if(hp==0)return "BLEEDING";
   var tags=new List<string>();if(Mounted)tags.Add(vehicleId=="Manticore"||vehicleId=="Goliath"?"PILOT":station.ToUpperInvariant());
   if(surge>0)tags.Add("BOOST "+surge);if(crash>0)tags.Add("CRASH "+crash);
   if(burn>0)tags.Add("BURN");if(weak>0)tags.Add("WEAK");if(poison>0)tags.Add("VENOM");if(prone)tags.Add("PRONE"); if(stun)tags.Add("STUN");
   if(panic)tags.Add("PANIC"); if(frozen)tags.Add("FROZEN");
   if(broken>0)tags.Add("BREAK"); if(shock>0)tags.Add("SHOCK");
   if(trauma)tags.Add("TRAUMA");if(assisted)tags.Add("ASSIST");
   if(dodge>=0)tags.Add("DODGE "+dodge);
   return string.Join(" ",tags);
  }}
 }
 public class State {
  public Tour tour;
  public Operation op;
  public int version=1,round,formation,seed,selected;
  public uint rng;
  public string mission,phase="deploy";
  public bool packFirst;
  public List<Unit> units=new List<Unit>();
  public List<string> events=new List<string>();
  public List<int> corpses=new List<int>();
  public int moves,contact,throws,blastKills;
  public int[] lastDice;
  public string lastTest;
 }
 public static class Files {
  public static string Root=AppDomain.CurrentDomain.BaseDirectory;
  public static string Profile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Eldritch Tides Games","Battle Clones 2","Frontier Patrol 5.5");
  public static JavaScriptSerializer Json=new JavaScriptSerializer(){MaxJsonLength=16777216};
  // CLR reflection can reorder fields between serializations. Compare keys and
  // values recursively while retaining the exact order of turns, units and rolls.
  static bool Match(object a,object b){
   var left=a as IDictionary<string,object>;var right=b as IDictionary<string,object>;
   if(left!=null)return right!=null&&left.Count==right.Count&&left.All(k=>right.ContainsKey(k.Key)&&Match(k.Value,right[k.Key]));
   var x=a as object[];var y=b as object[];
   if(x!=null)return y!=null&&x.Length==y.Length&&Enumerable.Range(0,x.Length).All(i=>Match(x[i],y[i]));
   return object.Equals(a,b);
  }
  public static bool Same(string before,State s){
   string after=Json.Serialize(s);
   return before==after||Match(Json.DeserializeObject(before),Json.DeserializeObject(after));
  }
  public static T Read<T>(string path){return Json.Deserialize<T>(File.ReadAllText(path));}
  public static string DefaultProfile;
  public static void Tutorial(bool enabled){
   if(DefaultProfile==null)DefaultProfile=Profile;
   Profile=enabled?Path.Combine(DefaultProfile,"Tutorial"):DefaultProfile;
  }
  public static string Slot(string slot){return Path.Combine(Profile,slot+".json");}
  public static bool Checkpoint(State s){
   if(s==null||s.op==null)return false;
   if(s.tour!=null&&s.tour.ending!=""&&s.op.screen=="ending")return true;
   if(s.op.paid)return (s.phase=="lost"||s.phase=="won")&&new[]{"report","epilogue","wall","ending"}.Contains(s.op.screen);
   if(s.phase!="deploy")return false;
   if(s.op.job!=null&&s.op.job.boss!=null)return s.op.screen=="drop"&&s.op.locked;
   if(s.op.vault)return s.op.screen=="vault"&&s.op.locked;
   return !s.op.locked&&new[]{"course","technology","ship","bay","archive","brief","kit","drop"}.Contains(s.op.screen);
  }
  public static bool HasSave{get{return File.Exists(Slot("watch"))||File.Exists(Slot("recovery"));}}
  // One playable position. Mirror the committed state for corruption recovery.
  public static void Commit(State state){
   if(!Checkpoint(state))throw new InvalidOperationException("Finish the map first");
   state.version=4;Directory.CreateDirectory(Profile);
   string data=Json.Serialize(state);
   foreach(string name in new[]{"watch","recovery"}){
    string path=Slot(name),tmp=path+".tmp";
    File.WriteAllText(tmp,data);
    if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
    if(name=="recovery")File.SetAttributes(path,File.GetAttributes(path)|FileAttributes.Hidden);
   }
  }
  public static State Resume(string key,Mission m){
   try{
    var state=Load(key,m);
    if(!Checkpoint(state))throw new InvalidDataException("Not a checkpoint");
    return state;
   }catch{
    if(key!="watch")throw;
    var copy=Load("recovery",m);if(!Checkpoint(copy))throw;return copy;
   }
  }
  public static void Save(State s,string slot){
   Directory.CreateDirectory(Profile);
   string path=Slot(slot),tmp=path+".tmp";
   File.WriteAllText(tmp,Json.Serialize(s));
   if(File.Exists(path)) File.Replace(tmp,path,Slot(slot+"-previous"));
   else File.Move(tmp,path);
  }
  public static State Load(string slot,Mission m){
   var s=Read<State>(Slot(slot));
   if(s.op!=null){
    int count=s.units.Count(z=>!z.enemy&&!z.Sentry&&!z.Vehicle);
    if((s.version<2||s.version>4)||s.version>=3&&s.tour==null||count<4||count>6||s.selected<0||s.selected>=count||s.rng==0||
     !new[]{"deploy","squad","pack","won","lost"}.Contains(s.phase))throw new InvalidDataException("Incompatible mission record");
    return s;
   }
   if(s.version!=1||s.mission!=m.id||s.units.Count!=m.squad.Length+m.hostiles.Length/2||
      s.units.Any(u=>u.pos<0||u.pos>=m.width*m.height||u.kit==null)||s.selected<0||s.selected>=m.squad.Length||
      !new[]{"deploy","squad","pack","won","lost"}.Contains(s.phase))throw new InvalidDataException("Incompatible field record");
   return s;
  }
 }
}
