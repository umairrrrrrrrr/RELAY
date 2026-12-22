var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();
int passed=0;
for(int l=0;l<4;l++)foreach(float start in new[]{0f,1.57f,2.3f,4f,5.05f})foreach(int speed in new[]{0,1})foreach(int hz in new[]{120,165}){
 S("level",l);S("runner",l%3);S("weapon",4);ty.GetMethod("ResetRun",flags).Invoke(r,null);
 float fork=(float)ty.GetProperty("Fork",flags).GetValue(r);
 S("x",fork+start);S("y",ty.GetProperty("BaseY",flags).GetValue(r));S("v",speed*7.6f);S("clock",start*2);S("buffer",.16f);
 // Starts inside the first opening are only valid in a slide. Jump as the head clears.
 if(start>1.57f&&start<4.71f){
  S("slide",.45f);S("buffer",0f);
  for(int frame=0;frame<hz&& (float)G("x")<fork+4.72f;frame++)
   tick.Invoke(r,new object[]{1f/hz,1,false,false,false,false});
  S("buffer",.16f);
 }
 int expected=start<=1.57f?3:4;int wait=0;
 for(int i=0;i<hz*5;i++){
  if(wait>0&&--wait==0)S("buffer",.16f);
  tick.Invoke(r,new object[]{1f/hz,1,false,false,false,false});
  int d=(int)G("deck");
  if(d==expected&&(bool)G("ground")){
   if(d==1){passed++;break;}
   expected=d==5?1:d+1;wait=hz/9;
  }
  if(i==hz*5-1||(int)G("life")<5)throw new System.Exception($"L{l} start {start} speed {speed} hz {hz} missed {expected} at {G("x")} y={G("y")}");
 }
}
return passed+" climbs to moving deck OK";
}finally{UnityEngine.Object.DestroyImmediate(go);}
