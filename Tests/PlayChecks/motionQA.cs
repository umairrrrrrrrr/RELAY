var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();
S("page",System.Enum.ToObject(fields["page"].FieldType,2));var active=UnityEngine.Object.FindAnyObjectByType<Relay.NightRun>();foreach(var key in new[]{"takes","prefabs","skinShader"})S(key,fields[key].GetValue(active));var human=ty.GetMethod("HumanBody",flags);int samples=0;try{
for(int lane=1;lane<=2;lane++)for(int mode=0;mode<1;mode++){S("timed",mode==1);S("cleared",15);for(int l=0;l<4;l++){
S("level",l);S("runner",l%3);S("weapon",4);ty.GetMethod("ResetRun",flags).Invoke(r,null);
var roofs=(Relay.NightRun.Roof[])ty.GetProperty("roofs",flags).GetValue(r);
var gates=(float[])ty.GetProperty("gates",flags).GetValue(r);
var item=ty.GetProperty("route",flags).GetValue(r);
var coils=(float[])item.GetType().GetField("coils").GetValue(item);
var walls=(float[])item.GetType().GetField("screens").GetValue(item);
float fork=(float)ty.GetProperty("Fork",flags).GetValue(r);int ridden=0,wall=0;int catches=0;float old=0;trace.Append("Route "+(l+1)+" ");
for(int n=0;n<10800;n++){
float reserve=(float)G("bank")-1f/120;S("elapsed",n/120f);S("bank",reserve);if(mode==1&&reserve<=0)break;
float frozen=(float)G("freeze");if(frozen>0){S("freeze",frozen-1f/120);continue;}
float x=(float)G("x");bool jump=false;
foreach(var a in roofs)if(x>a.b-1.02f&&x<a.b-.85f)jump=true;
foreach(float a in coils)if(x>a-2.8f&&x<a-2.5f)jump=true;
var stations=(float[])ty.GetProperty("Stations",flags).GetValue(r);foreach(float a in stations)if(l==2&&x>a-2.65f&&x<a-2.35f)jump=true;float p=x-fork; S("climbInput",lane==2);if(lane==1&&((p>5.25f&&p<5.45f)||(p>15.25f&&p<15.45f)))jump=true;
if((bool)G("onWall"))wall++;if((int)G("deck")==1){ridden++;if(p>15.5f&&p<15.75f)jump=true;}
if(jump)S("buffer",.16f);
bool low=lane==1&&p>.46f&&p<.74f;foreach(float a in gates)if(x>a-2.25f&&x<a-2)low=true;
foreach(float a in stations)if((l==1||l==3)&&x>a-2.17f&&x<a-1.96f)low=true;bool boost=false;foreach(float a in walls)if(a-x<1.5f&&a>x)boost=true;
int move=1;bool attack=false;
foreach(var g in (System.Array)G("foes")){
 if((int)g.GetType().GetField("hp").GetValue(g)<=0)continue;
 float d=(float)g.GetType().GetField("x").GetValue(g)-x;
 if(System.Math.Abs(d)<1.56f){move=0;attack=n%33==0;break;}if(d< -1.6f)move=-1;
}
if(l==0)foreach(float a in stations)if(x>a-1.62f&&x<a-.9f)attack=true;var chief=ty.GetProperty("Chief",flags).GetValue(r);float wind=(float)chief.GetType().GetField("wind").GetValue(chief);bool parry=wind>0&&wind<.13f;tick.Invoke(r,new object[]{1f/120,move,low,attack,parry,boost});
float m=(float)G("mantle");if(m>old&&(bool)G("high"))catches++;old=m;
if(n%6==0){
 foreach(string k in new[]{"verts","colors","normals","inds"})((System.Collections.IList)G(k)).Clear();S("renderFrame",samples+1);
 human.Invoke(r,new object[]{G("x"),G("y"),G("dir"),null});
 if(p>28)human.Invoke(r,new object[]{chief.GetType().GetField("x").GetValue(chief),chief.GetType().GetField("y").GetValue(chief),chief.GetType().GetField("dir").GetValue(chief),chief});
 foreach(var actor in (System.Collections.IList)G("cast"))if((int)actor.GetType().GetField("frame").GetValue(actor)==samples+1){
 var root=(UnityEngine.GameObject)actor.GetType().GetField("root").GetValue(actor);
 foreach(var j in root.GetComponentsInChildren<UnityEngine.Transform>())if(!float.IsFinite(j.position.x+j.position.y+j.position.z))throw new System.Exception("Invalid joint");
 }
 samples++;
}
if((bool)G("won")){trace.Append((n/120f).ToString("F2")+"s ");break;}
}
trace.AppendLine("lane"+lane+" mode"+mode+" win="+G("won")+" hp="+G("life")+" falls="+G("falls")+" path="+G("pathTaken")+" wall="+wall+" ride="+ridden+" bonus="+G("pathBonus"));
}}return trace.ToString()+samples+" motion samples";}finally{ty.GetMethod("ReleaseCast",flags).Invoke(r,null);}
}finally{UnityEngine.Object.DestroyImmediate(go);}
