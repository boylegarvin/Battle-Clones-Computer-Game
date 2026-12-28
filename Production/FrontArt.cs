using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Collections.Generic;
using System.Web.Script.Serialization;
class FrontArt {
 const int c=48;
 static Bitmap Slice(Bitmap src,int x,int y,int w,int h,int rim){
  Bitmap img=src.Clone(new Rectangle(x,y,w,h),PixelFormat.Format32bppArgb);
  int a=w,b=h,r=0,t=0;
  var q=new Queue<Point>();q.Enqueue(new Point(0,0));
  for(int i=0;i<w;i++){q.Enqueue(new Point(i,0));q.Enqueue(new Point(i,h-1));}
  while(q.Count>0){
   Point z=q.Dequeue();int i=z.X,j=z.Y;if(i<0||j<0||i>=w||j>=h)continue;
   var col=img.GetPixel(i,j);if(col.A==0||Math.Min(col.R,Math.Min(col.G,col.B))<219)continue;
   img.SetPixel(i,j,Color.Transparent);
   q.Enqueue(new Point(i-1,j));q.Enqueue(new Point(i+1,j));q.Enqueue(new Point(i,j-1));q.Enqueue(new Point(i,j+1));
  }
  var canvas=new Bitmap(w+2*rim,h+2*rim);
  for(int i=0;i<w;i++)for(int j=0;j<h;j++)if(img.GetPixel(i,j).A>0){
   a=Math.Min(a,i);b=Math.Min(b,j);r=Math.Max(r,i);t=Math.Max(t,j);
   if(rim>0&&(i==0||j==0||i==w-1||j==h-1||img.GetPixel(i-1,j).A==0||img.GetPixel(i+1,j).A==0||img.GetPixel(i,j-1).A==0||img.GetPixel(i,j+1).A==0))
    for(int u=-rim;u<=rim;u++)for(int v=-rim;v<=rim;v++)if(u*u+v*v<=rim*rim)canvas.SetPixel(i+rim+u,j+rim+v,Color.White);
  }
  using(var g=Graphics.FromImage(canvas))g.DrawImageUnscaled(img,rim,rim);
  return canvas.Clone(new Rectangle(a,b,r-a+1+2*rim,t-b+1+2*rim),PixelFormat.Format32bppArgb);
 }
 static void Main(){
  using(var sheet=new Bitmap("Production/contacts.png")){
   string[] roster={"Tank","Spitter","Stalker","Queen","Brute","Marksman","Drone","Assassin","Fabricator","Suppressor","Nexus","Thrall","Hound","Blight","Weaver","Shaper"};
   int[] ys={0,310,614,927,sheet.Height};
   for(int i=0;i<16;i++){
    int x=sheet.Width*(i%4)/4,y=ys[i/4];
    using(var sprite=sheet.Clone(new Rectangle(x,y,sheet.Width*(i%4+1)/4-x,ys[i/4+1]-y),PixelFormat.Format32bppArgb))
     sprite.Save("Assets/"+roster[i]+".png",ImageFormat.Png);
   }
  }
  var pcs=new Bitmap("Production/pieces.png");
  var names=new[]{"purifier","wight","vitarch","frame","settler","pod","bomb","shuttle"};
  for(int i=0;i<8;i++){
   int w=pcs.Width/4,x=i%4*w,y=i<4?0:450;
   Slice(pcs,x,y,w,i<4?448:pcs.Height-y,8).Save("Assets/"+names[i]+".png",ImageFormat.Png);
  }
 }
}
