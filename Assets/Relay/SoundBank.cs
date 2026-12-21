using UnityEngine;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
 enum Cue { Step,Steel,Wet,Snow,Jump,Land,Slide,Grip,Rush,Punch,Kick,Baton,Impact,Heavy,Parry,Clang,Warning,Pickup,Checkpoint,Phase,Finish,Select,Equip,Coil,Collapse,Wind,Rain,Foundry,Blizzard }
 AudioSource[] voices;
 AudioSource atmosphere;
 int voice,atmos=-1;
 bool muted;
 readonly System.Random variation=new(420);
 static readonly float[] lengths={.22f,.34f,.29f,.31f,.32f,.48f,.68f,.26f,.5f,.224f,.32f,.32f,.36f,.52f,.84f,.6f,.32f,.51f,.85f,.62f,2.1f,.09f,.38f,.4f,.71f,6,6,6,6};
 const int Rate=24000;
 // Short layers use a low resonant body, a high transient and a delayed tail.
 // Render once at startup, leaving the physics and rendering loops allocation free for audio.
 AudioClip RenderCue(Cue cue){
  int count=RoundToInt(lengths[(int)cue]*Rate);
  float[] samples=new float[count];var rng=new System.Random(437+(int)cue*101);
  float lo=0,mid=0,prev=0,phaseA=0,peak=0,drop=0;
  bool loop=(int)cue>=(int)Cue.Wind;
  for(int i=0;i<count;i++){
   float t=i/(float)Rate,u=i/(float)count;
   float noise=(float)rng.NextDouble()*2-1;
   lo+=.041f*(noise-lo);mid+=.28f*(noise-mid);
   float body=lo*6,grain=(mid-lo)*2,edge=noise-mid;
   float a=Exp(-t*32),b=Exp(-t*12),p=0;
   float impact=Sin(2*PI*(68*t+1.68f*(1-a)));
   float soleHit=.41f*impact*b+.26f*body*a+.17f*edge*Exp(-Abs(t-.026f)*185);
   float gust=Sin(PI*u);
   switch(cue){
    case Cue.Step: p=soleHit+.18f*grain*b;break;
    case Cue.Steel: p=soleHit+.18f*(Sin(1770*t)+.52f*Sin(3514*t)+.38f*Sin(5735*t))*b;break;
    case Cue.Snow: p=soleHit*.48f+(.38f*grain+.23f*edge)*Sin(u*PI*3.4f)*b;break;
    case Cue.Wet: p=soleHit+.31f*grain*b+.32f*edge*Exp(-Abs(t-.058f)*25);break;
    case Cue.Jump: p=soleHit*.76f+(.26f*grain+.19f*body)*gust*b*3;break;
    case Cue.Land: p=soleHit+.52f*impact*Exp(-t*10)+(.49f*grain+.3f*body)*Exp(-Abs(t-.061f)*34);break;
    case Cue.Slide: p=(.4f*grain+.2f*edge+.33f*body)*(.64f+.17f*Sin(t*42)+.19f*Sin(t*133))*Sqrt(gust);break;
    case Cue.Grip: p=(.27f*edge+.33f*grain+Sin(1190*t)*.19f)*a+.26f*body*b;break;
    case Cue.Punch: case Cue.Kick: case Cue.Baton: case Cue.Rush:
     float sweep=Exp(-Pow((u-.31f)*5,2));
     phaseA+=2*PI*(115+310*(1-u))/Rate;
     p=(.32f*body+.58f*grain+.16f*edge)*sweep+body*.16f*gust;
     if(cue==Cue.Baton)p+=.38f*Sin(phaseA*2)*sweep;
     if(cue==Cue.Kick)p+=.33f*Sin(phaseA*.49f)*sweep;
     if(cue==Cue.Rush)p+=.21f*Sin(phaseA*.58f)*gust;break;
    case Cue.Heavy: case Cue.Impact:
     float low=cue==Cue.Heavy?53:92;
     p=Sin(2*PI*(low*t+2.12f*(1-a)))*Exp(-t*(cue==Cue.Heavy?9:16))+.6f*body*a+.82f*(edge+grain)*Exp(-Abs(t-.012f)*97)+.31f*grain*b;break;
    case Cue.Parry: case Cue.Clang:
     float hz=cue==Cue.Parry?870:522;
     p=.76f*edge*a+.36f*body*b+(.29f*Sin(hz*2*PI*t)+.24f*Sin(hz*11.8f*t)+.17f*Sin(hz*15.83f*t))*Exp(-7*t);break;
    case Cue.Warning: p=(.34f*Sin(2*PI*356*t)+.13f*Sin(2*PI*714*t)+.19f*grain)*gust*gust;break;
    case Cue.Checkpoint:case Cue.Pickup:case Cue.Finish:case Cue.Select:case Cue.Equip:
     float interval=cue==Cue.Finish?.157f:cue==Cue.Pickup?.062f:.109f;
     int notes=cue==Cue.Finish?5:cue==Cue.Select?1:cue==Cue.Checkpoint?3:2;
     for(int n=0;n<notes;n++){
      float time=t-interval*n;if(time<0)break;
      float pitch=(cue==Cue.Pickup?659.25f:cue==Cue.Select?430:329.63f)*(n==0?1:n==1?1.5f:n==2?2:n==3?2.24f:2.52f);
      float wave=time*2*PI*pitch;
      p+=(Sin(wave)+.26f*Sin(wave*2.004f)+.12f*Sin(wave*3.02f))*Exp(-time*(cue==Cue.Finish?3.9f:10))*Min(1,time*340);
     }break;
    case Cue.Coil:case Cue.Phase:
     p=(.4f*edge+.4f*body+.42f*Sin(2*PI*(t*88+3*Sin(t*31))))*b+.22f*grain*gust;break;
    case Cue.Collapse: p=.49f*impact*Exp(-7*t)+.66f*body*b+.35f*grain*Exp(-Abs(t-.16f)*23);break;
    case Cue.Rain:
     drop*=.989f;if(noise>.999f)drop=.45f;
     p=.29f*grain+.24f*edge+.18f*body+drop*Sin(13200*t);break;
    case Cue.Foundry: p=.28f*body+.19f*grain+.16f*Sin(2*PI*60*t)+.11f*Sin(2*PI*121*t)*Cos(t*PI);break;
    default: p=(.36f*body+.13f*grain)*(.72f+.2f*Sin(PI*t)+.08f*Sin(4*PI*t));
     if(cue==Cue.Blizzard)p+=.11f*Sin(2*PI*390*t+11*Sin(PI*t))*gust+.18f*grain;break;
   }
   if(!loop){
    if(i>1392)p+=samples[i-1393]*.14f;
    if(i>2351)p+=samples[i-2352]*.084f;
   }
   prev=Lerp(prev,p,.85f);
   samples[i]=prev*Min(1,i/38f)*Min(1,(count-i)/410f);peak=Max(peak,Abs(samples[i]));
  }
  for(int j=0;j<count;j++)samples[j]*=.81f/Max(peak,.01f);
  var clip=AudioClip.Create("Relay / "+cue,count,1,Rate,false);
  clip.SetData(samples,0);return clip;
 }
 void MakeAudio(){
  if(!sound)return;
  muted=PlayerPrefs.GetInt(Key+"Muted",0)==1;
  clips=new AudioClip[lengths.Length];for(int i=0;i<clips.Length;i++)clips[i]=RenderCue((Cue)i);
  voices=new AudioSource[12];
  for(int i=0;i<voices.Length;i++){
   var source=gameObject.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;voices[i]=source;
  }
  atmosphere=sound;atmosphere.loop=true;atmosphere.spatialBlend=0;
 }
 void Mix(){
  if(!atmosphere||clips==null)return;
  if(atmos!=level){
   atmos=level;atmosphere.clip=clips[(int)Cue.Wind+level];atmosphere.volume=0;atmosphere.Play();
  }
  atmosphere.volume=MoveTowards(atmosphere.volume,muted?0:ambientLevel*(paused?.03f:Front?.067f:.125f),Time.unscaledDeltaTime*.32f);
 }
 void ToggleAudio(){
  muted=!muted;PlayerPrefs.SetInt(Key+"Muted",muted?1:0);PlayerPrefs.Save();
  if(voices!=null)foreach(var src in voices)src.Stop();
  if(atmosphere)atmosphere.volume=0;Play(Cue.Select,.32f);
 }
 void Play(Cue cue,float volume=.6f,float pan=0){
  if(muted||voices==null||clips==null)return;
  AudioSource src=voices[voice++%voices.Length];src.Stop();src.clip=clips[(int)cue];
  src.pitch=cue==Cue.Finish||cue==Cue.Pickup||cue==Cue.Checkpoint?1:.925f+(float)variation.NextDouble()*.15f;
  src.panStereo=Clamp(pan,-.76f,.76f);src.volume=volume*effectsLevel;src.Play();
 }
 Cue StepSound=>level==1?Cue.Wet:level==2?Cue.Steel:level==3?Cue.Snow:Cue.Step;
 void StopAudio(){
  if(atmosphere){atmosphere.Stop();atmosphere.clip=null;}
  if(voices!=null)foreach(var v in voices)if(v)Release(v);
  voices=null;atmos=-1;
 }
}
}
