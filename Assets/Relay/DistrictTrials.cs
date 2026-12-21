using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
namespace Relay {
public partial class NightRun {
 // Replace selected stock obstacles, keeping the original checkpoint and gap rhythm.
 static readonly float[][] trials={
  new float[]{8,48,87},new float[]{18,42,68,115},
  new float[]{6,71,126,180},new float[]{6,72,99,151,196}
 };
 static readonly string[] trialHints={"J   /   BREAK BARRIER","S   /   DUCK SCANNER","SPACE   /   JUMP VENT","S   /   SLIDE INTO WIND"};
 static readonly string[] trailTitles={"Rookie","Courier","Ghost","Vanguard","Legend"};
 int seals,claimDay,cleans,broken,missed;
 bool promoted,dailyPaid;
 int Today=>(int)(System.DateTime.UtcNow.Date.Ticks/System.TimeSpan.TicksPerDay);
 int DailyRoute=>Today%4;
 int Tier=>Bits(seals)+((seals>>3)&1);
 float[] Stations=>trials[level];
 int FullMask=>(1<<Stations.Length)-1;
 void StartTrials(){
  cleans=broken=missed=0;promoted=dailyPaid=false;
 }
 void SettleTrials(){
  promoted=cleans==FullMask&&(seals&(1<<level))==0;
  if(promoted){seals|=1<<level;earned+=100;}
  dailyPaid=level==DailyRoute&&Today>claimDay&&CountTokens()>=3;
  if(dailyPaid){claimDay=Today;earned+=75;}
 }
 void Career(){
  Box(662,90,574,62,Hex(0x080e1d,.93f));
  Text(686,106,trailTitles[Tier].ToUpperInvariant()+"   /   "+Tier+" OF 4 SEALS",16,gold);
  for(int i=0;i<4;i++)Box(989+i*56,103,49,7,(seals&(1<<i))!=0?gold:Hex(0x454c60));
  Text(686,135,Today<=claimDay?"DAILY COMPLETE    /    New assignment at 00 UTC":"DAILY   /   "+routes[DailyRoute].name+"   /   Finish with 3 signals   +75 CR",16,paper);
 }
 float Scan(int i)=>1.65f+.68f*Sin(clock*2.6f+i*2);
 float Heat(int i)=>Repeat(clock+i*.65f,2.4f);
 void RunTrials(float dt){
  if(death>0)return;
  for(int i=0;i<Stations.Length;i++){
   float a=Stations[i],d=x-a,h=y-Floor(a);
   int bit=1<<i;
   if(level==0&&(broken&bit)==0&&Abs(d)<1.34f&&h<1.35f){
    if(hit>0||dash>0||dive){
     broken|=bit;Burst(a,y+.72f,19,gold);Fx("armor0",.53f);shake=.08f;
    }else if(flight<=0&&Abs(d)<.49f){x=a+Sign(d)*.5f;v=0;Note("BARRICADE");}
   }
   if(level==1&&Abs(d)<.77f&&dash<=0&&Scan(i)>h&&Scan(i)<h+(slide>0?.81f:1.72f)){
    missed|=bit;Hurt(d<0?-1:1);
   }
   if(level==2&&Abs(d)<.77f&&Heat(i)<1.16f&&h<1.24f&&dash<=0){
    missed|=bit;Hurt(d<0?-1:1);
   }
   if(level==3&&Abs(d)<1.55f&&dash<=0&&slide<=0&&h<1.65f){
    if(v>0)v=Min(v,Max(2.7f,v-dt*63));
    if(Abs(d)<.55f)missed|=bit;
   }
   if(d>(level==3?1.56f:.91f)&&(cleans&bit)==0&&(missed&bit)==0){
    cleans|=bit;Gain(30,"CLEAN PASS");Burst(a,Floor(a)+1,7,Accent);
   }
  }
 }
 int CleanCount=>Bits(cleans)+Bits(cleans>>3);
 void TrialArt(float L,float R){
  for(int i=0;i<Stations.Length;i++){
   float a=Stations[i],h=Floor(a);if(a<L-2||a>R+2)continue;
   if(level==0){
    if((broken&(1<<i))!=0)continue;
    Skin(a-.36f,h,.72f,1.37f,3,Hex(0x935547));
    for(int j=0;j<5;j++){
     float z=h+.06f+j*.27f;
     Skin(a-.29f,z,.58f,.218f,2,Hex(0xe56c41));
     Line(new(a-.24f,z),new(a-.04f,z+.22f),.1f,gold);
     Line(new(a+.08f,z),new(a+.26f,z+.22f),.1f,gold);
    }
    Rect(a-.38f,h+1.37f,.76f,.07f,ice);Bolt(a-.27f,h+1.28f);Bolt(a+.27f,h+1.28f);
   }else if(level==1){
    float z=h+Scan(i);
    foreach(int s in new[]{-1,1}){
     float p=a+s*.79f;Rect(p-.069f,h,.138f,2.54f,Hex(0x10162a));Rect(p-.026f,h+.14f,.04f,2.18f,Hex(0x537094));
     Rect(p-.12f,h,.24f,.16f,black);Rect(p-.075f,h+.035f,.15f,.04f,ice);
     Rect(p-.09f,z-.12f,.18f,.24f,deep);Oval(new(p,z),.067f,.067f,ice);
    }
    Rect(a-.88f,h+ScanTop-.14f,1.76f,.14f,deep);
    Rect(a-.88f,h+ScanTop-.06f,1.76f,.06f,ice);
    Glow(a,z,1.24f,.32f,Hex(0xff167e,.68f));
    Rect(a-.8f,z-.12f,1.6f,.24f,Hex(0x290d2d,.71f));
    Rect(a-.8f,z-.11f,1.6f,.22f,Hex(0xff209e,.37f));
    Rect(a-.8f,z-.036f,1.6f,.072f,Hex(0xffb6de));
   }else if(level==2){
    float t=Heat(i);Rect(a-.9f,h,1.8f,1.45f,Hex(0x280d1b,.58f));Rect(a-.86f,h-.16f,1.72f,.21f,black);
    Glow(a,h+.22f,1.56f,1.23f,Hex(0xff6616,t<1.16f?.62f:.09f));
    for(int j=0;j<9;j++){
     float p=a-.76f+j*.18f;
     Rect(p,h-.09f,.11f,.15f,t<1.16f?gold:t>1.85f?red:ice);
     float rise=t<1.16f?1.15f+.23f*Sin(j*37+clock*22):t>1.85f?.3f:.05f;
     Grad(p-.04f,h,.21f,rise,Hex(0xffff93),Hex(0xff4610,.48f));
    }
   }else{
    for(int j=0;j<28;j++){
     float p=a+1.89f-Repeat(Hash(j)*4+clock*5,3.17f);
     float z=h+.2f+Hash(j+60)*1.65f;
     Line(new(p,z),new(p-.57f,z+.06f),.034f,Hex(0xcaffff,.74f),0);
    }
    for(int j=0;j<3;j++){
     float p=a+j*.37f;
     Line(new(p,h+2),new(p-.23f,h+1.8f),.06f,Accent);
     Line(new(p-.23f,h+1.8f),new(p,h+1.6f),.06f,Accent);
    }
   }
  }
  if(Abs(v)>5&&death<=0)for(int j=0;j<Tier;j++){
   float z=y+(slide>0?.32f:1.02f)+.061f*j;
   Line(new(x-dir*.22f,z),new(x-dir*(1.52f-.2f*j),z+.06f*Sin(clock*9+j)),.035f,j%2==0?Accent:gold,0);
  }
 }

