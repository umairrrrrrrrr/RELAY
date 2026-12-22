var r=UnityEngine.Object.FindAnyObjectByType<Relay.NightRun>();var ty=r.GetType();
var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object G(string k)=>ty.GetField(k,flags).GetValue(r);
void S(string k,object v)=>ty.GetField(k,flags).SetValue(r,v);
void Call(string k,params object[] args)=>ty.GetMethod(k,flags).Invoke(r,args);
var log=new System.Text.StringBuilder();
var beds=(UnityEngine.AudioSource[])G("beds");
var voices=(UnityEngine.AudioSource[])G("voices");
var wait=new UnityEngine.WaitForSecondsRealtime(1.2f);
void Check(bool ok,string s){if(!ok)log.AppendLine("FAIL "+s);}
System.Collections.IEnumerator Listen(){
 var old=new System.Collections.Generic.Dictionary<string,object>();
 foreach(string k in new[]{"page","level","weapon","muted","effectsLevel","ambientLevel","musicLevel","fight","freeze","started","paused"})old[k]=G(k);
 try{
  S("page",System.Enum.ToObject(old["page"].GetType(),2));S("muted",false);
  S("ambientLevel",1f);S("musicLevel",1f);S("effectsLevel",1f);
  float[] block=new float[2048];
  for(int l=0;l<4;l++){
   S("level",l);Call("ResetRun");S("freeze",200f);S("fight",1f);S("weapon",l+4);
   yield return wait;
   int j=(int)G("group");var s=beds[j];var d=beds[j+1];var w=beds[j+2];
   foreach(var src in new[]{s,d,w})Check(src.isPlaying&&src.loop&&src.volume>.13f&&src.clip.loadState==UnityEngine.AudioDataLoadState.Loaded,src.clip.name+" silent");
   Check(s.clip.name=="score"+l&&d.clip.name=="drive"+l&&w.clip.name=="world"+l,"district");
   Check(System.Math.Abs(s.timeSamples%d.clip.samples-d.timeSamples)<2400,"sync");
   Check(beds[3-j].clip==null,"old district");
   Call("BeginAttack");
   var arm=new[]{"fist","baton","tonfa","wrap"}[l];
   Check(voices[((int)G("voice")-1)%voices.Length].clip.name==arm+"Air","miss "+arm);
   var guard=((System.Array)G("foes")).GetValue(0);Call("Contact",guard,2);
   Check(System.Array.Exists(voices,v=>v.clip&&v.clip.name==arm+"Tail"),"impact "+arm);
   float peak=0;
   for(int k=0;k<24;k++){
    yield return null;UnityEngine.AudioListener.GetOutputData(block,0);
    foreach(float a in block)peak=System.Math.Max(peak,System.Math.Abs(a));
   }
   log.AppendLine(s.clip.name+" "+w.clip.name+" "+arm+" peak "+peak.ToString("F3")+" sync "+System.Math.Abs(s.timeSamples%d.clip.samples-d.timeSamples));
   Check(peak>.005f&&peak<1,"output "+l);
   S("fight",0f);S("musicLevel",0f);yield return wait;
   Check(s.volume==0&&d.volume==0&&w.volume>.1f,"music slider");S("musicLevel",1f);
  }
  S("ambientLevel",0f);yield return wait;int g=(int)G("group");
  Check(beds[g+2].volume==0&&beds[g].volume>.2f,"ambient slider");
  S("effectsLevel",0f);int v0=(int)G("voice");Call("BeginAttack");Check(v0==(int)G("voice"),"effects slider");
  S("muted",true);yield return null;yield return null;
  foreach(var b in beds)Check(b.volume==0,"mute");
 }finally{
  foreach(var kv in old)S(kv.Key,kv.Value);Call("ResetRun");Call("Paint");
  System.IO.File.WriteAllText("Temp/RelayAudioQA.txt",log.ToString());
 }
}
r.StartCoroutine(Listen());return "Checking district mixes and combat transitions";
