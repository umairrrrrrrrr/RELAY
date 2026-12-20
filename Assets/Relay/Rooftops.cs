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
 void Oval(V p,float w,float h,C c,int count=12){
  int start=verts.Count;Point(p,c);
  for(int i=0;i<=count;i++){
   float t=i*PI*2/count;Point(p+new V(Cos(t)*w,Sin(t)*h),c);
   if(i>0){inds.Add(start);inds.Add(start+i);inds.Add(start+i+1);}
  }
 }
 static float Hash(int i){unchecked{uint z=(uint)i*2654435761u;z=(z^(z>>16))*2246822519u;return (z^(z>>13))%65536/65536f;}}
 void Paint(){
  renderFrame++;normals.Clear();verts.Clear();colors.Clear();inds.Clear();
  float half=Max(4.2f,6.65f/Max(.6f,lens.aspect))*(Front?1:1-.22f*closeUp),w=half*lens.aspect+1;
  lens.orthographicSize=half;
  lens.transform.position=new Vector3(cam+(steady?0:shake*Sin(clock*174)),camY+(steady?0:shake*Cos(clock*139)),-10);
  float b=camY-1.65f,L=cam-w,R=cam+w;
  Sky(L,w,b);
  for(int i=0;i<43;i++){
   float a=L+Repeat(Hash(i)*24-clock*.033f-cam*.08f,24)-2,h=b+1.8f+Hash(i+33)*4.8f;
   Line(new(a,h),new(a+Hash(i+7)*5,h+.1f),.015f+Hash(i+11)*.11f,Palette(i%3==0?0xffdf9c:0xac425f,0x7fabdf,0xe74b32,0xd1ebff,.21f),0);
  }
  for(int layer=0;layer<3;layer++){
   float par=layer==0?.11f:layer==1?.25f:.48f,step=.65f+layer*.63f;
   C c=layer==0?Palette(0xeb8267,0x344f84,0xb3433b,0x6888b5):layer==1?Palette(0xb35564,0x253261,0x782534,0x465781):Palette(0x693453,0x151832,0x461c32,0x2c3455);
   int first=FloorToInt((cam*par-w)/step)-1;
   for(int i=first;i<first+2*w/step+4;i++){
    int seed=i+layer*132;float a=cam*(1-par)+i*step,d=step*(.54f+Hash(seed+51)*.58f);
    float top=b*(1-par)+.55f+Hash(seed+25)*(2.2f+.55f*layer)-layer*.61f;
    if(Hash(seed+9)>.86f)top+=1.7f;
    if(Front&&Abs(a+d*.5f-cam-3.64f)<2.3f)top=Min(top,b+.96f+Hash(seed));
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
  for(int i=-1;i<14;i++){
   float a=cam*.38f+i*13-3;
   if(a<L-14||a>R+1)continue;
   C c=Palette(0x472847,0x101627,0x331323,0x222843);
   Rect(a-.18f,-5,.36f,9.55f,c);Rect(a-.47f,4.24f,.94f,.12f,c);Rect(a-.04f,4.5f,.08f,.69f,c);
   Rect(a-.055f,5.16f,.11f,.07f,red);
   if(!Front)for(int j=0;j<26;j++){
    float t=j/26f,u=(j+1)/26f;
    for(int n=0;n<2;n++)Line(new(a+13*t,4.3f-(5+n)*t*(1-t)),new(a+13*u,4.3f-(5+n)*u*(1-u)),.019f,c);
   }
   Rect(a,1,13,.18f,c);Rect(a,1.29f,13,.04f,c);
   for(int j=0;j<13;j++)Line(new(a+j,1),new(a+j+1,.68f),.06f,c);
  }
  Grad(L,b-4,2*w,6.7f,Palette(0xff6857,0x2284ae,0xfa4827,0x86ccf7,.96f),Palette(0xffb778,0x597fd1,0xff7722,0xccffff,0));
  for(int j=0;j<9;j++){
   float a=cam+Repeat(9+Hash(j)*3-clock*.52f,24)-15,h=b+3.7f+Hash(j+12)*1.35f;
   for(int i=-1;i<=1;i+=2)Line(new(a,h),new(a+i*.105f,h+.05f*Sin(clock*6+j)),.031f,deep,0);
  }
  if(Front)Portrait(w,b);
  else {
  foreach(var r in roofs){
   if(r.b<L||r.a>R)continue;
   float h=r.h,d=r.b-r.a;C rail=Hex(0x492841);
   for(float a=r.a+.22f;a<r.b-.6f;a+=2){
    if(a<L-3||a>R)continue;
    if(Hash((int)a)>.49f){
     Rect(a,h,.05f,.81f,rail);Rect(a,h+.78f,Min(2,r.b-a),.045f,rail);Rect(a,h+.4f,Min(2,r.b-a),.027f,rail);
    }
   }
   Rect(r.a,h-12,d,12,black);Rect(r.a,h-.17f,d,.15f,Hex(0x38223a));Rect(r.a,h-.035f,d,.035f,gold);
   for(float a=r.a+.28f;a<r.b-.35f;a+=1.36f){
    if(a<L-2||a>R)continue;
    float len=Min(1.17f,r.b-a-.12f);
    Rect(a,h-5,len,4.54f,deep);Rect(a,h-1.28f,len,.6f,black);
    for(int q=0;q<5;q++)Rect(a,h-.74f-q*.1f,len,.026f,Hex(0x312039));
    Rect(a,h-1.59f,len,.06f,black);Rect(a,h-2.22f,len,.46f,black);
    if(Hash((int)a)>.56f)Rect(a+.06f,h-1.9f,len*.45f,.046f,red);
   }
   foreach(float edge in new[]{r.a,r.b-.71f}){
    for(int j=0;j<4;j++)Line(new(edge+j*.16f,h-.24f),new(edge+j*.16f+.095f,h-.095f),.08f,gold);
   }
  }
  foreach(float a in crates){
   float h=Floor(a);Rect(a-.51f,h,1.02f,.86f,black);Rect(a-.54f,h+.84f,1.08f,.07f,ice);
   for(int i=0;i<6;i++)Rect(a-.38f,h+.13f+i*.11f,.76f,.05f,Hex(0x40304a));
  }
  foreach(float a in gates){
   float h=Floor(a);Rect(a-.75f,h+.87f,1.5f,2.51f,black);Rect(a-.81f,h+3.27f,1.62f,.16f,deep);
   Rect(a-.75f,h+.87f,1.5f,.06f,red);
   for(int i=0;i<3;i++){
    Rect(a-.59f+.43f*i,h+1.9f,.29f,1.19f,deep);
    Line(new(a-.32f,h+1.58f+.19f*i),new(a,h+1.38f+.19f*i),.07f,gold);
    Line(new(a+.32f,h+1.58f+.19f*i),new(a,h+1.38f+.19f*i),.07f,gold);
   }
  }
  foreach(float a in posts){
   if(a==0)continue;
   float h=Floor(a);Rect(a,h,.065f,2.65f,deep);Rect(a,h+2,.46f,.61f,posts[stage]>=a?ice:gold);
   Rect(a+.12f,h+2.15f,.21f,.32f,deep);
  }
  Devices();
  Rect(End,1,.19f,4,black);Rect(End+.19f,1,2.75f,4,deep);Rect(End+.2f,1,.065f,3.8f,ice);Rect(End,4.8f,2.8f,.08f,ice);
  foreach(var g in foes){
   if(g.fall>=1)continue;
   if(Abs(g.x-cam)>w+3)continue;
   Oval(new(g.x,g.y+.016f),.44f,.045f,black);
   Body(g.x-g.recoil,g.y,g.dir,g);
   if(g.hp>0){
    Rect(g.x-.42f,g.y+2.19f,.84f,.068f,black);Rect(g.x-.42f,g.y+2.19f,.84f*g.hp/g.maxHP,.068f,red);
    if(g.wind>0){Rect(g.x-.42f,g.y+2.06f,.84f*(1-g.wind/Wind),.05f,gold);Oval(new(g.x,g.y+2.53f),.15f,.15f,red);Rect(g.x-.023f,g.y+2.49f,.046f,.14f,sun);Rect(g.x-.023f,g.y+2.42f,.046f,.042f,sun);}
   }
  }
  if(dash>0)for(int i=1;i<=9;i++)Line(new(x-dir*Hash(i)*2,y+i*.17f),new(x,y+i*.17f),.035f,ice);
  if(Floor(x)>-10)Oval(new(x,Floor(x)),.42f,.04f,black);
  Body(x,y,dir,null);
  foreach(var p in sparks)Line(p.p,p.p-p.u*.046f,.032f,p.color,0);
  }
  Weather(L,w,b);
  if(Front){
   float halfWidth=Min(half*lens.aspect,half*16/9);
   float left=cam-halfWidth*.096f,right=cam+halfWidth*.34f;
   C dark=Hex(0x090d18,.978f);
   Rect(L,camY-half,left-L,half*2,dark);
   Quad(new(left,camY-half),new(left,camY+half),new(right,camY+half),new(right,camY-half),dark,Hex(0x090d18,0));
  }
  foreach(var actor in cast)if(actor.frame!=renderFrame&&actor.root.activeSelf)actor.root.SetActive(false);
  mat.SetVector(EdgeID,(Vector4)Accent);mesh.Clear();mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(inds,0);
 }
}
}
