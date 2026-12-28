using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;

// Import only the ink-connected body of each paper miniature. Bleed a white
// edge into the transparent pixels so the stock remains visible at board scale.
class Atlas {
 static Bitmap sheet;
 static void Piece(string name,int left,int top,int w,int h,int rim) {
  bool[,] ink=new bool[w,h],seen=new bool[w,h];
  for(int y=0;y<h;y++) for(int x=0;x<w;x++){
   var c=sheet.GetPixel(x+left,y+top);ink[x,y]=c.R+c.G+c.B<455;
  }
  var core=new List<Point>();
  for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(ink[x,y]&&!seen[x,y]){
   var a=new List<Point>{new Point(x,y)};seen[x,y]=true;
   for(int i=0;i<a.Count;i++)for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++){
    int u=a[i].X+j,v=a[i].Y+k;
    if(u>=0&&v>=0&&u<w&&v<h&&ink[u,v]&&!seen[u,v]){a.Add(new Point(u,v));seen[u,v]=true;}
   }
   if(a.Count>core.Count)core=a;
  }
  var mask=new int[w,h];
  foreach(var p in core)for(int x=-rim;x<=rim;x++)for(int y=-rim;y<=rim;y++){
    int i=p.X+x,j=p.Y+y,d=x*x+y*y;
    if(i>=0&&j>=0&&i<w&&j<h&&d<=rim*rim)mask[i,j]=Math.Max(mask[i,j],d<=4?2:1);
  }
  using(var b=new Bitmap(w,h)){
   for(int x=0;x<w;x++)for(int y=0;y<h;y++)if(mask[x,y]>0)b.SetPixel(x,y,mask[x,y]==1?Color.White:sheet.GetPixel(left+x,top+y));
   b.Save("Assets/"+name+".png",ImageFormat.Png);
  }
 }
 static void Main(){
  sheet=new Bitmap("Production/sheet.png");
  Piece("leader",541,96,224,290,5);Piece("medic",188,118,172,260,5);
  Piece("tech",929,110,161,276,5);Piece("heavy",362,95,205,291,5);
  Piece("sniper",744,168,190,206,5);Piece("canine",15,726,256,266,6);
  Piece("raptor",234,696,278,294,5);Piece("rhino",516,696,264,291,5);
  Piece("sentry",12,1080,150,184,4);
  Piece("spider",13,469,285,195,4);Piece("pede",778,698,322,294,4);
  Piece("relay",961,1189,133,125,3);
  Piece("scout",18,108,167,273,5);
  sheet.Clone(new Rectangle(12,5,596,54),PixelFormat.Format24bppRgb).Save("Assets/title.png",ImageFormat.Png);
  using(var icon=new Bitmap(64,64))using(var g=Graphics.FromImage(icon)){
    g.Clear(Color.FromArgb(27,32,35));
    for(int i=0;i<2;i++){int y=10+21*i;g.FillPolygon(i==0?Brushes.White:Brushes.OrangeRed,new[]{new Point(8,y),new Point(32,y+10),new Point(56,y),new Point(56,y+14),new Point(32,y+24),new Point(8,y+14)});}
    using(var s=System.IO.File.Create("Assets/Pack.ico"))Icon.FromHandle(icon.GetHicon()).Save(s);
  }
 }
}

