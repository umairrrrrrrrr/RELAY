var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();

void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
void Check(bool b,string k){if(!b)throw new System.Exception(k);}
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);

int tests=0;foreach(int rate in new[]{120,180,240})foreach(int direction in new[]{-1,1})foreach(float gap in new[]{1.02f,2.6f,4.5f})foreach(float a in new[]{8f,14f,34f}){
 S("level",0);Call("ResetRun");float h=a==8?1.44f:a==14?1.88f:1.41f;
 S("x",a-gap*direction);S("y",a==34?.5f:0f);S("dir",direction);S("v",gap==1.02f?0:7.6f*direction);S("buffer",.16f);
 bool hit=false;for(int j=0;j<rate;j++){
 Call("Tick",1f/rate,direction,false,false,false,false);
 if((bool)G("ground")&&(float)G("y")>h-.01f){hit=true;break;}
 }
 if(!hit){trace.AppendLine("miss "+a+" dir "+direction+" gap "+gap+" at "+G("x")+" y "+G("y"));continue;}
 S("buffer",.16f);Call("Tick",1f/rate,direction,false,false,false,false);
 Check((float)G("vy")>5,"jump from "+a);
 tests++;
}
return tests+" landings and launches\n"+trace;
}finally{UnityEngine.Object.DestroyImmediate(go);}
