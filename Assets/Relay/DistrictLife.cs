using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
using C=UnityEngine.Color;
namespace Relay {
public partial class NightRun {
 static readonly int DistrictID=Shader.PropertyToID("_District");
 Texture2D skyNoise;
 void BakeAtmosphere(){
  const int n=256;
  skyNoise=new Texture2D(n,n,TextureFormat.RGBA32,true,true){name="RELAY | haze",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear};
  Color32[] data=new Color32[n*n];
  // Smooth opposite edges of each octave so the wind can carry the field indefinitely.
  for(int y0=0;y0<n;y0++)for(int x0=0;x0<n;x0++){
   float u=x0/(float)n,t=y0/(float)n,z=0,weight=.52f;
   for(int m=4;m<=64;m*=2){
    float a=17+u*m,b=13+t*m;
    z+=weight*Lerp(Lerp(PerlinNoise(a,b),PerlinNoise(a-m,b),Ease(u)),
      Lerp(PerlinNoise(a,b-m),PerlinNoise(a-m,b-m),Ease(u)),Ease(t));
    weight*=.51f;
   }
   data[y0*n+x0]=new C(z,Hash(x0+7919*y0),0,1);
  }
  skyNoise.SetPixels32(data);skyNoise.Apply(true,true);mat.SetTexture("_Haze",skyNoise);
 }
 void Glow(float a,float h,float w,float r,C tint){
  Rect(a-w,h-r,w*2,r*2,tint);
  int j=normals.Count-4;
  normals[j]=new(-1,-1,18);normals[j+1]=new(1,-1,18);
  normals[j+2]=new(1,1,18);normals[j+3]=new(-1,1,18);
 }
 void CloudBank(float L,float w,float b,V star){
  Glow(star.x,star.y,3.75f,3.43f,Palette(0xffce84,0x72ccff,0xff7230,0x76edff,.39f));
  Grad(L,b-.2f,2*w,6.6f,Palette(0xffb588,0x419bb5,0x914251,0xa9eaff,.15f),
       Palette(0xffdfb1,0x111938,0x281528,0x5485b3,.74f));
  for(int j=normals.Count-4;j<normals.Count;j++)normals[j]=new(0,0,16);
  if(level==0||level==2){
   for(int j=0;j<4;j++){
    float p=star.x-.5f+j*.32f;
    Quad(new(p-5,b-1),new(p-4.55f+j*.08f,b-1),new(p+.15f,star.y),new(p,star.y),Hex(0xffcf90,0),Hex(0xffe7b6,.104f));
   }
  }
 }
 void AlpineRange(float L,float R,float b){
  for(int layer=0;layer<3;layer++){
   float par=.064f+.065f*layer,offset=cam*(1-par);
   float span=4.6f-layer*.48f,foot=b-.84f-.32f*layer;
   for(int i=FloorToInt((L-offset)/span)-2;i<=(R-offset)/span+2;i++){
    int seed=i+77*layer;
    float a=offset+i*span+Hash(seed+33)*1.6f,h=b+2.65f+Hash(seed+9)*1.83f-layer*.83f;
    C shade=Hex(layer==0?0x6886ac:layer==1?0x425f8e:0x283e66);
    C face=Hex(layer==0?0x96bad2:layer==1?0x668cb2:0x466486);
    V peak=new(a,h);
    Quad(new(a-span,foot),new(a+.55f,foot),peak,peak,shade,face);
    Quad(new(a+.55f,foot),new(a+span,foot),peak,peak,shade,shade);
    float cap=(h-foot)*.26f;
    C white=Hex(layer==2?0x93bbce:0xd1ecf3);
    Quad(new(a-span*.34f,h-1.31f*cap),new(a-.29f,h-.62f*cap),peak,peak,face,white);
    Quad(new(a-.29f,h-.62f*cap),new(a+.28f,h-1.46f*cap),peak,peak,face,white);
    Quad(new(a+.12f,h-.66f*cap),new(a+span*.21f,h-.83f*cap),peak,peak,shade,white);
    Line(peak,new(a+.84f,foot),.044f,face,0);
   }
   Grad(L,foot,R-L,2.5f,Hex(0x89c3df,.48f),Hex(0x95d4ee,0));
  }
  float line=cam*.63f;
  for(int i=FloorToInt((L-line)*2.6f);i<(R-line)*2.6f+1;i++){
   float a=line+i/2.6f,h=b+.48f+.26f*Sin(i*.29f)+Hash(i)*.52f;
   Line(new(a,b-.5f),new(a,h),.79f,Hex(0x223d5e),0);
   Line(new(a-.15f,h-.43f),new(a,h),.14f,Hex(0x54749b),0);
  }
 }
 void Commuter(float L,float R,float b){
  float rail=b+2.08f;
  C iron=Hex(0x452745);
  for(int j=FloorToInt((L-cam*.38f)/6);j<=(R-cam*.38f)/6+1;j++){
   float a=cam*.38f+j*6;
   Rect(a-.14f,b-5,.28f,rail-b+5,iron);
   Line(new(a,b-.68f),new(a+1.7f,rail),.2f,iron);
   Line(new(a,b-.68f),new(a-1.7f,rail),.2f,iron);
   Rect(a,b-.6f,.041f,rail-b+.6f,Hex(0xf19a76));
  }
  Rect(L,rail-.19f,R-L,.19f,iron);Rect(L,rail-.04f,R-L,.04f,Hex(0xffbc83));
  // Position in the same parallax plane as the tracks, independent of camera zoom.
  float nose=cam*.38f+clock*3.6f;
  for(int j=FloorToInt((L-nose)/36);j<=(R+12-nose)/36;j++){
   float head=nose+j*36;
   for(int k=0;k<4;k++){
    float a=head-(k+1)*2.65f;
    if(a>R||a<L-3)continue;
    Grad(a,rail+.06f,2.56f,.67f,Hex(0x65314c),Hex(0xad5862));
    Rect(a+.2f,rail+.73f,1.93f,.058f,iron);
    Rect(a,rail+.16f,2.56f,.05f,Hex(0xff9570));
    for(int i=0;i<6;i++)Rect(a+.12f+i*.396f,rail+.34f,.314f,.23f,Hash(k*7+i)>.23f?Hex(0xffce8e):iron);
    Rect(a+.18f,rail,2.18f,.094f,iron);
   }
   if(head>L-2&&head<R+1){
    Quad(new(head-.14f,rail+.11f),new(head+.24f,rail+.11f),new(head-.09f,rail+.73f),new(head-.14f,rail+.73f),iron,iron);
    Glow(head+.15f,rail+.22f,.84f,.39f,Hex(0xffbf73,.68f));
    Rect(head+.07f,rail+.2f,.16f,.064f,sun);
   }
  }
 }
 void Harbor(float L,float R,float b){
  float water=b+.35f;
  float offset=cam*.52f-clock*.89f;
  for(int i=FloorToInt((L-offset-4)/19);i<=(R-offset+1)/19;i++){
   float a=offset+i*19,z=water+.036f*Sin(clock*2+i);
   C hull=Hex(0x111932);
   Quad(new(a+.39f,z),new(a+3.94f,z),new(a+4.18f,z+.53f),new(a,z+.53f),hull,Hex(0x243056));
   Rect(a+.53f,z+.52f,2.97f,.58f,hull);
   Rect(a+.55f,z+1.1f,2.7f,.064f,Hex(0x63e8ff));
   Rect(a+2.47f,z+1.13f,.035f,.49f,hull);
   for(int k=0;k<9;k++)Rect(a+.65f+k*.307f,z+.65f,.208f,.32f,k%4==0?Hex(0xff81bc):Hex(0x4683af));
   Glow(a+2.48f,z+1.63f,.4f,.38f,Hex(0xff2881,.7f));
   Rect(a+2.42f,z+1.6f,.11f,.06f,Hex(0xff79bd));
   for(int k=0;k<14;k++){
    float p=a+.27f*k+Sin(clock*4+k)*.21f;
    Rect(p,water-.1f-Hash(k)*.86f,.53f,.041f,Hex(k%3==0?0xff65bc:0x43d9ff,.62f));
   }
   Line(new(a+3.9f,z+.036f),new(a+6.2f,z+.21f),.095f,Hex(0x94edff,.48f),0);
  }
 }
 void Pour(float a,float b,int index){
  float t=clock+index*2.6f;
  float heat=.55f+.45f*Sin(t*1.32f);
  C ember=Hex(0xff621f,.39f+.19f*heat);
  float p=a+2.18f;
  Rect(p-.39f,b+1.84f,.78f,.38f,deep);
  Rect(p-.31f,b+1.84f,.62f,.073f,Hex(0xffb436));
  Glow(p,b+.48f,2.47f,2.87f,ember);
  float d=.09f+.17f*heat;
  Grad(p-d,b-2,d*2,3.84f,Hex(0xec4a27),Hex(0xffb060));
  for(int k=0;k<12;k++){
   float y0=b+1.61f-Repeat(t*3.16f+Hash(k)*3.38f,3.38f);
   Rect(p+(Hash(k+3)-.5f)*d*1.8f,y0,.029f,.226f,Hex(0xfff5ad,.74f));
  }
  for(int k=0;k<16;k++){
   float u=Repeat(t*.39f+Hash(16+k),1);
   float px=p+.93f*Sin(k*14+u*3)*u,py=b-.46f+2*u;
   Line(new(px,py),new(px+.024f,py+.125f),.034f,Hex(0xffd888,1-u),0);
  }
 }
 void StreetFinish(float a,float h,float len){
  C copper=Palette(0xa36055,0x3a5784,0x6b3031,0x55768d);
  Skin(a,h-.49f,len,.44f,level==2?3:level==1?2:0,copper);
  Grad(a,h-.49f,len,.42f,Hex(0x090a17,.64f),Hex(0x111329,0));
  Rect(a,h-.5f,len,.041f,black);
  Rect(a+.06f,h-.39f,len-.12f,.026f,Palette(0xff9859,0x4ec7fa,0xff5f20,0xc9eaf6,.49f));
  if(len>.75f){
   Rect(a+.037f,h-.47f,.04f,.38f,Hex(0x11101e,.56f));
   Rect(a+.084f,h-.45f,.024f,.38f,Hex(0xf4ebcc,.3f));
  }
  if(level==1){
   float shimmer=.17f+.18f*Sin(clock*2.2f+a);
   Grad(a,h-.37f,len,.32f,Hex(0x364060,0),Hex(Hash((int)a)>.65f?0xff50a7:0x66ecff,shimmer));
  }
 }
 void TrimCase(float a,float h){
  Color shell=Palette(0xde9662,0x4398bc,0xcf623c,0xb7dcea);
  Skin(a-.48f,h+.12f,.96f,.64f,level==2?3:2,shell);
  Grad(a-.48f,h+.12f,.96f,.64f,Hex(0x0c1021,.57f),Hex(0x101735,.02f));
  if(level==0){
   for(int j=-1;j<=1;j++)Rect(a-.38f,h+.39f+.17f*j,.76f,.046f,deep);
   Line(new(a-.33f,h+.14f),new(a+.33f,h+.74f),.08f,Hex(0xd79766));
  }else if(level==1){
   for(int j=-1;j<=1;j++){
    Rect(a-.39f,h+.38f+j*.16f,.78f,.105f,black);
    Rect(a-.32f,h+.41f+j*.16f,.64f,.043f,Hex(0x74ddff));
   }
   Glow(a,h+.46f,.69f,.57f,Hex(0x18e7ff,.34f));
  }else if(level==2){
   for(int j=-2;j<=2;j++){
    Rect(a+j*.156f-.055f,h+.19f,.11f,.49f,black);
    Grad(a+j*.156f-.035f,h+.215f,.07f,.43f,Hex(0xff520c),Hex(0xffcc74));
   }
   Glow(a,h+.35f,.78f,.59f,Hex(0xff590c,.45f));
  }else{
   for(int s=-1;s<=1;s+=2)Line(new(a-.31f,h+.45f+s*.24f),new(a+.31f,h+.45f-s*.24f),.078f,Hex(0xe5f7fa));
   Rect(a-.58f,h+.727f,1.16f,.095f,Hex(0xd3f3fa));
  }
  for(int s=-1;s<=1;s+=2)Rect(a+s*.43f-.035f,h+.09f,.07f,.68f,deep);
 }
}
}
