var go=new UnityEngine.GameObject("RELAY technique checks");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
object G(string k)=>ty.GetField(k,flags).GetValue(r);
void S(string k,object v)=>ty.GetField(k,flags).SetValue(r,v);
void Call(string k,params object[] args)=>ty.GetMethod(k,flags).Invoke(r,args);
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);
void Check(bool b,string msg){if(!b)throw new System.Exception(msg);}
int steps=0,grabs=0;
for(int l=0;l<4;l++){
 S("level",l);Call("ResetRun");S("page",System.Enum.ToObject(G("page").GetType(),2));
 float fork=(float)Prop("Fork"),floor=(float)Prop("BaseY");
 foreach(int rate in new[]{120,165}){
 void Step(int dir,bool low=false)=>Call("Tick",1f/rate,dir,low,false,false,false);
 foreach(int dir in new[]{-1,1}){
  Call("ResetRun");S("x",fork+(dir==1?.25f:5.15f));S("y",floor);S("dir",dir);
  for(int i=0;i<rate;i++)Step(dir);
  float stop=(float)G("x")-fork;
  Check(System.Math.Abs(stop-(3.14f-dir*1.57f))<.02f,"step 1 "+stop);
  Step(dir,true);for(int i=0;i<rate*.49f;i++)Step(dir);Check(((float)G("x")-fork-3.14f)*dir>1.38f,"slide");
  steps++;
  if(dir==1)for(int id=3;id<=4;id++){
   Call("ResetRun");float c=fork+3.14f+(id-3)*2.82f;
   S("x",c);S("deck",id);S("y",floor+(id==3?1.12f:2.18f));
   for(int j=0;j<rate;j++)Step(1);
   Check((int)G("deck")==id&&System.Math.Abs((float)G("x")-c-1.25f)<.02f,"upper step "+id);steps++;
  }
  void Probe(float a,float height,float half){
   float h=(float)ty.GetMethod("Floor",flags).Invoke(r,new object[]{a});
   foreach(bool drop in new[]{false,true}){
    Call("ResetRun");S("x",a-dir*(half+.31f));S("y",h);S("dir",dir);S("buffer",.16f);
    for(int i=0;i<rate*.6f&&!(bool)G("hanging");i++)Step(dir);
    Check((bool)G("hanging"),"grab "+a+" "+dir+" "+G("x"));
    for(int i=0;i<rate*.32f;i++)Step(0);
    Check((bool)G("hanging")&&(float)G("y")>=h,"hold");
    if(drop){Step(0,true);for(int i=0;i<rate*.4f;i++)Step(0);Check(!(bool)G("hanging")&&(bool)G("ground")&&System.Math.Abs((float)G("y")-h)<.01f,"drop");}
    else{
     S("buffer",.16f);for(int i=0;i<rate*.72f;i++)Step(0);
     Check((bool)G("ground")&&System.Math.Abs((float)G("y")-h-height)<.01f&&System.Math.Abs((float)G("x")-a)<.04f,"climb "+a+" "+dir+" "+G("y"));
    }
    grabs++;
   }
  }
  foreach(float a in (float[])Prop("gates"))Probe(a,1.88f,.86f);
  if(l==0)foreach(float a in (float[])Prop("Stations"))Probe(a,1.44f,.4f);
 }
 }
}
return steps+" step blocks and "+grabs+" obstacle catches with climb or release";
}finally{UnityEngine.Object.DestroyImmediate(go);}
