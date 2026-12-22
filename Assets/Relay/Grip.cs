using UnityEngine;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
 bool hanging,objectGrip;
 float gripEdge;
 // Close takeoffs use a hand catch. Longer assisted jumps still clear the top.
 bool TryObjectGrip(float next,int move){
  if(ground||mantle>0||onWall||releaseLock>0||dash>0||slide>0||dive||stun>0||hit>0||arena)return false;
  int approach=flight>0?jumpHeading:move!=0?move:dir;
  bool Catch(float center,float half,float rise){
   float edge=center-approach*half;
   float gap=(edge-x)*approach;
   if(gap<-.06f||(edge-next)*approach>.48f||move==-approach)return false;
   float top=Floor(center)+rise;
   bool aimed=flight>0&&Abs(aimX-center)<.02f;
   if(aimed&&Abs(hopOrigin-center)>1.95f)return false;
   if(!aimed&&(vy>1.8f||(move==0&&v*approach<=0)))return false;
   if(top-y<.12f||top-y>1.22f||y<Floor(center)+.29f)return false;
   dir=approach;
   StartGrip(edge,top,half);
   return true;
  }
  foreach(float a in gates)if(Catch(a,.86f,Hatch))return true;
  if(level==0)for(int i=0;i<Stations.Length;i++)
   if((broken&(1<<i))==0&&Catch(Stations[i],.4f,1.44f))return true;
  return false;
 }
 float holdTime,releaseLock;
 void GrabEdge(float face,float top)=>StartGrip(face,top,0);
 void StartGrip(float face,float top,float half){
  gripEdge=face;objectGrip=half>0;
  Traverse(face+dir*(objectGrip?half:.83f),top,true);
  if(objectGrip)duration=mantle=.5f;
  hanging=true;holdTime=0;buffer=flight=grace=0;dive=false;v=0;
  Play(Cue.Grip,.61f);Burst(face,top,5,Accent);
 }
 bool HangStep(float dt,int move,bool low){
  holdTime+=dt;
  float edge=gripEdge;
  float t=Ease(holdTime/.15f);
  x=Lerp(fromX,edge-dir*.32f,Ease(holdTime/.10f));
  float hangY=objectGrip?Max(Floor(toX)+.045f,toY-1.57f):toY-1.68f;
  y=Lerp(fromY,hangY,fromY>=toY-.05f?Ease((holdTime-.08f)/.14f):t)+.027f*Sin(holdTime*4.2f)*t;
  mantle=duration*(1-.185f*t);
  bool kick=buffer>0&&move==-dir;
  if(low||kick){
   hanging=objectGrip=false;mantle=grace=buffer=0;releaseLock=.29f;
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

