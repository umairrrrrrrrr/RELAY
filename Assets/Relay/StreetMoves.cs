using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector2;
namespace Relay {
public partial class NightRun {
 bool springInput;
 int technique,pending,wakeDir;
 float recoveryLock,springTime,wake,wakeX,wakeY;
 static readonly string[] moves={"","UPPERCUT","PUSH KICK","DRIVING CROSS"};
 struct Drop {public V pos,velocity; public float floor,life,radius;}
 readonly Drop[] drops=new Drop[64];
 int nextDrop;
 void ResetMotion(){
  springInput=false;pending=technique=nextDrop=0;recoveryLock=springTime=wake=0;
  System.Array.Clear(drops,0,drops.Length);
 }
 void BeginAttack(){
  airKick=!ground;
  technique=ground?pending:0;pending=0;attackBuffer=0;
  if(technique==3&&flow<15){technique=0;Note("NEED 15 FLOW");return;}
  if(technique==3)flow-=15;
  combo=technique==0?(chain>0?combo%3+1:1):technique==2?3:technique==3?2:1;
  hit=.34f;chain=technique==0?.7f:0;struck=false;
  recoveryLock=technique==1?.43f:technique==2?.51f:technique==3?.57f:0;
  Fx(airKick||combo==3?"fly":Armament+"Air",technique==0?.39f:.49f,dir*.09f);
 }
 void Spring(bool vault){
  springTime=.49f;launch=.25f;ground=false;deck=0;
  buffer=grace=flight=slide=0;vy=vault?9.85f:11.65f;v=dir*(Speed+1.5f);
  Fx("wall",.39f);Play(Cue.Jump,.3f);Note(vault?"VAULT REBOUND":"SPRINGBOARD");
 }
 void React(Guard g,int side,int damage){
  bool direct=hit>0&&dash<=0&&slide<=0&&!airKick&&parry<=0;
  float height=direct&&technique==3?.97f:slide>0?.45f:direct&&technique==1?1.49f:1.26f;
  Spray(g.impactX-side*.11f,g.y+height,g.y,side,damage>1?14:8);
  if(g.hp<=0){
   g.fallSide=side;g.dir=-side;g.walk=0;g.recovery=0;g.lift=0;
  }else if(direct&&!Boss(g)&&g.wind<=0){
   if(technique==1){g.lift=.36f;g.stun=Max(.38f,g.stun);}
   if(technique==2){
    float start=g.x;
    g.x=GuardStep(g,g.x+side*.64f);g.recoil+=g.x-start;
    g.stun=Max(.33f,g.stun);
   }
  }
 }
 void FallStep(Guard g,float dt){
  float before=g.fall;
  g.fall=Min(1,before+dt*.96f);
  if(before<.6f&&g.fall>=.6f){
   float pan=Clamp((g.x-x)*.12f,-.7f,.7f);
   Play(Cue.Collapse,.31f,pan);Fx("armor",.2f,pan,true);
  }
 }
 void Spray(float a,float b,float floor,int side,int count){
  for(int j=0;j<count;j++){
   int n=nextDrop++%drops.Length;
   float scale=Hash(n+35);
   drops[n]=new Drop{pos=new(a,b),floor=floor+.015f,life=1.3f+Hash(n+43)*1.2f,
    radius=.011f+.023f*scale,velocity=new(side*(.46f+Hash(n+21)*3.5f),Hash(n+167)*5.3f-1.37f)};
  }
 }
 void StepMotion(float dt){
  Dec(ref recoveryLock,dt);Dec(ref springTime,dt);Dec(ref wake,dt);
  if(hit<=0)technique=0;
  for(int i=0;i<drops.Length;i++){
   ref Drop d=ref drops[i];if(d.life<=0)continue;
   d.life-=dt;if(d.pos.y<=d.floor)continue;
   d.velocity.y-=17*dt;d.velocity.x*=1-1.43f*dt;d.pos+=dt*d.velocity;
   if(d.pos.y<=d.floor){d.pos.y=d.floor;if(Floor(d.pos.x)<d.floor-.12f)d.life=0;}
  }
 }
 void MotionArt(){
  foreach(var d in drops){
   if(d.life<=0)continue;
   if(d.pos.y<=d.floor)Oval(d.pos,d.radius*2.25f,d.radius*.46f,Hex(0x600e19,.83f*Clamp01(d.life*1.95f)),7);
   else{
    Line(d.pos,d.pos-d.velocity*.018f,d.radius*1.75f,Hex(0x80091d,.89f),.004f);
    Oval(d.pos,d.radius,d.radius*.89f,Hex(0xb31c2c),7);
   }
  }
  if(wake<=0)return;
  float age=.39f-wake,fade=Ease(wake/.25f);
  // Bow fronts detach from the runner and broaden as the pressure dissipates.
  for(int i=0;i<3;i++){
   float t=age-.051f*i;if(t<=0)continue;
   float a=wakeX+wakeDir*(Min(2.7f,age*15)*(.96f-.26f*i)-.87f*t);
   float span=.34f+t*2.23f;
   V prev=default;
   for(int j=0;j<=24;j++){
    float u=(j-12)/12f,weight=1-u*u;
    V next=new(a+wakeDir*(.32f-u*u*(.58f+t*2)),wakeY+u*span);
    if(j>0){
     Line(prev,next,.155f*weight,Hex(0x94ecec,.15f*fade*weight));
     Line(prev,next,.031f*weight,Hex(0xe2fffa,fade*weight*(.77f-.14f*i)));
    }
    prev=next;
   }
  }
  for(int j=0;j<12;j++){
   float u=Hash(j+76),off=Hash(j+105)-.5f;
   V p=new(wakeX+wakeDir*(Min(2.7f,age*15)*u-age),wakeY+off*(1.36f+age));
   Line(p,p-new V(wakeDir*(1-u)*.88f,off*age),.012f+u*.017f,Hex(0xb1ecea,.49f*fade),0);
  }
 }
 void Spikes(float center,float h,float width,float height,int count){
  float left=center-width*.5f,step=width/count;
  Grad(left,h,width,.124f,Hex(0x111421),Hex(0x5b6071));
  Rect(left,h+.087f,width,.027f,red);
  Glow(center,h+.12f,width*.78f,.34f,Hex(0xff3921,.38f));
  for(int k=0;k<count;k++){
   float a=left+step*(k+.5f),w=step*.39f;
   V tip=new(a,h+height),basePoint=new(a,h+.13f);
   Quad(basePoint-new V(w,0),basePoint,tip,tip,Hex(0x59323c),Hex(0xe5c5b6));
   Quad(basePoint,basePoint+new V(w,0),tip,tip,Hex(0x171423),Hex(0x9394a4));
   Line(basePoint-new V(w,0),tip,.026f,Hex(0xff6256),.008f);
   Line(basePoint,tip,.012f,Hex(0xffede2),.004f);
   Rect(a-w,h+.116f,w*2,.044f,Hex(0x272731));
   Line(new(a-.046f,h+.012f),new(a,h+.076f),.041f,gold);
  }
 }
}
}
