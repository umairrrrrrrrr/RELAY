using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;
using V=UnityEngine.Vector2;
namespace Relay {
public partial class NightRun {
 // Two-link analytic IK. Bend is expressed in the actor's local frame.
 static P Joint(P root,ref P end,float upper,float lower,P pole){
  P axis=end-root;
  float d=Clamp(axis.magnitude,Abs(upper-lower)+.003f,upper+lower-.0001f);
  axis=axis.sqrMagnitude<1e-7f?P.down:axis.normalized;
  end=root+axis*d;
  float along=(d*d+upper*upper-lower*lower)/(2*d);
  P cross=P.ProjectOnPlane(pole,axis);
  if(cross.sqrMagnitude<.0001f)cross=P.Cross(axis,P.forward);
  return root+axis*along+cross.normalized*Sqrt(Max(0,upper*upper-along*along));
 }
 static float Pulse(float t,float start,float apex,float release,float end)=>
  Ease((t-start)/(apex-start))*Ease((end-t)/(end-release));
 void Body(float px,float py,int sign,Guard g){
  if(takes!=null){HumanBody(px,py,sign,g);return;}
  bool hero=g==null,pose=hero&&Front;
  bulky=!hero&&g.maxHP>=5;
  float pace=hero?stride:g.walk,p=hero?phase:g.step;
  float jumping=hero?Ease(air):0,low=hero?Ease(lean):0;
  float fall=hero?(life<=0?Ease(1-death/.56f):0):Ease(g.fall);
  float vaultT=hero&&mantle>0?1-mantle/duration:0;
  float vault=Sin(PI*vaultT),rise=hero?Clamp01(.5f+vy*.046f):0;
  float guardWind=hero?0:Clamp01(g.wind/Wind);
  float windup=Sin(PI*guardWind);
  float t=hero?1-hit/.34f:0;
  float strike=hero?Pulse(t,0,.262f,.38f,1):
    g.wind>0?Ease(1-g.wind/.15f):Ease((g.wait-(1.12f-level*.12f-.22f))/.22f);
  float prep=hero?Pulse(t,0,.08f,.09f,.24f):windup;
  float kick=hero&&((combo==3)||airKick)?strike:0;
  float punch=strike-kick;
  float target=hero?2.6f:(x-px)*sign;
  if(hero&&strike>0)foreach(var foe in foes){
   float dx=(foe.x-foe.recoil-px)*sign;
   if((foe.hp>0||foe.flash>0)&&dx>0&&dx<target&&Abs(foe.y-py)<1.75f)target=dx;
  }
  bool baton=hero&&Weapon==5;
  float close=Ease((1.82f-target)/.46f);
  float block=hero?Ease(parry*7):0;
  float recoil=hero?Ease(stun/.3f):Ease(g.stun/.45f);
  float impact=hero?Sin(PI*land/.21f):0;
  float dashPose=hero?Sin(PI*dash/.18f):0;
  float duck=hero&&dive?jumping*Clamp01(-vy/12):0;
  float guard=hero?(pose?.12f:Max(fight,Max(punch,block))*(1-jumping)*(1-vault)):1;
  float walk=pace*(1-jumping)*(1-low)*(1-dashPose);
  float breathe=Sin(clock*(hero?3.6f:3.1f)+(hero?0:g.home));
  int lead=hero&&combo==2&&!baton?-1:1;
  float twist=.28f*guard+.32f*Sin(p)*walk+.44f*lead*punch-.25f*prep-.5f*kick;
  if(pose)twist=.53f+.05f*breathe;
  float h=.983f-.066f*guard+.011f*breathe-.14f*impact-.065f*walk-.042f*Cos(2*p)*walk-.109f*jumping-.095f*dashPose;
  h-=vault*(high?.185f:.24f);
  float sway=.04f*Sin(p*2)*walk+Lerp(.245f,.086f,close)*punch-.076f*prep-.085f*recoil;
  P hip=new(sway,Lerp(h,.167f,low),0);
  float tilt=.055f+.235f*walk+.09f*guard+.12f*jumping+Lerp(.225f,.094f,close)*punch-.38f*kick-.33f*recoil+.19f*impact+.26f*dashPose+.285f*vault;
  float spine=.565f-.055f*impact;
  P neck=hip+P.Lerp(new P(tilt,Sqrt(Max(.035f,spine*spine-tilt*tilt)),0),new P(-.461f,.295f,0),low);
  P head=neck+new P(.051f+.04f*walk-.113f*low,.163f-.035f*low-.027f*guard,0);
  float rot=fall*1.54f;
  bodySin=Sin(rot);bodyCos=Cos(rot);facing=sign;
  modelScale=pose?2.39f+.06f*Ease(panelTime*2):bulky?1.059f:1;
  origin=new P(px,py+fall*.174f,hero?-2.6f:-1.1f-(g.home%5)*.074f);
  light=hero?Fabric:bulky?Hex(0xff9d33):Hex(0xff333f);
  cloth=hero?Dye(0x22273d):Dye(0x352535);
  armor=hero?Dye(0x38425c,.48f):bulky?Dye(0x685044,.48f):Dye(0x524052,.48f);
  trim=hero?Dye(0x626e85,.51f):Dye(0x836575,.51f);
  sole=Dye(0x121524);
  if(hero?stun>.195f:g.flash>.063f){armor=Dye(0xcc5647,.48f);cloth=Dye(0x823443);}
  if(dashPose>0)armor=Dye(0x369caa,.5f);
  if(block>0)Oval(new V(px+sign*.39f,py+1.2f),.425f,.59f,Hex(0x47ecfa,.33f*block));
  Jacket(hip,neck,twist,hero);
  Helmet(neck,head,hero,pose?-.39f:-.065f+.12f*punch);
  if(hero){
   P last=neck;
   for(int j=1;j<=18;j++){
    float u=j/18f;
    float wave=Sin(u*6-clock*(pose?4:9))*.087f+Sin(u*10-clock*6)*.03f;
    P q=neck+new P(-u*((pose?.94f:.55f)+.57f*pace),.034f+u*(wave-(pose?.19f:.37f)*(1-pace)-.018f*vy),.065f*Sin(u*4-clock*2));
    Band(last-(q-last)*.19f,q,.055f-.035f*u,light,.019f);last=q;
   }
  }
  for(int side=-1;side<=1;side+=2){
   float z=-side*.096f;
   float angle=p+(side<0?PI:0),s=Sin(angle);
   float step=Repeat(angle-PI+1,2*PI),u=Clamp01((step-2)/(2*PI-2));
   float strideLength=hero?.493f:.3125f;
   // Stance travels backwards exactly as fast as the root advances.
   float travel=step<2?(1-step)*strideLength:Lerp(-strideLength,strideLength,Ease(u))-.17f*Sin(2*PI*u);
   float lift=step<2?0:Sin(PI*u)*(.43f+.174f*Cos(PI*u))*(hero?1:.55f);
   P socket=hip+new P(side*.04f*Cos(angle)*walk,0,z);
   P foot=P.Lerp(new P(side*(.168f+.177f*guard)-.04f,.096f,z*1.3f),new P(travel,.096f+lift,z),walk);
   P airTarget=side==1?new P(.4f+.08f*rise,.12f+.47f*rise,z):new P(-.28f-.26f*rise,.13f+.18f*rise,z);
   foot=P.Lerp(foot,airTarget,jumping);
   foot=P.Lerp(foot,new P(.16f*side,.092f,z),duck);
   foot=P.Lerp(foot,new P(side==1?.884f:.22f,.096f,z),low);
   foot=P.Lerp(foot,new P(side==1?.48f:-.63f,.14f,z),dashPose);
   if(vaultT>0){
    float swing=Ease((vaultT-(side>0?.04f:.18f))/.64f);
    P tucked=new P(Lerp(-.5f,.52f,swing),.32f+.22f*Sin(swing*PI),z*1.85f);
    foot=P.Lerp(foot,tucked,Pulse(vaultT,0,.28f,.68f,1));
   }
   if(side==1)foot=P.Lerp(foot,socket+new P(Clamp(target-.29f,.61f,.96f),.405f,z),kick);
   else foot=P.Lerp(foot,new P(-.207f,.095f,z),kick*(1-jumping));
   float pitch=-lift*1.92f*walk-.34f*jumping+low*.56f;
   pitch=Lerp(pitch,side==1?.37f:-.19f,kick);
   if(side==1&&kick>0)foot.y+=.07f*Sin(kick*PI);
   P legDirection=(foot-socket).normalized;
   P knee=Joint(socket,ref foot,.461f,.493f,new P(-legDirection.y,legDirection.x,-side*(.09f+.41f*vault)));
   Leg(socket,knee,foot,pitch,side);
   P shoulder=P.Lerp(hip,neck,.8f)+new P(side*.178f*Sin(twist),0,-side*(bulky?.238f:.201f)*Cos(twist));
   P hand=shoulder+new P(side==1?.117f:-.065f,-.605f,-side*.039f);
   hand=P.Lerp(hand,shoulder+new P(.13f-.47f*s,-.235f-.246f*s,-side*.035f),walk);
   hand=P.Lerp(hand,shoulder+new P(side==1?-.44f:.45f,side==1?-.348f:.056f,-side*.061f),jumping);
   hand=P.Lerp(hand,shoulder+new P(side==1?.264f:.51f,.114f-.095f*windup,-side*.013f),guard);
   if(pose)hand=hip+new P(side==1?.294f:-.142f,side==1?.039f:-.092f,-side*.219f);
   hand=P.Lerp(hand,hip+new P(side==1?.18f:-.61f,side==1?.12f:-.078f,-side*.16f),low);
   hand=P.Lerp(hand,shoulder+new P(-.49f,-.193f,-side*.034f),dashPose);
   hand=P.Lerp(hand,shoulder+new P(.315f,.208f,-side*.016f),block);
   hand=P.Lerp(hand,shoulder+new P(-.13f,.075f,-side*.044f),prep);
   if(side==lead){
    float limit=target-shoulder.x-.26f-(baton?.50f*(1-close):0);
    P aim=shoulder+new P(Clamp(limit,.245f,.675f),.072f+(baton?-.14f*close:0),side*.109f);
    hand=P.Lerp(hand,aim,punch);
   }
   hand=P.Lerp(hand,shoulder+new P(-.37f*side,.106f,-side*.063f),kick);
   if(vaultT>0){
    // Hands target a fixed point on the obstacle, independent of root travel.
    float edge=high?toX-sign*.83f:(fromX+toX)*.5f;
    P anchor=new((edge-px)*sign,(high?toY:fromY+.897f)-py,-side*.17f);
    float weight=high?Pulse(vaultT,0,.14f,.55f,.87f):side==1?Pulse(vaultT,.01f,.155f,.442f,.615f):0;
    if(!high&&side==-1)hand=P.Lerp(hand,shoulder+new P(-.51f,.069f,.035f),vault);
    hand=P.Lerp(hand,anchor,weight);
   }
   P armDirection=(hand-shoulder).normalized;
   P elbow=Joint(shoulder,ref hand,.326f,.322f,new P(armDirection.y,-armDirection.x,-side*.31f));
   Arm(shoulder,elbow,hand,hero,side,punch,close);
  }
 }
}
}
