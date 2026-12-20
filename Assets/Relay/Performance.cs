using UnityEngine;
using P=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

namespace Relay {
public partial class NightRun {
 // Retarget the capture in actor space, then solve the extremities again
 // against the actual floor, vault surface and opponent in the course.
 void HumanBody(float px,float py,int sign,Guard guard){
  bool hero=guard==null,preview=hero&&Front;
  int role=hero?0:guard.maxHP>=5?2:1;
  var a=Acquire(role);
  P[] m=a.capture;
  void Blend(ActionTake take,float t,float weight)=>takes[(int)take].Layer(m,t,Clamp01(weight));
  float cycle=Repeat((hero?phase:guard.step)/(2*PI),1);
  float pace=hero?stride:guard.walk;
  float jump=hero?Ease(air):0,slideMix=hero?Ease(lean):0;
  float vault=hero&&mantle>0?1-mantle/duration:0;
  float plant=Pulse(vault,0,.23f,.68f,1);
  float attack=hero?1-hit/.34f:guard.wind>0?.31f*Ease((.19f-guard.wind)/.19f):1-.69f*Clamp01((guard.wait-(1.12f-level*.12f-.21f))/.21f);
  if(!hero&&guard.stun>0)attack=1;
  bool kick=hero&&(airKick||combo==3);
  float contact=kick?Pulse(attack,.073f,.431f,.555f,.932f):Pulse(attack,.035f,.25f,.384f,.85f);
  float attackLayer=kick?Pulse(attack,0,.32f,.59f,.90f):Pulse(attack,0,.236f,.48f,.82f);
  float parrying=hero?Ease(parry*7):0;
  float fighting=hero?Max(fight,Max(parrying,attackLayer)):1;
  // Keep the target in reach through the impact frame, then recoil.
  float reel=hero?Ease(stun/.279f)*Ease((.3f-stun)/.063f):
   guard.hp<=0?Ease(guard.fall*5.5f):Ease(guard.stun/.43f)*Ease((.45f-guard.stun)/.066f);
  float collapse=hero?(life<=0?Ease(1-death/.58f):0):Ease(guard.fall);
  float charge=hero?Sin(PI*dash/.18f):0;
  float squat=hero?Sin(PI*land/.21f):0;
  // vy is zeroed on impact. Hold the end of the take during recovery.
  float airTime=hero?(ground?1:Clamp01(.5f-vy/20.2f)):0;
  float guardTime=Repeat(clock*.82f+.002f*px,1);
  float stance=fighting*(1-slideMix)*(1-jump);
  Blend(ActionTake.Relax,Repeat(clock*.52f,1),1);
  Blend(ActionTake.Box,guardTime,stance);
  Blend(hero?ActionTake.Run:ActionTake.Walk,cycle,pace*(1-.37f*stance));
  if(hero){
   Blend(ActionTake.Leap,.07f+.86f*airTime,jump*(1-plant));
   Blend(high?ActionTake.Step:ActionTake.Tuck,.08f+.56f*vault,plant);
  }
  bool cross=hero?combo==2||Weapon==5:role==2;
  P stanceLeft=m[3],stanceRight=m[10];
  float peak=kick?.59f:cross?.31f:.678f;
  float impact=kick?.47f:.29f;
  float captureTime=attack<impact?peak*attack/impact:Lerp(peak,1,(attack-impact)/(1-impact));
  Blend(kick?ActionTake.FlyingKick:cross?ActionTake.Cross:ActionTake.Jab,captureTime,attackLayer);
  if(kick&&!airKick){
   // Keep the supporting foot on the roof for the standing variation.
   // Retain the captured knee drive and ankle arc on the striking side.
   m[3]=stanceLeft;
   m[10]=P.Lerp(stanceRight,m[10],Pulse(attack,.025f,.365f,.56f,.805f));
  }
  float range=hero?3f:(x-px)*sign;
  if(hero&&contact>.001f)foreach(var foe in foes){
   float dist=((foe.stun>.21f&&struck?foe.impactX:foe.x-foe.recoil)-px)*sign;
   if(dist>0&&dist<range&&(foe.hp>0||foe.fall<.65f)&&Abs(foe.y-py)<1.8f)range=dist;
  }
  // The captured strikes start in place. Step into the actual target and
  // leave the front foot down while the upper body follows through.
  bool baton=hero&&Weapon==5&&!kick;
  float natural=kick?1.21f:baton?1.48f:hero?.91f:1.025f;
  float stepIn=Clamp(range-natural,baton?0:-.175f,range>2.4f?.09f:.78f)*contact;
  range-=stepIn;
  float near=Ease((1.78f-range)/.6f);
  float size=preview?2.44f+.06f*Ease(panelTime*2):role==2?1.07f:1.01f;
  float turn=sign*(preview?126f:92f);
  if(a.lastTime<=0||clock<a.lastTime||clock-a.lastTime>.25f||preview)a.yaw=turn;
  else a.yaw=MoveTowardsAngle(a.yaw,turn,Max(0,clock-a.lastTime)*1560);
  float dt=a.lastTime>0&&clock-a.lastTime<.125f?Max(0,clock-a.lastTime):0;
  a.lastTime=clock;
  Q basis=Q.AngleAxis(sign*collapse*89,P.forward)*Q.Euler(0,a.yaw,0);
  P basePoint=new(px+sign*stepIn,py+collapse*.17f,hero?-2.78f:-1.25f);
  P Dir(P q)=>basis*new P(-q.z,q.y,q.x);
  P World(P q)=>basePoint+Dir(q)*size;
  a.root.transform.localScale=P.one*size;
  a.root.transform.position=basePoint;
  float groundHeight=a.hipHeight+Clamp(m[0].y-.925f,-.09f,.055f)*.75f;
  if(kick&&!airKick)groundHeight=Lerp(groundHeight,a.hipHeight-.012f,attackLayer);
  float height=Lerp(groundHeight,a.hipHeight-.14f,jump);
  height=Lerp(height,.48f,plant);
  height=Lerp(height,.164f,slideMix);
  if(role==2)height-=.025f;
  height-=squat*.149f+charge*.077f+stance*(1-pace)*.031f+contact*.029f;
  float leanForward=Lerp(.263f,.12f,near)*contact*(kick?.35f:1);
  P root=new(leanForward-.09f*reel,height,0);
  a.hips.joint.position=World(root);
  float hipYaw=Clamp(Atan2(m[1].x-m[8].x,m[1].z-m[8].z)*Rad2Deg,-43,43);
  float shoulders=Clamp(Atan2(m[5].x-m[12].x,m[5].z-m[12].z)*Rad2Deg,-62,62);
  float bend=Clamp(Atan2(m[15].x,m[15].y)*Rad2Deg,-22,36)+6+pace*9+charge*23+12*squat-32*reel;
  bend+=contact*(kick?-27:11);
  bend=Lerp(bend,high?34:61,plant);
  bend=Lerp(bend,-58,slideMix);
  if(preview){bend=5+Sin(clock*2)*1.1f;shoulders=-6;hipYaw=8;}
  Q Spine(float degrees,float yaw)=>basis*Q.Euler(degrees,yaw,0);
  a.hips.Rotate(Spine(0,hipYaw));
  a.lowerBack.Rotate(Spine(bend*.54f,hipYaw));
  a.back.Rotate(Spine(bend*.98f,Lerp(hipYaw,shoulders,.48f)));
  a.chest.Rotate(Spine(bend*1.12f,shoulders));
  a.neck.Rotate(Spine(bend*.85f,shoulders));
  a.head.Rotate(Spine(bend*.31f+4+5*stance-13*reel,preview?6:shoulders*.2f));
  foreach(var material in a.materials){
   material.SetColor("_Sky",Accent);material.SetColor("_Signal",hero?Fabric:red);
   material.SetFloat("_Flash",hero?Clamp01(stun*4)*.44f:guard.hp<=0?0:Clamp01(guard.flash*6)*.53f);
  }
  // Reuse the player's colour and physical equipment, attached to the new rig.
  origin=P.zero;facing=1;bodyCos=1;bodySin=0;modelScale=1;
  light=hero?Fabric:role==2?gold:red;trim=Dye(0x424954,.61f);sole=Dye(0x101826);armor=Dye(0x444d60,.48f);
  void Rod(P start,P end,float radius,Color tint)=>Band(start,end,radius*size,tint);
  P neck=a.neck.joint.position+Dir(new P(.036f,.013f,0))*size;
  if(hero){
   Band(neck-P.up*.018f*size,neck+P.up*.038f*size,.075f*size,Fabric,.075f*size);
   P prev=neck;
   for(int j=1;j<=16;j++){
    float u=j/16f;
    P q=neck+Dir(new P(-u*((preview?.85f:.5f)+.49f*pace),
      .022f+u*(.083f*Sin(u*7-clock*(preview?4:10))-.29f*(1-pace)-.013f*vy),.04f*Sin(clock*3-u*4)))*size;
    Band(prev-(q-prev)*.19f,q,(.036f-.027f*u)*size,Fabric,.016f*size);prev=q;
   }
  }
  for(int side=0;side<2;side++){
   int ix=1+side*7;
   int outward=side==0?1:-1;
   float z=outward*.111f;
   var leg=a.legs[side];var arm=a.arms[side];
   P ankle=m[ix+2],knee=m[ix+1],toe=m[ix+3];
   float pitch=Clamp(Atan2(toe.y-ankle.y,toe.x-ankle.x)+.55f,-1.13f,.5f);
   float floor=(role==2?.074f:.099f)+Max(0,-pitch)*.127f;
   P foot=root+ankle;
   foot.z=Clamp(foot.z,-.255f,.255f);
   float lift=Max(0,m[0].y+ankle.y-.105f);
   foot.y=Lerp(floor,floor+lift,pace);
   float still=(1-pace)*(1-stance);
   foot=P.Lerp(foot,new P(outward*.174f-.078f,.101f,z),still);
   pitch*=1-still;
   if(stance>0)foot.x=Lerp(foot.x,outward*.304f-.065f,stance*(1-pace)*.75f);
   // Lock the supporting ankle to world speed near each footfall.
   float stepPhase=Repeat(cycle-side*.5f+.5f,1)-.5f;
   float support=hero?Pulse(stepPhase,-.155f,-.064f,.068f,.19f):Pulse(stepPhase,-.16f,-.05f,.31f,.48f);
   support*=pace*(1-attackLayer);
   foot.x=Lerp(foot.x,hero?-4.002f*stepPhase:.264f-1.963f*stepPhase,support);
   foot.y=Lerp(foot.y,floor,support);
   if(!kick||side==0){
    float planted=kick?.045f:outward*.281f-.048f;
    foot.x=Lerp(foot.x,planted,contact);
    pitch=Lerp(pitch,side==1?-.31f:0,contact);
    foot.y=Lerp(foot.y,.1f+Max(0,-pitch)*.127f,contact);
   }
   if(jump>0)foot=P.Lerp(foot,root+ankle,jump);
   if(hero&&dive)foot=P.Lerp(foot,new P(outward*.19f,.095f,z),jump);
   if(plant>0){
    float u=Ease((vault-(side==0?.065f:.21f))/.62f);
    foot=P.Lerp(foot,new P(Lerp(-.52f,.55f,u),.205f+.23f*Sin(u*PI),z*1.65f),plant);
   }
   foot=P.Lerp(foot,new P(side==0?.797f:.138f,.102f,z),slideMix);
   foot=P.Lerp(foot,new P(outward*.59f,.125f,z),charge);
   if(kick&&side==1){
    if(!airKick)foot.y=Lerp(foot.y,Max(.105f,height+ankle.y),Pulse(attack,0,.157f,.54f,.83f));
    float extend=Pulse(attack,.096f,.442f,.547f,.813f);
    foot=P.Lerp(foot,new P(Clamp(range-.245f,.6f,1),height+.38f,z),extend);
    pitch=Lerp(pitch,.42f,contact);
   }
   if(slideMix>0)pitch=Lerp(pitch,side==0?.72f:0,slideMix);
   P legPole=P.Lerp(knee-ankle*.5f,new P(.45f,.17f,outward*.05f),.58f);
   legPole=P.Lerp(legPole,P.up+P.forward*z,Max(slideMix,side==1&&kick?contact:0));
   leg.Solve(basis,basePoint,World(foot),Dir(legPole),size,true,pitch,dt);
   P wrist=root+m[ix+6],elbow=m[ix+5];
   P shoulder=root+m[ix+4];
   if(preview)wrist=root+new P(side==1?.28f:-.17f,.014f+.013f*Sin(clock*2),outward*.23f);
   if(hero&&pace>0&&jump<1)wrist+=new P(.092f,.121f,0)*(pace*(1-jump)*(1-attackLayer));
   wrist=P.Lerp(wrist,root+new P(.26f+.11f*side,.52f,outward*.143f),stance*.65f*(1-attackLayer));
   wrist=P.Lerp(wrist,root+new P(.32f,.585f,z),parrying);
   wrist=P.Lerp(wrist,root+new P(side==0?.29f:-.538f,side==0?.147f:-.05f,z*1.7f),slideMix);
   wrist=P.Lerp(wrist,root+new P(-.395f,.25f,z*1.78f),charge);
   if(vault>0){
    float edge=high?toX-sign*.83f:(fromX+toX)*.5f;
    P anchor=new((edge-px)*sign,(high?toY:fromY+.952f)-py,outward*.18f);
    float lockHand=high?Pulse(vault,0,.14f,.54f,.86f):side==1?Pulse(vault,.015f,.17f,.455f,.635f):0;
    wrist=P.Lerp(wrist,anchor,lockHand);
   }
   bool lead=side==(cross?1:0);
   if(!lead||kick)wrist=P.Lerp(wrist,root+new P(.205f,.484f,z),contact*.76f);
   if(!kick&&lead){
    float reach=range-.215f-(baton?.55f*(1-near):0);
    wrist=P.Lerp(wrist,new P(Clamp(reach,.49f,1.25f),height+.53f,z*.67f),contact);
   }
   P pole=elbow-(m[ix+4]+m[ix+6])*.5f;
   pole=P.Lerp(pole,new P(-.29f,-.24f,outward*.117f),.45f);
   arm.Solve(basis,basePoint,World(wrist),Dir(pole),size,false,0,dt);
   P hand=arm.tip.joint.position,forearm=arm.lower.joint.position;
   P grip=hand+(hand-forearm).normalized*.078f*size;
   Rod(P.Lerp(forearm,hand,.75f),P.Lerp(forearm,hand,.86f),hero&&Weapon==7?.052f:.042f,light);
   Rod(hand,grip,hero?.039f:.045f,sole);
   if(!hero)continue;
   if(Weapon==5&&side==1){
    float carry=preview?-1.18f:Lerp(-1.14f,-2.98f,Max(slideMix,Max(jump,pace*.66f)));
    carry=Lerp(carry,-3.46f,plant);
    float ang=Lerp(carry,Lerp(.14f,1.52f,near),contact);
    P axis=Dir(new P(Cos(ang),Sin(ang),-.081f))*size;
    Rod(grip-axis*.107f,grip+axis*.641f,.031f,trim);
    Rod(grip+axis*.115f,grip+axis*.58f,.032f,Fabric);
    Rod(grip+axis*.61f,grip+axis*.658f,.045f,sole);
   }
   if(Weapon==6){
    P tip=grip+Dir(new P(.014f,0,z*.76f))*size;
    P axis=(forearm-hand).normalized*size;
    Rod(grip,tip,.025f,trim);Rod(tip-axis*.142f,tip+axis*.47f,.032f,armor);
    Rod(tip+axis*.29f,tip+axis*.435f,.034f,light);
   }
  }
 }
}
}