 void Skyline(float L,float R,float b){
  if(level==1){
   Grad(L,b-5,R-L,5.36f,Hex(0x081834),Hex(0x17628a));
   for(int j=0;j<102;j++){
    float p=L+Repeat(Hash(j)*21+clock*.32f-cam*.32f,R-L);
    Rect(p,b+.35f-Hash(j+81)*2.8f,.08f+Hash(j+94)*.87f,.026f,j%5==0?Hex(0xff5fa3,.66f):Hex(0x67edff,.55f));
   }
   Harbor(L,R,b);
   for(int k=-1;k<=1;k++){
    float p=cam+5+k*15-Repeat(cam*.33f,15);
    Color steel=Hex(0x24365a);
    float jib=b+3.65f;
    Rect(p-.18f,b+.28f,.31f,3.43f,steel);
    Line(new(p-.88f,jib),new(p+3.4f,jib),.11f,steel);
    Line(new(p-.72f,jib),new(p,jib+.81f),.04f,steel);
    Line(new(p,jib+.81f),new(p+3.26f,jib),.046f,steel);
    Rect(p-.04f,jib,.075f,.87f,steel);
    Rect(p-.74f,jib-.28f,.6f,.28f,steel);
    Rect(p-.61f,jib-.18f,.28f,.095f,Hex(0x7da8c0));
    Glow(p,jib+.86f,.37f,.34f,Hex(0xf86bae,.41f));
    Rect(p-.045f,jib+.82f,.09f,.09f,Hex(0xff8faf));
    float lift=.37f+.42f*(1+Sin(clock*.65f));
    float hook=p+1.98f+.46f*Sin(clock*.39f);
    for(int d=-1;d<=1;d+=2){
     Rect(hook+d*.065f,jib-lift,.017f,lift,steel);
     Line(new(hook,jib-lift),new(hook+d*.52f,jib-lift-.39f),.021f,steel);
    }
    Rect(hook-.56f,jib-lift-.84f,1.12f,.46f,steel);
    for(int j=0;j<6;j++)Rect(hook-.46f+j*.16f,jib-lift-.8f,.093f,.36f,Hex(0x354971));
   }
  }else if(level==2){
   for(int j=0;j<4;j++){
    float p=cam-12+j*7-Repeat(cam*.38f,7);
    Rect(p,b-5,1.36f,7.85f,Hex(0x431f32));
    Oval(new(p+.68f,b+2.85f),.68f,.28f,Hex(0x562739));
    for(int q=0;q<6;q++)Rect(p+.12f+q*.2f,b-1,.087f,3.44f,Hex(0xed5426));
    Rect(p-.08f,b+2.17f,7.2f,.34f,Hex(0x321a2a));
    Rect(p,b+2.4f,7,.035f,Hex(0xff9a4c));
    Grad(p+.21f,b-3,.92f,4.65f,Hex(0xe55525),Hex(0x912929));
    Rect(p-.07f,b+1.65f,1.5f,.22f,deep);
    Pour(p,b,j-FloorToInt(cam*.38f/7));
   }
  }else if(level==3){
   for(int k=0;k<2;k++){
    float z=b+3.92f+k*.18f;
    Line(new(L,z+.36f),new(R,z-.36f),.025f,deep);
   }
   float p=L+Repeat(clock*.91f-cam*.26f,R-L+4)-2,z0=b+3.92f-.72f*((p-L)/(R-L)-.5f);
   Glow(p,z0-.81f,1.49f,.92f,Hex(0xffbd7a,.25f));
   Rect(p,z0-.47f,.05f,.61f,deep);Rect(p-.71f,z0-1.23f,1.42f,.83f,Hex(0x933948));
   for(int j=0;j<3;j++)Rect(p-.6f+j*.42f,z0-.92f,.36f,.4f,Hex(0xffdc97));
   Rect(p-.8f,z0-.44f,1.6f,.09f,deep);
  }
 }
}
}
