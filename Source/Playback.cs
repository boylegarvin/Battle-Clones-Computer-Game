using System;
using System.Linq;
using System.Windows;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
namespace BattleClones {
 public partial class Table {
  bool paused;double duration=400;string readout="";
  Dictionary<Unit,int> initial=new Dictionary<Unit,int>();
  string OpeningRisk(){
   if(!game.Field)return "";
   int exposed=0;
   foreach(var u in game.Squad.Where(v=>v.Ready)){
    if(game.Visible.Any(e=>{
     int r;
     if(!Game.Reach.TryGetValue(e.role,out r))r=e.role=="ShockTank"?30:e.role=="Wight"?18:e.role=="Purifier"?20:e.role=="Vitarch"?10:0;
     return game.Distance(e,u)<=r&&B.Cells(e,e.pos).Any(p=>B.Sight(p,u.pos)>=0);
    }))exposed++;
   }
   if(game.Inserting)return "Covert • up to 3 quiet rounds before the ten-round lift clock starts.";
   return exposed==0?"":exposed+" in enemy firing lanes • reposition on the mint squares before initiative.";
  }
  void TrackTurn(){readout="Contact • awaiting movement";initial=game.Squad.ToDictionary(v=>v,v=>v.hp);}
  void Recap(){
   if(!ours)return;
   var hurt=initial.Where(p=>p.Key.hp<p.Value).ToList();
   if(game.Field&&S.round>=8){Notify(Mentor+" • "+(S.round==10?"Final round. Get to the lift.":(11-S.round)+" rounds left.")+"   "+hurt.Count+" injured this turn");return;}
   Notify(hurt.Count==0?"Your turn • no new injuries":"Your turn • "+hurt.Count+" hit • "+hurt.Sum(p=>p.Value-p.Key.hp)+" HP lost • "+game.Squad.Count(v=>v.dead)+" KIA • "+game.Squad.Count(v=>!v.Ready&&!v.dead)+" down");
  }
  Point Moving(Unit u){
   if(flash!=null&&flash.actor==u&&flash.key=="Jet"){
    double t=1-Math.Min(1,Math.Max(0,(flashEnd-DateTime.UtcNow).TotalMilliseconds/duration));
    Point origin=Center(flash.from);return origin+(Center(u.pos)-origin)*t+new Vector(0,-4*t*(1-t)*cell*1.9);
   }
   if(flash==null||flash.actor!=u||flash.path.Count==0)return Center(u.pos);
   double n=flash.path.Count*Math.Max(0,1-(flashEnd-DateTime.UtcNow).TotalMilliseconds/duration);
   int i=(int)n;if(i>=flash.path.Count)return Center(u.pos);
   Point a=Center(i==0?flash.from:flash.path[i-1]);return a+(Center(flash.path[i])-a)*(n-i);
  }
  void Acknowledge(){modal="";next=DateTime.UtcNow.AddMilliseconds(600);}
  int volume=80;
  void PlaybackPanel(){
   double x=W/2-320,y=H/2-144;
   Box(0,0,W,H,"87070D15");Box(x,y,640,288,panel,line);Box(x,y,640,4,amber);
   if(modal=="initiative"){
    Txt("FIRST CONTACT    /    "+(game.Field?game.J.faction:"Remade").ToUpperInvariant(),x+28,y+26,17,amber,"mono");
    Txt("Enemy wins initiative",x+28,y+64,30,white,"title");
    Txt(S.events.LastOrDefault(z=>z.StartsWith("Initiative "))??"Hostile contact",x+28,y+119,16,white,"normal",580,false,true);
    Txt("P pauses the action. Space speeds up this enemy turn.",x+28,y+166,16,soft);
    Button(x+28,y+203,584,48,"BEGIN ENEMY TURN    /    ENTER",Acknowledge,true);return;
   }
   Txt("Sound effects   /   "+volume+"%",x+28,y+30,26);
   Button(x+28,y+96,135,45,audioOn?"MUTE":"UNMUTE",()=>audioOn=!audioOn);
   Button(x+175,y+96,80,45,"−",()=>volume=Math.Max(0,volume-10));
   Button(x+265,y+96,80,45,"+",()=>volume=Math.Min(100,volume+10));
   Button(x+360,y+96,245,45,"TEST BURST",()=>{audioOn=true;PlayCue("burst");},true);
   Txt("Speed controls affect animation only. S toggles effects.",x+28,y+165,16,soft);
   Button(x+28,y+211,575,44,"CLOSE",Cancel);
  }
  // Each voice owns its WAVEHDR until the default device returns it.
  [DllImport("winmm.dll")] static extern int waveOutOpen(out IntPtr h,uint id,byte[] format,IntPtr cb,IntPtr data,uint flags);
  [DllImport("winmm.dll")] static extern int waveOutPrepareHeader(IntPtr h,IntPtr p,uint size);
  [DllImport("winmm.dll")] static extern int waveOutWrite(IntPtr h,IntPtr p,uint size);
  [DllImport("winmm.dll")] static extern int waveOutReset(IntPtr h);
  [DllImport("winmm.dll")] static extern int waveOutUnprepareHeader(IntPtr h,IntPtr p,uint size);
  [DllImport("winmm.dll")] static extern int waveOutClose(IntPtr h);
  static void CheckAudio(int code){if(code!=0)throw new Exception("Audio device error "+code+" • retry with SFX Test");}
  int completedAudio,failedAudio;
  void PlayBuffer(byte[] data){
   int gain=volume;
   ThreadPool.QueueUserWorkItem(_=>{
    IntPtr h=IntPtr.Zero,header=IntPtr.Zero;bool ready=false;
    try{
     byte[] format=new byte[18];Buffer.BlockCopy(data,20,format,0,16);
     CheckAudio(waveOutOpen(out h,uint.MaxValue,format,IntPtr.Zero,IntPtr.Zero,0));
     int len=data.Length-44;header=Marshal.AllocHGlobal(48+len);IntPtr pcm=IntPtr.Add(header,48);
     Marshal.Copy(new byte[48],0,header,48);Marshal.WriteIntPtr(header,pcm);Marshal.WriteInt32(header,8,len);
     for(int i=0;i<len;i+=2)Marshal.WriteInt16(pcm,i,(short)(BitConverter.ToInt16(data,44+i)*gain/100));
     CheckAudio(waveOutPrepareHeader(h,header,48));ready=true;CheckAudio(waveOutWrite(h,header,48));
     for(int tick=0;(Marshal.ReadInt32(header,24)&1)==0;tick++){if(tick>300)throw new Exception("Audio stalled • retry with SFX Test");Thread.Sleep(10);}
     Interlocked.Increment(ref completedAudio);
    }catch(Exception e){Interlocked.Increment(ref failedAudio);Dispatcher.BeginInvoke(new Action(()=>Notify(e.Message)));}
    finally{
     if(ready){waveOutReset(h);waveOutUnprepareHeader(h,header,48);}
     if(h!=IntPtr.Zero)waveOutClose(h);if(header!=IntPtr.Zero)Marshal.FreeHGlobal(header);
    }
   });
  }
 }
}
