var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();
void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);
int tests=0,adjusted=0,fail=0;
for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");
 var route=Prop("route");var walls=(float[])route.GetType().GetField("screens").GetValue(route);
 float H(float a)=>(float)ty.GetMethod("Floor",flags).Invoke(r,new object[]{a});
 int before=tests;
 void Probe(float a,float rise,bool phase=false){
 foreach(int rate in new[]{120,165})foreach(int dir in new[]{-1,1})foreach(float request in new[]{1.02f,2.6f,4.5f}){
  Call("ResetRun");float h=H(a),gap=request;
  // Fit each approach to the clear runway. Never spawn inside a coil, gate, gap or another obstacle.
  void Limit(float b,float margin){
   float distance=(a-b)*dir;
   if(distance>.01f)gap=System.Math.Min(gap,distance-margin);
  }
  foreach(float b in (float[])Prop("gates"))Limit(b,1.05f);
  foreach(float b in (float[])Prop("crates"))Limit(b,.74f);
  foreach(float b in (float[])Prop("Stations"))Limit(b,1.04f);
  foreach(float b in (float[])route.GetType().GetField("coils").GetValue(route))Limit(b,1.18f);
  foreach(float b in walls)Limit(b,.64f);
  while(gap>1&&H(a-dir*gap)!=h)gap-=.2f;
  if(gap<request)adjusted++;
  float start=a-dir*gap;
  if(gap<.6f||H(start)!=h)throw new System.Exception("No runway at "+a);
  S("clock",gap*rate*.02f);S("x",start);S("y",h);S("dir",dir);S("v",gap==1.02f?0:7.6f*dir);S("buffer",.16f);
  bool ok=false;bool ledge=false;
  for(int j=0;j<rate*2;j++){
   Call("Tick",1f/rate,dir,false,false,false,false);
   if((int)G("life")<5)break;
   if(!(bool)G("ground"))continue;
   float y=(float)G("y")-h;
   if(phase&&!ledge&&System.Math.Abs(y-1.92f)<.01f){ledge=true;S("buffer",.16f);continue;}
   if(System.Math.Abs(y-rise)<.01f&&System.Math.Abs((float)G("x")-a)<.88f){
    S("buffer",.16f);Call("Tick",1f/rate,dir,false,false,false,false);ok=(float)G("vy")>2;break;
   }
   break;
  }
  if(ok)tests++;else{fail++;if(fail<=24)trace.AppendLine($"L{l} a{a} gap{gap} dir{dir} h{G("y")} x{G("x")} life{G("life")}");}
 }}
 foreach(float a in (float[])Prop("crates"))Probe(a,.91f);
 foreach(float a in (float[])Prop("gates"))Probe(a,1.88f);
 if(l<2)foreach(float a in (float[])Prop("Stations"))Probe(a,l==0?1.44f:2.54f);
 foreach(float a in walls)Probe(a,3.84f,true);
 trace.AppendLine($"District {l+1} success {tests-before}");
}
return trace+$"{tests} passed, {fail} missed, {adjusted} adjusted runways";
}finally{UnityEngine.Object.DestroyImmediate(go);}
