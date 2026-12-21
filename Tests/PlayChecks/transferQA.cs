var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();
void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
int count=0;
foreach(int hz in new[]{120,165})foreach(int dir in new[]{-1,1})foreach(int l in new[]{0,2,3}){
 S("level",l);Call("ResetRun");
 float a=l==0?71:l==2?84:141;
 float h=(float)ty.GetMethod("Floor",flags).Invoke(r,new object[]{a});
 float[] targets=l==0?new[]{a,a+4}:new[]{a,a+1.56f,a+3};
 float[] heights=l==0?new[]{.91f,1.88f}:new[]{.91f,1.92f,3.84f};
 if(dir<0){System.Array.Reverse(targets);System.Array.Reverse(heights);}
 S("x",targets[0]);S("y",h+heights[0]);S("dir",dir);S("v",0f);
 for(int k=1;k<targets.Length;k++){
  if(dir<0&&l!=0)k=2;
  S("buffer",.16f);
  for(int n=0;n<hz*2;n++){
   Call("Tick",1f/hz,dir,false,false,false,false);
   if(!(bool)G("ground"))continue;
   if(System.Math.Abs((float)G("x")-targets[k])>.64f||System.Math.Abs((float)G("y")-h-heights[k])>.02f)throw new System.Exception($"L{l} dir{dir} at {G("x")} expected {targets[k]}");
   count++;break;
  }
 }
}
if(count!=16)throw new System.Exception("Only "+count+" transfers");return count+" chained transfers";
}finally{UnityEngine.Object.DestroyImmediate(go);}
