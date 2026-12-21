using UnityEngine;
using static UnityEngine.Mathf;
using C=UnityEngine.Color;
using V=UnityEngine.Vector2;
namespace Relay {
public partial class NightRun {
 bool Front=>page!=Page.Run&&Application.isPlaying;
 C Palette(int a,int b,int c,int d,float alpha=1)=>Hex(level==0?a:level==1?b:level==2?c:d,alpha);
 C Accent=>Palette(0xffb279,0x63e8ff,0xff7754,0xb9ffdc);
 void Sky(float L,float w,float b){
  C horizon=Palette(0xff9567,0x317ca4,0xf85a28,0x80bbd7);
  C mid=Palette(0xffbc78,0x334580,0xc33d34,0x627eb9);
  C top=Palette(0xbf546e,0x101932,0x401e32,0x1a3255);
  Grad(L,b-9,w*2,9,Hex(0x592843),horizon);
  Grad(L,b,w*2,2.6f,horizon,mid);
  Grad(L,b+2.6f,w*2,2.6f,mid,top);
  Grad(L,b+5.2f,w*2,8,top,Hex(0x12142b));
  if(level==1||level==3)for(int i=0;i<155;i++){
   float a=L+Repeat(Hash(i)*w*2-cam*.035f,2*w),h=b+2+Hash(i+71)*6;
   Rect(a,h,.017f,.018f,Hex(0xffffff,.25f+.2f*Sin(i+clock*2)));
  }
  if(level==3)for(int j=0;j<2;j++)for(int i=0;i<100;i++){
   float a=L+i*w*.02f,e=a+w*.02f;
   float h=b+3.7f+j+.55f*Sin(clock*.4f+a*.76f)+.45f*Cos(a*.5f);
   float k=b+3.7f+j+.55f*Sin(clock*.4f+e*.76f)+.45f*Cos(e*.5f);
   Quad(new(a,h),new(e,k),new(e,k+1.6f),new(a,h+1.6f),Hex(0x72ffcf,.21f),Hex(0x72ffcf,0));
  }
  V s=new(cam+(Front?(page==Page.Routes?0:3.64f):2.35f-cam*.013f),b+(Front?3.44f:3.24f));
  float r=Front?1.43f:level==1?.68f:1.13f;
  for(int i=8;i>0;i--)Oval(s,r+i*.17f,r+i*.17f,Palette(0xffbb58,0x81cfff,0xea441a,0xbcefff,.048f),56);
  Oval(s,r,r,Palette(0xfff2ba,0xe0faff,0xff9547,0xe7ffff),80);
  if(level==1)for(int i=0;i<9;i++)Oval(s+new V(Sin(i*3)*r*.65f,Cos(i*47)*r*.51f),.05f+i*.009f,.07f,Hex(0x9acfec,.32f));
  if(level==3)for(int layer=0;layer<2;layer++)for(int i=-5;i<7;i++){
   float a=cam+i*4-Repeat(cam*.09f,4),h=b+1.55f+Hash(i+layer)*2.3f-layer;
   C c=layer==0?Hex(0x496497):Hex(0x374f78);
   Quad(new(a-4,b-1),new(a+4,b-1),new(a,h),new(a,h),c,c);
   Quad(new(a-1,h-(h-b+1)*.25f),new(a+.35f,h-.84f),new(a,h),new(a,h),Hex(0xbddeeb),C.white);
  }
 }
 void Machines(float L,float R,float b){
  if(level==0)return;
  float scroll=cam*.44f;
  for(int i=FloorToInt((L-scroll)/9)-1;i<=(R-scroll)/9;i++){
   float a=scroll+i*9+2,h=b*.3f+2.45f+Hash(i)*1.33f;
   C c=Palette(0,0x182141,0x391a2c,0x2c3857);
   if(level==1){
    Rect(a,h-5,1.65f,5,c);Rect(a+.24f,h,.85f,.26f,c);
    for(int j=0;j<17;j++){
     Rect(a+.09f,h-.2f-j*.25f,1.25f,.038f,Hex(0x375485));
     if(j%3!=0)Rect(a+.17f+Hash(j)*.56f,h-.2f-j*.25f,.35f,.035f,Hex(0x68dffb));
    }
    Rect(a+1.43f,h-3,.056f,3,Hex(0xfe52ac));Rect(a+.53f,h,.04f,.87f,c);
    Oval(new(a+.55f,h+.87f),.053f,.053f,red);
   }else if(level==2){
    for(int j=0;j<3;j++){
     float p=a+j*.86f,t=h-j*.4f;
     for(int n=0;n<12;n++){float u=Repeat(n/12f+clock*.26f,1);Oval(new(p-u*1.65f,t+u*2),.22f+u*.54f,.32f+u*.33f,Hex(0x30172e,.19f*(1-u)));}
     Line(new(p,-4),new(p,t),.81f,c,.33f);
     for(int q=0;q<3;q++)Rect(p-.23f,t-.3f-q*.19f,.46f,.07f,Hex(0xff6435));
     Rect(p-.25f,t,.5f,.066f,gold);
    }
   }else{
    Line(new(a,-3),new(a,h),.22f,c,.056f);
    for(int j=0;j<3;j++){float angle=clock*1.4f+j*PI*2/3+i;
     Line(new(a,h),new(a+Cos(angle)*1.36f,h+Sin(angle)*1.36f),.149f,c,.012f);}
    Oval(new(a,h),.105f,.105f,c);Oval(new(a,h),.038f,.038f,red);
   }
  }
 }
 void Weather(float L,float w,float b){
  for(int i=0;i<(level==1?230:level==3?158:56);i++){
   float a=L+Repeat(Hash(i)*2*w-clock*(level==1?3:.72f)-cam*1.21f,2*w);
   float h=b-4+Repeat(Hash(i+17)*12+clock*(level==1?-13:level==3?-1.3f:level==2?1.26f:.38f),12);
   if(level==3)Oval(new(a+Sin(clock+i)*.21f,h),.011f+i%4*.004f,.016f,Hex(0xd4fcff,.71f),5);
   else if(level==1)Line(new(a,h),new(a+.073f,h+.29f),.012f,Hex(0x88dfff,.44f),0);
   else Line(new(a,h),new(a+.06f,h-.044f),.026f,Hex(0xffde90,.8f),0);
  }
 }
 void Devices(){
  for(int i=0;i<collected.Length;i++)if(!collected[i]){
   float a=StartX(i),h=StartY(i)+.09f*Sin(clock*4+i);
   Oval(new(a,h),.276f,.276f,Hex(0xffb553,.19f));
   for(int side=-1;side<=1;side+=2){
    Line(new(a,h+.19f),new(a+.135f*side,h),.043f,sun);
    Line(new(a,h-.19f),new(a+.135f*side,h),.043f,sun);
   }
   Oval(new(a,h),.051f,.06f,gold);
  }
  foreach(float a in route.coils){
   float h=Floor(a);
   Grad(a-.83f,h,1.66f,.76f,Hex(0xff2337,.67f),Hex(0xea3245,0));
   Rect(a-.81f,h,1.62f,.134f,black);
   for(int i=0;i<9;i++){
    float p=a-.77f+i*.189f;
    Line(new(p,h+.09f),new(p,h+.37f),.126f,red,.028f);
    if(i<8)Line(new(p,h+.32f+.075f*Sin(clock*30+i)),new(p+.189f,h+.32f+.075f*Sin(clock*30+i+1)),.024f,sun);
   }
  }
  for(int i=0;i<passed.Length;i++){
   float a=route.screens[i],h=Floor(a);
   Rect(a-2.75f,h-.09f,2.18f,.09f,ice);
   if(passed[i])continue;
   Rect(a-.3f,h,.6f,3.7f,Hex(0xb735ff,.38f));
   Rect(a-.28f,h,.045f,3.7f,Hex(0xf78dff));Rect(a+.25f,h,.045f,3.7f,Hex(0xf78dff));
   for(int j=0;j<14;j++)Rect(a-.25f,h+Repeat(j*.26f+clock,3.7f),.5f,.04f,Hex(0xffe4ff,.61f));
   Rect(a-CapHalf,h+3.7f,2*CapHalf,.14f,black);
   Rect(a-CapHalf,h+PhaseTop-.06f,2*CapHalf,.06f,ice);
   for(int side=-1;side<=1;side+=2){
    float lip=a+side*ShelfOffset-ShelfHalf;
    Rect(lip,h+PhaseStep-.19f,2*ShelfHalf,.19f,deep);
    Rect(lip,h+PhaseStep-.06f,2*ShelfHalf,.06f,ice);
    for(int n=0;n<3;n++)Rect(lip+.12f+n*.15f,h+PhaseStep-.15f,.08f,.045f,Accent);
   }
  }
  if(shock>0)Oval(new(x,y),2.3f*(1-shock/.26f),.09f,Hex(0x95ffef,shock*3));
 }
 void Portrait(float w,float b){
  float px=page==Page.Routes?cam:cam+Min(4.15f,(w-1)*.5f),h=b-(page==Page.Routes?-.22f:page==Page.Skills?.37f:.71f);
  Grad(cam-w,h-6,2*w,6,black,Hex(0x17172b));Rect(cam-w,h,2*w,.035f,Accent);
  // Extend the district's rooftop materials and signal markings onto the dispatch deck.
  Color signal=Accent;signal.a=.28f;
  Skin(cam-w,h-.32f,w*2,.31f,0,Hex(0x4b4960));
  for(int s=-1;s<=1;s+=2){
   float post=px+s*2.44f;
   Rect(Min(post,px+s*6),h+.49f,3.56f,.047f,deep);
   Rect(Min(post,px+s*6),h+.84f,3.56f,.046f,deep);
   Rect(post-.04f,h,.08f,.92f,deep);
   Rect(post-.06f,h+.78f,.12f,.15f,Accent);
   for(int j=0;j<3;j++){
    float q=px+s*(1.55f+j*.18f);
    Line(new(q,h-.22f),new(q+.085f,h-.06f),.064f,Accent);
   }
  }
  Grad(px-1.5f,h,3,.38f,signal,Hex(0x060b15,0));
  Rect(px-1.56f,h,3.12f,.046f,Accent);
  Oval(new(px,h+.03f),1.47f,.088f,black);
  Body(px,h,1,null);
 }
}
}
