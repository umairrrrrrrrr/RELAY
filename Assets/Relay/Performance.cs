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
  int role=hero?runner+3:guard.style==Style.Enforcer||Boss(guard)?2:1;
  var a=Acquire(role,hero);
  P[] m=a.capture;
  void Blend(ActionTake take,float t,float weight)=>takes[(int)take].Layer(m,t,Clamp01(weight));
  float cycle=Repeat((hero?phase:guard.step)/(2*PI),1);
  float pace=hero?stride:guard.walk;
  bool chief=!hero&&Boss(guard);
  bool sweep=!hero&&!chief&&guard.style==Style.Sweeper;
  Reaction responseHit=hero?runnerReaction:guard.reaction;
  float flinch=responseHit.Weight,deflect=responseHit.blocked?flinch:0;
  float buckle=responseHit.low?flinch:0;
  float brace=!hero&&guard.style==Style.Enforcer&&guard.wind>0?Sin(PI*Clamp01(guard.wind/.74f)):0;float climb=hero?Ease(wallMix):0;float windup=chief&&guard.wind>0?Ease((Tell-guard.wind)*3)*Ease(guard.wind*6):0;
  float jump=hero?Ease(air)*(1-climb):0,slideMix=hero?Ease(lean):0;
  float vault=hero&&mantle>0?1-mantle/duration:0;
  float plant=Pulse(vault,0,.18f,.68f,1);
  // Both the capture and the limb targets reach extension on the damage tick.
  float attack=1-hit/.34f;
  if(!hero){
   float peakAt=sweep?.47f:.29f;
   float load=chief?.26f:sweep?.23f:guard.style==Style.Enforcer?.245f:.15f;
   float recovery=chief?burstTime/.29f:guard.recovery/.23f;
   attack=guard.wind>0?peakAt*Clamp01(1-guard.wind/load):Lerp(1,peakAt,recovery);
   if(guard.stun>0||guard.hp<=0)attack=1;
  }
  bool kick=hero&&(airKick||combo==3)||sweep;
  float contact=kick?Pulse(attack,.073f,.431f,.555f,.932f):Pulse(attack,.035f,.25f,.384f,.85f);
  float attackLayer=kick?Pulse(attack,0,.32f,.59f,.90f):Pulse(attack,0,.236f,.48f,.82f);
  float parrying=hero?Ease(parry*7):0;
  float fighting=hero?Max(fight,Max(parrying,attackLayer)):1;
  // Keep the target in reach through the impact frame, then recoil.
  float reel=-responseHit.side*sign*flinch*(responseHit.blocked?.32f:responseHit.low?.42f:1);
  float castPower=chief?contact:0;
  float slam=chief&&level==2?castPower:0;
  float prepare=hero?0:guard.wind>0?Pulse(guard.wind,0,.13f,.25f,chief?Tell:Warning(guard)):0;
  float collapse=hero?(life<=0?Ease(1-death/.58f):0):Ease(guard.fall);
  float charge=hero?Sin(PI*dash/.18f):0;
  // Weight transfers quickly onto the lead foot, then releases more gradually.
  float settle=1-land/.26f;
  float squat=hero?compression*Pulse(settle,0,.29f,.33f,1)*(1-slideMix)*(1-Ease(air)*.45f):0;
  // vy is zeroed on impact. Hold the end of the take during recovery.
  float airTime=hero?(ground?1:Clamp01(.5f-vy/20.2f)):0;
  float reachFloor=0;
  if(hero&&vy<0){
   float contactY=Support(px,py);
   int landingDeck=DeckAt(px);
   if(landingDeck!=0&&py>=DeckTop(landingDeck)-.04f)contactY=DeckTop(landingDeck);
   reachFloor=Ease((-vy-2)/6)*Ease(1-(py-contactY)/.84f);
  }
  if(hero&&ground)reachFloor=Ease(air);
  float guardTime=Repeat(clock*.82f+.002f*px,1);
  float stance=fighting*(1-slideMix)*(1-jump);
  Blend(ActionTake.Relax,Repeat(clock*.52f,1),1);
  Blend(ActionTake.Box,guardTime,stance);
  Blend(hero?ActionTake.Run:ActionTake.Walk,cycle,pace*(1-.37f*stance));
  if(hero){
   Blend(ActionTake.Leap,.07f+.86f*airTime,jump*(1-plant));
   // Two-hand vault and hanging pull-up are fitted to the course.
   Blend(high?ActionTake.PullUp:ActionTake.BoxVault,vault,plant);
   if(slideMix>0){
    float slideTime=Clamp01(1-slide/.72f);
    Blend(ActionTake.Duck,slideTime,slideMix);
    Blend(ActionTake.Extend,.19f+.81f*Ease(slideTime*2.6f),slideMix*.83f);
   }
  }
  bool cross=hero?combo==2||Weapon==5:chief?level!=1:guard.rear;
  P stanceLeft=m[3],stanceRight=m[10];
  float peak=kick?.59f:cross?.31f:.678f;
  float impact=kick?.47f:hero?.25f:.29f;
  float captureTime=attack<impact?peak*attack/impact:Lerp(peak,1,(attack-impact)/(1-impact));
  Blend(kick?ActionTake.FlyingKick:cross?ActionTake.Cross:ActionTake.Jab,captureTime,attackLayer);
  if(kick&&(sweep||!airKick)){
   // Keep the supporting foot on the roof for the standing variation.
   // Retain the captured knee drive and ankle arc on the striking side.
   m[3]=stanceLeft;
   m[10]=P.Lerp(stanceRight,m[10],Pulse(attack,.025f,.365f,.56f,.805f));
  }
  // Smooth the sampled skeleton before reapplying foot and hand constraints.
  float delta=clock-a.lastTime;
  bool blendable=delta>=0&&delta<.125f&&a.lastTime>0&&a.wasPreview==preview&&a.owner==guard;
  float response=blendable?1-Exp(-(attackLayer>.1f||plant>.1f?46:23)*delta):1;
  for(int j=0;j<m.Length;j++)m[j]=a.history[j]=P.LerpUnclamped(a.history[j],m[j],response);
  a.wasPreview=preview;a.owner=guard;
  float torso=1.23f,range=hero?3f:(x-px)*sign;
  if(hero&&contact>.001f)foreach(var foe in foes){
   float dist=((foe.stun>.21f&&struck?foe.impactX:foe.x-foe.recoil)-px)*sign;
   if(dist>0&&dist<range&&(foe.hp>0||foe.fall<.65f)&&Abs(foe.y-py)<1.8f){range=dist;torso=foe.y+1.25f-py;}
  }
  // The captured strikes start in place. Step into the actual target and
  // leave the front foot down while the upper body follows through.
  bool baton=hero&&Weapon==5&&!kick;
  float natural=kick?(hero&&airKick?1.02f:1.15f):baton?1.48f:hero?.91f:1.025f;
  float stepIn=Clamp(range-natural,baton?0:-.175f,range>2.4f?.09f:.78f)*contact;
  if(chief)stepIn=level==0?contact*.13f:0;
  range-=stepIn;
  float near=Ease((1.78f-range)/.6f);
  float size=preview?(page==Page.Routes?2.23f:page==Page.Skills?2.32f:2.44f)+.06f*Ease(panelTime*2):chief?(level==2?1.21f:1.13f):role==2?1.07f:1.01f;
  float turn=sign*(preview?148f:92f);
  if(!blendable||preview)a.yaw=turn;
  else a.yaw=MoveTowardsAngle(a.yaw,turn,Max(0,clock-a.lastTime)*1560);
  float dt=a.lastTime>0&&clock-a.lastTime<.125f?Max(0,clock-a.lastTime):0;
  a.lastTime=clock;
  Q basis=Q.AngleAxis(sign*(collapse*89+climb*13),P.forward)*Q.Euler(0,a.yaw,climb*17);
  P basePoint=new(px+sign*stepIn,py+collapse*.17f,hero?-2.78f:-1.25f);
  P Dir(P q)=>basis*new P(-q.z,q.y,q.x);
  P World(P q)=>basePoint+Dir(q)*size;
  a.root.transform.localScale=P.one*size;
  a.root.transform.position=basePoint;
  float groundHeight=a.hipHeight+Clamp(m[0].y-.925f,-.09f,.055f)*.75f;
  if(kick&&(sweep||!airKick))groundHeight=Lerp(groundHeight,a.hipHeight-.012f,attackLayer);
  float height=Lerp(groundHeight,a.hipHeight-.14f,jump);
  float vaultHip=high?Lerp(.76f,.44f,Ease(vault*1.62f)):Clamp(m[0].y-(py-fromY)+.055f,.51f,.88f);
  height=Lerp(height,vaultHip,plant);
  height=Lerp(height,Clamp(m[0].y*.76f,.153f,.228f),slideMix);
  if(role==2)height-=.025f;
  height-=brace*.12f+(sweep?.22f*attackLayer:0);height-=windup*(level==2?.24f:.095f)+climb*.09f; height-=squat*.149f+charge*.077f+stance*(1-pace)*.031f+contact*.029f;
  height-=.088f*flinch+.115f*buckle+.17f*slam;
  float leanForward=Lerp(.263f,.12f,near)*contact*(kick?.35f:1);
  P root=new(leanForward-.09f*reel,height,0);
  a.hips.joint.position=World(root);
  float hipYaw=Clamp(Atan2(m[1].x-m[8].x,m[1].z-m[8].z)*Rad2Deg,-43,43);
  float shoulders=Clamp(Atan2(m[5].x-m[12].x,m[5].z-m[12].z)*Rad2Deg,-62,62);
  float bend=Clamp(Atan2(m[15].x,m[15].y)*Rad2Deg,-22,36)+6+pace*9+charge*23+12*squat-32*reel;
  // Turn the hips first. The shoulders follow through while the guard hand stays up.
  float turnLoad=(cross?-1:1)*(kick?25:14);
  hipYaw+=turnLoad*(contact-.42f*prepare);
  shoulders+=turnLoad*(1.22f*contact-.76f*prepare)+reel*13;
  bend+=buckle*31+slam*34+deflect*14-prepare*5;
  bend+=windup*(level==0?28:level==2?-16:6);bend+=contact*(kick?-27:11);
  bend=Lerp(bend,high?Lerp(-9,54,Ease(vault*1.7f)):Clamp(Atan2(m[15].x,m[15].y)*Rad2Deg,21,78),plant);
  bend=Lerp(bend,-56+Clamp(m[15].x*40,-6,6),slideMix);
  if(preview){bend=3+Sin(clock*2)*1.1f;shoulders=3;hipYaw=-6;}
  bend=a.spine=Lerp(a.spine,bend+brace*21,blendable?1-Exp(-31*delta):1);
  Q Spine(float degrees,float yaw)=>basis*Q.Euler(degrees,yaw,0);
  a.hips.Rotate(Spine(0,hipYaw));
  a.lowerBack.Rotate(Spine(bend*.54f,hipYaw));
  a.back.Rotate(Spine(bend*.98f,Lerp(hipYaw,shoulders,.48f)));
  a.chest.Rotate(Spine(bend*1.12f,shoulders));
  a.neck.Rotate(Spine(bend*.85f,shoulders));
  a.head.Rotate(Spine(bend*.31f+4+5*stance-13*reel,preview?6:shoulders*.2f));
  foreach(var material in a.materials){
   material.SetColor("_Sky",Accent);material.SetColor("_Signal",hero?Fabric:chief?Sigil:Trim(guard));
   material.SetFloat("_Flash",hero?Clamp01((stun-.16f)*7)*.24f:guard.hp<=0?0:Clamp01(guard.flash*7)*.31f);
  }
  // Reuse the player's colour and physical equipment, attached to the new rig.
  origin=P.zero;facing=1;bodyCos=1;bodySin=0;modelScale=1;
  light=hero?Fabric:chief?Sigil:Trim(guard);trim=Dye(0x424954,.61f);sole=Dye(0x101826);armor=Dye(0x444d60,.48f);
  void Rod(P start,P end,float radius,Color tint)=>Band(start,end,radius*size,tint);
  P neck=a.neck.joint.position+Dir(new P(.036f,.013f,0))*size;
  if(hero){
   // A short two-layer collar follows the neck rather than trailing through arms.
   var up=Dir(P.up)*size;
   var collar=neck-Dir(new P(.044f,.016f,0))*size;
   Rod(collar-.045f*up,collar+.034f*up,.092f,sole);
   Rod(collar-.012f*up,collar+.016f*up,.095f,Fabric);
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
   if(jump>0){
    // Short precision jumps should not inherit the full running split of the leap clip.
    P airborne=root+ankle;
    float tuck=Pulse(airTime,.12f,.39f,.56f,.84f)*(1-attackLayer)*(1-climb);
    float shortHop=flight>0?Clamp01(1-Abs(aimX-hopOrigin)/5)*Ease(flight/.15f):0;
    airborne.x*=1-tuck*(.31f+.32f*shortHop);
    airborne.y+=.082f*tuck;
    foot=P.Lerp(foot,airborne,jump);
    float landingWeight=Lerp(1,.38f,Ease((Abs(stepPhase)-.12f)/.22f));
    foot.y=Lerp(foot.y,floor,landingWeight*reachFloor*jump);
    foot.y=Max(foot.y,floor-.015f);
   }
   if(squat>0){
    foot.y=Lerp(foot.y,floor,squat*(1-pace*.6f));
    pitch=Lerp(pitch,0,squat*.55f);
   }
   if(climb>0){foot.y+=climb*(.13f+.12f*Sin(stepPhase*PI*2));foot.z+=climb*.21f;}if(hero&&dive)foot=P.Lerp(foot,new P(outward*.19f,.095f,z),jump);
   if(plant>0){
    float u=Ease((vault-(side==0?.065f:.21f))/.62f);
    P carried=root+ankle;
    carried.z=Lerp(carried.z,z*1.5f,.52f);
    if(high){
     carried.x=Lerp(Min(.04f,carried.x),.38f,u);if(hanging)carried.x=-.09f+.055f*Sin(clock*3+side*2);
     carried.y=Lerp(carried.y,.16f+.24f*Sin(u*PI),u);
    }else if(Abs(px+carried.x*sign-(fromX+toX)*.5f)<.72f)
     carried.y=Max(carried.y,fromY+1.025f-py);
    foot=P.Lerp(foot,carried,plant);
   }
   foot=P.Lerp(foot,new P(side==0?Clamp(ankle.x,.61f,.85f):Clamp(ankle.x,.095f,.23f),.102f,z),slideMix);
   foot=P.Lerp(foot,new P(outward*.59f,.125f,z),charge);
   if(kick&&side==1){
    if(sweep||!airKick)foot.y=Lerp(foot.y,Max(.105f,height+ankle.y),Pulse(attack,0,.157f,.54f,.83f));
    float chamber=Pulse(attack,.025f,.19f,.25f,.435f);
    foot=P.Lerp(foot,new P(.12f,sweep?.22f:.53f,z),chamber);
    float extend=Pulse(attack,.19f,.45f,.57f,.745f);
    float kickY=sweep?.32f:hero&&airKick?Clamp(torso,.11f,1.27f):height+.38f;
    foot=P.Lerp(foot,new P(Clamp(range-.17f,.52f,1.04f),kickY,z),extend);
    pitch=Lerp(pitch,.42f,contact);
   }
   if(kick&&!airKick&&side==0&&hero){
    foot.x=Lerp(foot.x,-stepIn*.53f+.11f,contact);
    foot.y=Lerp(foot.y,floor,contact);
   }
   if(flinch>0&&jump<.4f&&plant==0){
    foot.x+=reel*(side==0?.11f:-.17f);
    foot.y=Lerp(foot.y,floor,flinch*(side==0?.52f:.93f));
   }
   if(slideMix>0)pitch=Lerp(pitch,side==0?.72f:0,slideMix);
   P legPole=P.Lerp(knee-ankle*.5f,new P(.45f,.17f,outward*.05f),.58f);
   legPole=P.Lerp(legPole,P.up+P.forward*z,Max(slideMix,side==1&&kick?contact:0));
   leg.Solve(basis,basePoint,World(foot),Dir(legPole),size,true,pitch,dt);
   if(hero&&Kit==10){
    P boot=leg.tip.joint.position;
    P calf=leg.lower.joint.position;
    Rod(P.Lerp(boot,calf,.05f),P.Lerp(boot,calf,.34f),.085f,sole);
    Rod(P.Lerp(boot,calf,.15f),P.Lerp(boot,calf,.23f),.087f,Fabric);
    Rod(P.Lerp(boot,calf,.28f),P.Lerp(boot,calf,.31f),.086f,ice);
   }
   P wrist=root+m[ix+6],elbow=m[ix+5];
   P shoulder=root+m[ix+4];
   if(preview)wrist=root+new P(side==1?.23f:.08f,-.115f+.021f*Sin(clock*2),outward*.28f);
   if(hero&&pace>0&&jump<1)wrist+=new P(.092f,.121f,0)*(pace*(1-jump)*(1-attackLayer));
   wrist=P.Lerp(wrist,root+new P(.26f+.11f*side,.52f,outward*.143f),stance*.65f*(1-attackLayer));
   wrist=P.Lerp(wrist,root+new P(.32f,.585f,z),parrying);
   wrist=P.Lerp(wrist,root+new P(side==0?.19f+.32f*wrist.x:Clamp(wrist.x-.31f,-.55f,-.31f),side==0?.159f+.42f*m[ix+6].y:-.056f,z*1.7f),slideMix);
   wrist=P.Lerp(wrist,root+new P(-.395f,.25f,z*1.78f),charge);
   if(vault>0){
    float edge=high?toX-sign*.83f:toY>fromY+.5f?toX:toX-sign*1.43f;
    P anchor=new((edge-px)*sign,(high?toY+.067f:fromY+.995f)-py,outward*.18f);
    float lockHand=high?Pulse(vault,0,.12f,.53f,.82f):Pulse(vault,.085f,.26f,.5f,.68f);
    wrist=P.Lerp(wrist,anchor,lockHand);
   }
   bool lead=side==(cross?1:0);
   if(!lead||kick)wrist=P.Lerp(wrist,root+new P(.205f,.484f,z),contact*.76f);
   if(!kick&&lead){
    float reach=range-.155f-(baton?.55f*(1-near):0);
    wrist=P.Lerp(wrist,new P(Clamp(reach,.49f,1.25f),height+.53f,z*.67f),contact);
   }
   if(!hero){
    wrist=P.Lerp(wrist,root+new P(lead?.03f:.32f,lead?.42f:.55f,z*1.46f),prepare*.81f);
    if(chief){
     // Ram drives a shoulder, Siren aims the beam, Kiln hammers down, Rime casts upward.
     P target=level==0?new P(.51f,height+.42f,z):
      level==1?new P(lead?.94f:.49f,1.29f,z):
      level==2?new P(.59f,.41f,z*1.4f):
      new P(.43f,lead?1.94f:1.18f,z*1.65f);
     wrist=P.Lerp(wrist,target,castPower);
    }
   }
   if(flinch>0){
    P cover=root+new P(.29f+side*.105f,.56f,z*1.21f);
    P loose=root+new P(side==0?.11f:-.23f,.22f,z*2.18f);
    wrist=P.Lerp(wrist,responseHit.blocked?cover:loose,Min(1,flinch*(responseHit.blocked?2.5f:.58f)));
   }
   if(climb>0&&side==0)wrist=P.Lerp(wrist,root+new P(.25f,.41f+.13f*Sin(phase),.69f),climb*.86f);
   if(chief){wrist=P.Lerp(wrist,root+new P(level==0?-.28f:.39f,level==2?1.05f:level==3?.84f:.44f,z*2),windup*(1-castPower));if(level==1)wrist=P.Lerp(wrist,root+new P(.91f,.22f,z),Ease(burstTime*6));}
   P pole=elbow-(m[ix+4]+m[ix+6])*.5f;
   pole=P.Lerp(pole,new P(-.29f,-.24f,outward*.117f),.45f);
   arm.Solve(basis,basePoint,World(wrist),Dir(pole),size,false,0,dt);
   P hand=arm.tip.joint.position,forearm=arm.lower.joint.position;
   P grip=hand+(hand-forearm).normalized*.078f*size;
   Rod(P.Lerp(forearm,hand,.75f),P.Lerp(forearm,hand,.86f),hero&&Weapon==7?.052f:.042f,light);
   Rod(hand,grip,hero?.039f:.045f,sole);
   if(chief){Rod(forearm,hand,level==2?.101f:.068f,Sigil);if(level==3)Rod(grip,grip+Dir(new P(.36f,.47f,0)),.033f,ice);if(level==1)Ball(grip,.094f,.094f,.094f,Sigil);}
   if(!hero){
    if(!chief){
     Rod(P.Lerp(forearm,hand,.24f),P.Lerp(forearm,hand,.84f),guard.style==Style.Enforcer?.081f:.052f,light);
     if(guard.style==Style.Striker)Ball(grip,.068f,.068f,.068f,light);
    }
    continue;
   }
   if(Kit==9||Kit==11){
    Rod(P.Lerp(forearm,hand,.13f),P.Lerp(forearm,hand,.47f),.069f,sole);
    int bands=Kit==9?3:1;
    for(int j=0;j<bands;j++){
     float t=Kit==9?.16f+j*.107f:.23f;
     Color led=Kit==9?Color.Lerp(Fabric,ice,chargeMeter*.01f):savedByKit?trim:gold;
     Rod(P.Lerp(forearm,hand,t),P.Lerp(forearm,hand,t+(Kit==9?.055f:.145f)),.071f,led);
    }
   }
   if(Weapon==7){
    Rod(P.Lerp(forearm,hand,.42f),P.Lerp(forearm,hand,.91f),.056f,sole);
    for(int j=0;j<3;j++){
     float t=.5f+j*.15f;
     Rod(P.Lerp(forearm,hand,t),P.Lerp(forearm,hand,t+.055f),.058f,Fabric);
    }
   }
   if(Weapon==5&&side==1){
    float carry=preview?-1.19f:Lerp(-1.17f,-2.88f,Max(slideMix,Max(jump,pace*.73f)));
    float angle=Lerp(carry,Lerp(.14f,1.52f,near),contact);
    P axis=Dir(new P(Cos(angle),Sin(angle),-.058f))*size;
    float length=Lerp(.48f,.64f,contact)*(1-.92f*Max(plant,climb));
    P end=grip+axis*length;
    Rod(grip-axis*.085f,end,.022f,armor);
    Rod(grip-axis*.077f,grip+axis*.065f,.031f,sole);
    Rod(grip+axis*.05f,grip+axis*.081f,.036f,Fabric);
    Rod(end-axis*.078f,end,.027f,Fabric);
    Rod(end,end+axis*.022f,.028f,sole);
   }
   if(Weapon==6){
    P tip=grip+Dir(new P(.014f,0,z*.76f))*size;
    P axis=(forearm-hand).normalized*size*(1-.73f*Max(plant,climb));
    Rod(grip,tip,.025f,trim);Rod(tip-axis*.142f,tip+axis*.40f,.025f,armor);
    Rod(tip+axis*.29f,tip+axis*.365f,.028f,light);
   }
  }
 }
}
}
