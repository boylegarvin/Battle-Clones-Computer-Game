using System;
using System.Linq;
using System.Collections.Generic;
namespace BattleClones {
 public partial class Table {
  int contact;
  // Armament and range, observed behaviour, Mentor's field advice.
  static readonly Dictionary<string,string> notes=new Dictionary<string,string>{
   {"Titan","Acid bombardment   /   10|Throws caustic shells. The blast reaches one square beyond impact and can set infantry on fire.|Keep three squares between fire teams."},
   {"Matriarch","Venom lance   /   12|The Queen poisons exposed infantry and hatches a guard in rounds two and four if she has a target.|Clear the guards before they can pin down the medic."},
   {"SiegeBeast","Impale   /   adjacent|This grafted ram ignores rough ground. A failed Control test knocks a survivor prone. Extra damage against vehicles.|Use narrow gaps. The slab on its back is three squares wide."},
   {"Warframe","Psychic crush   /   14|The Vitarch can strike through armour. A failed Command test adds stress and stun.|Break sight before it finds the driver."},
   {"Engine","Mortar   /   20|The gun crew are fused to their mount. Direct fire with a one-square blast.|Make the gun choose between you and its own infantry."},
   {"Colossus","Bone maul   /   adjacent|Ignores rough ground. Recovers two HP when it wounds a target unless burning. Heavy blows can stun.|Light it up before it reaches the line."},
   {"SiegeWalker","Railgun   /   40     Pods   /   30|A piercing railgun shot forces a two-action reload. Paired missiles hit a two-square radius. Nearby units gain Command for initiative.|Spread out. Cross the open ground while it cycles."},
   {"Crab","Foam   /   5     Claw   /   adjacent|A Remade in a shell. Foam weakens you. Claws can stun. Its shell stops damage on a 5 or 6.|Stay out of reach and use the time its slow gait buys you."},
   {"Guard","Barbed tail   /   3|A brood defender with a venomous sting. Its plates turn away a hit on a 5 or 6.|Leave more than one square between you and those claws."},
   {"Scorcher","Flamethrower   /   6|A Purifier carrying a short range flame projector. Its cone ignores cover and can ignite infantry.|Do not fight this one shoulder to shoulder."},
   {"Choir","Dirge   /   10|A voice broadcast through a dead throat. Command resists the stress of a hit.|Keep the least steady troops behind a wall."},
   {"Spider","Fangs   /   1|Acid blood splashes adjacent clones when the carapace is pierced. The hull crews find their eggs inside warm vent seals.|Leave an empty square, or cauterize the wound with a flamer."},
   {"Pede","Venom   /   1|Burrows under loose decking. A dying Arachnopede ruptures in a three-square blast that can set you alight.|Fire will not contain that blast. Back off before you shoot."},
   {"Tank","Acid spray   /   8     Ram   /   1|A living barricade. Its massive shell screens smaller broodmates and its spray can burn a whole file of clones.|Fan out. Keep a wall between the bug and your medic."},
   {"Spitter","Acid glob   /   10|Gland sacs swell just before it spits. A splash can keep burning through your seals.|Close from cover. Keep an action to put the fire out."},
   {"Stalker","Claws   /   1|The first sign of this concealed hunter is often a line of fresh scratches on a pressure door.|Sweep the approach with a tracker before committing to a sprint."},
   {"Queen","Claws   /   1|Brood Mothers call fresh Star Spiders into the fight twice. Nest workers defend the egg chambers long after the queen falls.|Hit the mother early and leave a clear lane out."},
   {"Canine","Bite   /   1|Remade pack hunters close on a scent together. Nearby packmates strengthen their attacks.|Thin the pack with Spread before they can surround a clone."},
   {"Raptor","Talons   /   1     Pounce   /   3|Armour offers little comfort against these talons. A straight pounce can stun a clone.|Break the approach lane with a corner."},
   {"Behemoth","Gore   /   4     Stomp   /   1|A runaway siege beast. A clear charge can throw a clone back two squares. Stomp catches everyone adjacent.|Break its run and keep the squad apart."},
   {"Brute","Hammer   /   1|Each reinforced fist weighs as much as a breaching charge. A hammer blow can send you back two squares.|Keep a clear line of retreat."},
   {"Marksman","Long rifle   /   19|Old colony range flags often mark its favourite firing lanes. The rifle outranges standard clone issue.|Cross under smoke or send your sniper."},
   {"Vitarch","Mind lash   /   10|Remade packs obey its psychic orders. A lash bypasses armour and can cause stun and Stress.|Stay beyond ten squares. Use hard cover to break sight."},
   {"Drone","Plasma   /   15     Stun   /   10|Security units open with a stun beam at close range and can repair a badly damaged chassis.|Finish a damaged drone before it cycles again."},
   {"Purifier","Plasma   /   20     Strike   /   1|Fires through cover penalties and can ignite suits. Repairs itself after a turn without damage.|Keep hitting it. Fire interferes with its repair system."},
   {"Fabricator","Claws   /   1     Restore   /   6|A mobile machine shop. It can rebuild a damaged ally in sight with a cloud of salvage dust.|Take it down before trading shots with the front rank."},
   {"Assassin","Silenced blaster   /   12     Blade   /   1|Cloaks, marks a target and pursues it. The laser blade cuts through armour.|Track its movement and protect the clone it marks."},
   {"Suppressor","Pinning burst   /   14|The rattle of its burst precedes a hail of rounds that can cost the victim an action.|Avoid open ground on the last approach to extraction."},
   {"Nexus","Missile   /   16|This walking command battery can hit targets beside the impact square as well as the primary target.|Separate by at least two squares and attack from different angles."},
   {"Thrall","Claws   /   1|The Choir uses these bodies until the joints fail. Individually fragile, they swarm the landing pad in numbers.|Cover both approaches and keep a shotgun in reserve."},
   {"ShockTank","Shock cannon   /   30    MG   /   16|Eight squares of armour. A shock hit can stun the crew. Its coaxial gun reacts once a round to movement ending within twelve.|Put the APC gunner on Salvo. Use an anti-materiel rifle and LATW from the flank."},
   {"Wight","Necro rifle   /   18     Touch   /   1|Regenerates and steals life in melee. Its aura weakens Command within three squares.|Set it alight. Keep it away from anyone working a Command site."},
   {"Hound","Trip   /   1|Bone Hounds announce themselves with the clatter of borrowed ribs. Their attacks can knock a clone prone.|Protect your carrier. Getting up costs an action."},
   {"Blight","Blight   /   6|A walking source of corruption. Weakens targets and erodes Command within three squares.|Stay outside its reach and shoot before the aura reaches the team."},
   {"Weaver","Claws   /   1     Restore   /   6|Fleshweavers stitch injured allies together with strands drawn from their own bodies.|Focus on the Weaver or burn the wounded."},
   {"Shaper","Dread   /   12|Sings reinforcements out of dead flesh. Dread inflicts Stress and the aura penalizes Command within three squares.|Silence the singer before the second verse."}
  };
  void Dossiers(){
   game.Library();var keys=Game.Families.SelectMany(f=>f).Where(T.archive.ContainsKey).ToArray();if(contact>=keys.Length)contact=0;string id=keys[contact];var r=game.kit.roles[id];var tally=T.archive[id];
   Txt("UCMC   /   HOSTILE CONTACT FILES",36,31,22,amber,"title");
   for(int i=0;i<keys.Length;i++){
    int n=i;Button(32+i/13*236,93+i%13*43,228,40,Game.ContactName(keys[i]),()=>contact=n,false,"",i==contact);
   }
   double x=keys.Length>26?754:540;Box(x,88,W-x-34,H-184,panel);x+=30;
   Txt(game.front.forces[Array.FindIndex(Game.Families,f=>f.Contains(id))].ToUpperInvariant(),x,115,16,mint,"mono");
   Txt(Game.ContactName(id),x,145,28,white,"title");
   var a=art[r.sprite+".png"];double k=Math.Min(290.0/a.PixelWidth,255.0/a.PixelHeight);
   Image(r.sprite+".png",x,205,a.PixelWidth*k,a.PixelHeight*k);
   string[] rows={(id=="ShockTank"||id=="SiegeWalker"?"HULL     ":"HEALTH   ")+r.hp,"COMBAT   "+r.stats[0],"CONTROL  "+r.stats[1],"COMMAND  "+r.stats[2],"STRIDE   "+r.stride};
   for(int j=0;j<5;j++)Txt(rows[j],x+340,221+j*43,18,soft,"mono");
   Txt("SEEN  "+tally[0]+"    /    KILLED  "+tally[1]+"    /    CLONES DOWNED  "+tally[2],x,490,16,amber,"mono");
   var fields=notes[id].Split('|');
   string first; if(!T.firstContact.TryGetValue(id,out first))first="Earlier patrol record";
   Txt("FIRST CONTACT    /    "+first,x,183,14,soft,"mono",W-x-60);
   Txt(fields[0]+"    •    "+(r.armour=="siege"?"T2 • 4/5":r.armour=="apc"?"T2 • 2/6":r.armour=="plate"?"T2 • 3/5":r.armour=="none"?"NO ARMOUR":r.armour.ToUpperInvariant()+" ARMOUR"),x,457,16,mint,"mono",W-x-60);
   Txt(fields[1],x,531,17,white,"normal",W-x-68,false,true);
   Txt(Mentor+"   /   "+fields[2],x,610,16,mint,"normal",W-x-68,false,true);
   Button(32,H-75,204,44,"RETURN",()=>O.screen=T.ending==""?"bay":"ending",true);
  }
 }
}
