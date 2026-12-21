using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 struct Spark {public V p,u;public float time;public C color;}
 readonly List<Spark> sparks=new();
 readonly List<Vector3> verts=new(48000);
 readonly List<Color32> colors=new(48000);
 readonly List<int> inds=new(74000);
 static C Hex(int n,float alpha=1)=>new C((n>>16)/255f,((n>>8)&255)/255f,(n&255)/255f,alpha);
 static readonly C black=Hex(0x100f20),deep=Hex(0x211b33),red=Hex(0xff4545),gold=Hex(0xffc47c),ice=Hex(0x65f6ea),sun=Hex(0xfff2ba);
 void Point(V p,C c){verts.Add(p);colors.Add(c);normals.Add(Vector3.zero);}
 void Quad(V a,V b,V c,V d,C lo,C hi){
  int i=verts.Count;Point(a,lo);Point(b,lo);Point(c,hi);Point(d,hi);
  inds.Add(i);inds.Add(i+1);inds.Add(i+2);inds.Add(i);inds.Add(i+2);inds.Add(i+3);
 }
 void Rect(float a,float b,float w,float h,C c)=>Quad(new(a,b),new(a+w,b),new(a+w,b+h),new(a,b+h),c,c);
 void Grad(float a,float b,float w,float h,C c,C d)=>Quad(new(a,b),new(a+w,b),new(a+w,b+h),new(a,b+h),c,d);
 void Line(V a,V b,float w,C c,float end=-1){
  V n=new V(a.y-b.y,b.x-a.x).normalized*.5f;
  V m=n*(end<0?w:end);Quad(a-n*w,a+n*w,b+m,b-m,c,c);
 }
 static readonly Dictionary<int,V[]> circles=new();
 void Oval(V p,float w,float h,C c,int count=12){
  if(!circles.TryGetValue(count,out var unit)){
   unit=circles[count]=new V[count+1];
   for(int k=0;k<=count;k++){float angle=k*PI*2/count;unit[k]=new V(Cos(angle),Sin(angle));}
  }
  int start=verts.Count;Point(p,c);
  for(int i=0;i<=count;i++){
   Point(p+new V(unit[i].x*w,unit[i].y*h),c);
   if(i>0){inds.Add(start);inds.Add(start+i);inds.Add(start+i+1);}
  }
 }
 static float Hash(int i){unchecked{uint z=(uint)i*2654435761u;z=(z^(z>>16))*2246822519u;return (z^(z>>13))%65536/65536f;}}
 void Paint(){
  renderFrame++;normals.Clear();verts.Clear();colors.Clear();inds.Clear();
  float half=Max(4.2f,6.65f/Max(.6f,lens.aspect))*(Front?1:1-.19f*closeUp),w=half*lens.aspect+1;
  lens.orthographicSize=half;
  lens.transform.position=new Vector3(cam+(steady?0:shake*Sin(clock*106)),camY+(steady?0:shake*Cos(clock*81)),-10);
  float b=camY-1.65f,L=cam-w,R=cam+w;
  mat.SetVector(DistrictID,new Vector4(cam,b,clock,level));
  Sky(L,w,b);
  for(int i=0;i<43;i++){
   float a=L+Repeat(Hash(i)*24-clock*.033f-cam*.08f,24)-2,h=b+1.8f+Hash(i+33)*4.8f;
   Line(new(a,h),new(a+Hash(i+7)*5,h+.1f),.015f+Hash(i+11)*.11f,Palette(i%3==0?0xffdf9c:0xac425f,0x7fabdf,0xe74b32,0xd1ebff,.21f),0);
  }
  for(int layer=0;layer<(level==3?0:level==0?3:2);layer++){
   float par=layer==0?.11f:layer==1?.25f:.48f,step=.65f+layer*.63f;
   C c=layer==0?Palette(0xeb8267,0x344f84,0xb3433b,0x6888b5):layer==1?Palette(0xb35564,0x253261,0x782534,0x465781):Palette(0x693453,0x151832,0x461c32,0x2c3455);
   int first=FloorToInt((cam*par-w)/step)-1;
   for(int i=first;i<first+2*w/step+4;i++){
    int seed=i+layer*132;float a=cam*(1-par)+i*step,d=step*(.54f+Hash(seed+51)*.58f);
    float top=b*(1-par)+.55f+Hash(seed+25)*(2.2f+.55f*layer)-layer*.61f;
    if(Hash(seed+9)>.86f)top+=1.7f;
    if(Front&&Abs(a+d*.5f-cam-(page==Page.Routes?0:3.64f))<2.3f)top=Min(top,b+.96f+Hash(seed));
    Grad(a,b-8,d,top-b+8,Palette(0xfe8060,0x195a87,0xcf4620,0x719ebf),c);
    Rect(a,top-.02f,d,.05f,c);Rect(a+d*.13f,top,d*.46f,.17f,c);
    if(i%3==0){
     Rect(a+d*.3f,top,.034f,.8f,c);Rect(a+d*.44f,top,.02f,.51f,c);
     Rect(a+d*.3f,top+.78f,.045f,.04f,sun);
    }
    if(layer>0){
     Rect(a,top-5,.05f,5,Palette(0xffaf79,0x67cfff,0xf38350,0xccefff,.42f));
     for(int j=0;j<11;j++)for(int q=0;q<4;q++)if(Hash(seed*31+j*7+q)>.63f)
      Rect(a+d*(.14f+.21f*q),top-.24f-j*.23f,d*.115f,.047f,Palette(0xffbc78,0x61c7ed,0xff782e,0xffefc7,.62f));
     if(i%4==0)Rect(a+d*.78f,top-2,.046f,1.92f,Hex(0xff695b));
    }
   }
  }
  Machines(L,R,b);
  Skyline(L,R,b);if(level==0)for(int i=-1;i<14;i++){
   float a=cam*.38f+i*13-3;
   if(a<L-14||a>R+1)continue;
   C c=Palette(0x472847,0x101627,0x331323,0x222843);
   Rect(a-.18f,-5,.36f,9.55f,c);Rect(a-.47f,4.24f,.94f,.12f,c);Rect(a-.04f,4.5f,.08f,.69f,c);
   Rect(a-.055f,5.16f,.11f,.07f,red);
   if(!Front)for(int j=0;j<26;j++){
    float t=j/26f,u=(j+1)/26f;
    for(int n=0;n<2;n++)Line(new(a+13*t,4.3f-(5+n)*t*(1-t)),new(a+13*u,4.3f-(5+n)*u*(1-u)),.019f,c);
   }
   // Track and bridge are drawn together in Commuter.
  }
  if(level==0)Commuter(L,R,b);
  Grad(L,b-4,2*w,6.7f,Palette(0xff6857,0x2284ae,0xfa4827,0x86ccf7,.54f),Palette(0xffb778,0x597fd1,0xff7722,0xccffff,0));
  if(level==0)for(int j=0;j<9;j++){
   float a=cam+Repeat(9+Hash(j)*3-clock*.52f,24)-15,h=b+3.7f+Hash(j+12)*1.35f;
   for(int i=-1;i<=1;i+=2)Line(new(a,h),new(a+i*.105f,h+.05f*Sin(clock*6+j)),.031f,deep,0);
  }
  if(Front)Portrait(w,b);
  else {
  foreach(var r in roofs){
   if(r.b<L||r.a>R)continue;
   float h=r.h,d=r.b-r.a;C rail=Palette(0x492841,0x103652,0x693529,0xb6cada);
   for(float a=r.a+.22f;a<r.b-.6f;a+=2){
    if(a<L-3||a>R)continue;
    if(Hash((int)a)>.49f){
     Rect(a,h,.05f,.81f,rail);Rect(a,h+.78f,Min(2,r.b-a),.045f,rail);Rect(a,h+.4f,Min(2,r.b-a),.027f,rail);
    }
   }
   Rect(r.a,h-12,d,12,black);Skin(r.a,h-.52f,d,.50f,0,Palette(0x493744,0x263a58,0x422638,0x627991));Rect(r.a,h-.035f,d,.035f,Accent);
   for(float a=r.a+.28f;a<r.b-.35f;a+=1.36f){
    if(a<L-2||a>R)continue;
    float len=Min(1.17f,r.b-a-.12f);
    StreetFinish(a,h,len);
    Skin(a,h-5,len,4.54f,level==2?3:0,Palette(0x573749,0x28385a,0x6e3c3a,0x465b76));Rect(a,h-1.28f,len,.6f,black);
    for(int q=0;q<5;q++)Rect(a,h-.74f-q*.1f,len,.026f,Palette(0x4f3044,0x182a47,0x512539,0x354964));
    Rect(a,h-1.59f,len,.06f,black);Rect(a,h-2.22f,len,.46f,black);
    if(Hash((int)a)>.56f)Rect(a+.06f,h-1.9f,len*.45f,.046f,red);
   }
   for(int side=0;side<2;side++){float edge=side==0?r.a:r.b-.71f;
    for(int j=0;j<4;j++)Line(new(edge+j*.16f,h-.24f),new(edge+j*.16f+.095f,h-.095f),.08f,gold);
   }
  }
  Facade(L,R);ForkPaint(L,R);TrialArt(L,R);
  foreach(float a in crates)if(a>L-2&&a<R+2)Cargo(a,Floor(a));
  foreach(float a in gates)if(a>L-2&&a<R+2)Shutter(a,Floor(a));
  foreach(float a in posts){
   if(a==0||a<L-1||a>R+1)continue;
   float h=Floor(a);
   C flag=posts[stage]>=a?ice:gold;
   Rect(a,h,.054f,2.84f,deep);Rect(a-.017f,h+2.81f,.088f,.12f,flag);
   // A small rippling pennant repeats the three strokes on the start sign.
   for(int i=0;i<14;i++){
    float u=i/14f;
    float waveY=h+2.22f+.086f*u*Sin(a+clock*4.5f-5*u);
    Rect(a+.045f+i*.067f,waveY+.08f*Max(0,i-10),.069f,.52f-.08f*Max(0,i-10),flag);
   }
   for(int j=0;j<3;j++)Line(new(a+.16f+j*.155f,h+2.34f),new(a+.27f+j*.155f,h+2.61f),.088f,deep);
  }
  if(level==3){
   // The summit lip is higher than a normal jump. Mark the catch point.
   float lip=Floor(209.1f);
   Rect(209,lip-.08f,1.65f,.105f,ice);
   for(int j=0;j<3;j++){
    float h=lip-.5f-j*.34f;
    Line(new(209.12f,h),new(209.36f,h+.14f),.045f,ice);
    Line(new(209.36f,h+.14f),new(209.60f,h),.045f,ice);
   }
  }
  // Paint the takeoff zone only on the roof's final stretch.
  foreach(var roof in roofs)if(roof.b<End&&Abs(roof.b-cam)<w+2){
   for(int q=0;q<3;q++){
    float p=roof.b-1.41f+q*.43f;
    Line(new(p,roof.h-.19f),new(p+.09f,roof.h-.12f),.035f,ice);
    Line(new(p+.09f,roof.h-.12f),new(p,roof.h-.05f),.035f,ice);
   }
  }
  Devices();
  Lift();
  foreach(var g in foes){
   if(g.fall>=1)continue;
   if(Abs(g.x-cam)>w+.72f)continue;
   Oval(new(g.x-g.recoil,g.y+.016f),.44f,.045f,black);
   Body(g.x-g.recoil,g.y,g.dir,g);
   if(g.hp>0){
    Rect(g.x-.42f,g.y+2.19f,.84f,.068f,black);Rect(g.x-.42f,g.y+2.19f,.84f*g.hp/g.maxHP,.068f,Boss(g)?red:Trim(g));
    if(g.braced){
     Rect(g.x-.43f,g.y+2.28f,.86f,.07f,ice);
     for(int j=-1;j<=1;j++)Rect(g.x+j*.21f,g.y+2.27f,.032f,.09f,black);
    }
    if(g.wind>0){Rect(g.x-.42f,g.y+2.06f,.84f*(1-g.wind/(Boss(g)?Tell:Warning(g))),.05f,gold);Oval(new(g.x,g.y+2.53f),.15f,.15f,red);Rect(g.x-.023f,g.y+2.49f,.046f,.14f,sun);Rect(g.x-.023f,g.y+2.42f,.046f,.042f,sun);}
   }
  }
  if(dash>0)for(int i=1;i<=9;i++)Line(new(x-dir*Hash(i)*2,y+i*.17f),new(x,y+i*.17f),.035f,ice);
  if(Floor(x)>-10)Oval(new(x,deck!=0?y:Support(x,y)),.42f,.04f,black);
  if(!won||arrival>.71f)Body(x,y,dir,null);if(!won)PowerArt();
  foreach(var p in sparks)Line(p.p,p.p-p.u*.046f,.032f,p.color,0);
  }
  Weather(L,w,b);
  if(Front&&page!=Page.Routes){
   float halfWidth=Min(half*lens.aspect,half*16/9);
   float left=cam-halfWidth*.096f,right=cam+halfWidth*.34f;
   C dark=Hex(0x090d18,.978f);
   Rect(L,camY-half,left-L,half*2,dark);
   Quad(new(left,camY-half),new(left,camY+half),new(right,camY+half),new(right,camY-half),dark,Hex(0x090d18,0));
  }
  foreach(var actor in cast)if(actor.frame!=renderFrame&&actor.root.activeSelf)actor.root.SetActive(false);
  mat.SetVector(EdgeID,(Vector4)Accent);mesh.Clear();mesh.SetVertices(verts,0,verts.Count,UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(inds,0,false);mesh.bounds=new Bounds(new Vector3(cam,camY,0),new Vector3(2*w+8,half*2+8,16));
 }
}
}
