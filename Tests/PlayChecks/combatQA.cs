var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();
void Call(string k,params object[] args)=>ty.GetMethod(k,flags).Invoke(r,args);
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);
void Check(bool success,string name){if(!success)throw new System.Exception(name);}
int roster=0,punches=0,counters=0;
S("page",System.Enum.ToObject(fields["page"].FieldType,2));
for(int l=0;l<4;l++){
 S("level",l);S("arena",false);Call("ResetRun");
 var enemies=(System.Array)G("foes");
 for(int index=0;index<enemies.Length;index++){
  object g=enemies.GetValue(index);var gt=g.GetType();
  object Read(string k)=>gt.GetField(k).GetValue(g);
  void Set(string k,object value)=>gt.GetField(k).SetValue(g,value);
  float a=(float)Read("x"),h=(float)Read("y");bool boss=index==enemies.Length-1;
  foreach(bool defend in new[]{false,true}){
   S("x",a-1.25f);S("y",h);S("life",5);S("safe",0f);S("stun",0f);S("attackDir",-1);S("lockX",a-1.25f);S("freeze",0f);S("parry",defend?.18f:0f);
   Set("wind",.001f);Set("dir",-1);Set("x",a);Set("stun",0f);Set("hp",8);
   if(boss)Call("Duel",g,.008f);else Call("Rival",g,-1.25f,1.25f,.008f);
   Check((int)G("life")== (defend?5:4)&& (defend?(float)G("freeze")>0:(float)G("stun")>0&&(float)G("freeze")==0),"hit or parry "+l+"/"+index);
   if(defend){Check((int)Read("hp")<8,"no counter");counters++;}
  }
  roster++;
 }
}
S("arena",true);
foreach(int rate in new[]{120,165})for(int w=4;w<=7;w++)for(int style=0;style<4;style++){
 S("weapon",w);Call("ResetRun");S("started",true);
 object g=((System.Array)G("foes")).GetValue(0);var gt=g.GetType();
 void Set(string k,object value)=>gt.GetField(k).SetValue(g,value);
 Set("style",System.Enum.ToObject(gt.GetField("style").FieldType,style));Set("hp",12);Set("wait",5f);Set("braced",false);
 float at=(float)G("x");
 for(int n=0;n<3;n++){
  Set("x",at+1.27f);Set("recoil",0f);
  for(int frame=0;frame<(int)(rate*.29f);frame++)Call("Tick",1f/rate,0,false,frame==0,false,false);
  Check((int)G("combo")==n+1&& (int)gt.GetField("hp").GetValue(g)==(n==0?11:n==1?10:8),"combo "+n+" style "+style+" weapon "+w);
  punches++;
 }
}
return $"{roster} enemies including four bosses, {counters} counters, {punches} combo contacts";
}finally{UnityEngine.Object.DestroyImmediate(go);}
