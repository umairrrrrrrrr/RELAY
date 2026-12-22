using UnityEngine;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
 bool hanging;
 float holdTime,releaseLock;
 void GrabEdge(float face,float top){
  Traverse(face+dir*.83f,top,true);
  hanging=true;holdTime=0;buffer=flight=grace=0;dive=false;v=0;
  Play(Cue.Grip,.61f);Burst(face,top,5,Accent);
 }
 bool HangStep(float dt,int move,bool low){
  holdTime+=dt;
  float edge=toX-dir*.83f;
  float t=Ease(holdTime/.15f);
  x=Lerp(fromX,edge-dir*.32f,Ease(holdTime/.10f));
  y=Lerp(fromY,toY-1.68f,fromY>=toY-.05f?Ease((holdTime-.08f)/.14f):t)+.027f*Sin(holdTime*4.2f)*t;
  mantle=duration*(1-.185f*t);
  bool kick=buffer>0&&move==-dir;
  if(low||kick){
   hanging=false;mantle=grace=buffer=0;releaseLock=.29f;
   dir=-dir;v=dir*(kick?7.6f:1.5f);vy=kick?10.25f:-2.2f;
   if(kick){stepped=false;Play(Cue.Jump);Note("WALL KICK");}
   return true;
  }
  if(holdTime<(fromY>=toY-.05f?.23f:.15f)||!(move==dir||climbInput||buffer>0))return true;
  Fx("mantle",.45f);fromX=x;fromY=y;hanging=false;buffer=0;
  return false;
 }
 // Crouch near a roof edge from a standstill to lower into a hang.
 bool LowerAtEdge(int move){
  if(!ground||stun>0||dash>0||slide>0||move!=0||Abs(v)>1.2f||deck!=0||releaseLock>0)return false;
  foreach(var roof in roofs){
   if(Abs(y-roof.h)>.03f||x<roof.a||x>roof.b)continue;
   bool right=roof.b-x<.72f&&roof.b<End,left=x-roof.a<.72f&&roof.a>0;
   if(!right&&!left)return false;
   dir=right?-1:1;
   GrabEdge(right?roof.b:roof.a,roof.h);holdTime=0;return true;
  }
  return false;
 }
}
}

