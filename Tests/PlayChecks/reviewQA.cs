var go=new UnityEngine.GameObject("Relay course QA");go.SetActive(false);
try{
var r=go.AddComponent<Relay.NightRun>();var ty=r.GetType();var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
var fields=new System.Collections.Generic.Dictionary<string,System.Reflection.FieldInfo>();foreach(var f in ty.GetFields(flags))fields[f.Name]=f;
object G(string key)=>fields[key].GetValue(r);void S(string key,object v)=>fields[key].SetValue(r,v);
var tick=ty.GetMethod("Tick",flags);var trace=new System.Text.StringBuilder();

void Call(string k,params object[] a)=>ty.GetMethod(k,flags).Invoke(r,a);
void Check(bool b,string k){trace.AppendLine((b?"PASS ":"FAIL ")+k);}
object Prop(string k)=>ty.GetProperty(k,flags).GetValue(r);

void Step(int n=1,int move=0){for(int i=0;i<n;i++)Call("Tick",1f/120,move,false,false,false,false);}
void Reset(int level=0){S("level",level);Call("ResetRun");}
Reset();S("x",Prop("RailX"));S("y",Prop("RailY"));S("deck",1);S("railLast",Prop("RailX"));Step(120);
Check((int)G("deck")==1&&(float)G("land")==0&&((System.Collections.IList)G("sparks")).Count==0,"ride platform without repeated landings");
Reset();S("x",(float)Prop("Fork")+21);S("y",(float)Prop("BaseY")+4.48f);S("deck",2);Step(60);Check((float)G("land")==0,"sky deck resting pose");
Reset();S("runner",1);S("chargeMeter",100f);Call("Signature");var boss=Prop("Chief");var hp=boss.GetType().GetField("hp");int before=(int)hp.GetValue(boss);Call("Strike",boss,1,1);Check(before-(int)hp.GetValue(boss)>1,"Vale damage without buying Overdrive");
Reset();S("x",21.99f);S("y",-1f);S("v",5f);S("vy",-1f);S("ground",false);S("dir",-1);Step();Check(!(bool)G("hanging")||System.Math.Abs((float)G("toX")-22)<2,"no wrong-edge teleport");
Reset();S("x",32f);S("v",7.6f);Step(13,1);S("buffer",.16f);Step(52,1);Check(System.Math.Abs((float)G("x")-34f)<.65f&&(float)G("y")>1.3f,"vault redirect targets crate");
Reset();S("x",6f);S("ground",false);S("y",1.4f);S("vy",-1f);S("grace",0f);((int[])G("tiers"))[2]=1;Call("Power",2);Check((bool)G("stepped"),"air step used");S("x",21.98f);S("y",-1f);S("vy",-1f);S("v",5f);Step(1,1);Step(30);S("buffer",.16f);Step(1,-1);Check(!(bool)G("stepped"),"wall kick recharges air step");
Reset(3);boss=Prop("Chief");var bt=boss.GetType();float pos=(float)bt.GetField("x").GetValue(boss);S("x",pos-1);S("y",Prop("BaseY"));S("parry",.17f);S("lockX",pos-4);bt.GetField("wind").SetValue(boss,.001f);Call("Duel",boss,.01f);Check((int)G("counters")==0,"no perfect counter for missed spikes");
Reset();S("level",0);S("x",8.5f);S("life",1);S("death",.01f);S("stage",1);S("parry",.2f);Step(4);Check((int)G("life")==5&&(float)G("parry")==0&&!((bool)G("hanging")),"clean checkpoint respawn");
Reset();S("x",27.5f);S("v",7.6f);S("slide",.55f);S("slideHit",false);S("life",1);S("safe",0f);S("death",0f);var foe=((System.Array)G("foes")).GetValue(0);S("x",29.5f);S("y",.5f);S("slide",0f);S("hit",.18f);S("combo",1);S("dir",1);bt.GetField("wind").SetValue(foe,.002f);before=(int)hp.GetValue(foe);Step();Check((int)G("life")==0&&before==(int)hp.GetValue(foe),"no attack after fatal hit");

Reset();S("practice",true);S("page",System.Enum.ToObject(fields["page"].FieldType,2));S("furthest",51.7f);S("practiceMeters",200);S("attackBuffer",.14f);S("queuedSlide",true);S("buffer",.11f);Call("PauseRun");Call("SaveDistance");
Check((bool)G("paused")&&!(bool)G("queuedSlide")&&(float)G("attackBuffer")==0&&(float)G("buffer")==0&&(int)G("recordPractice")==251,"pause input and distance");
Reset();S("runner",1);S("chargeMeter",100f);((int[])G("mastery"))[1]=480;((int[])G("tiers"))[1]=1;((int[])G("tiers"))[3]=1;Call("Signature");float original=(float)G("drive");Call("Power",1);Call("Power",3);Check((float)G("drive")>=original&&(float)G("barrier")>=original,"no shorter power overwrites");
Reset();S("x",35.98f);S("v",-6f);S("y",.5f);S("dir",-1);Step(13,-1);S("buffer",.16f);float peak=0;for(int n=0;n<50;n++){float ox=(float)G("x");Step(1,-1);peak=System.Math.Max(peak,System.Math.Abs((float)G("x")-ox));}Check(peak<.14f&&System.Math.Abs((float)G("x")-34)<.65f,"continuous reverse vault redirect");
if(trace.ToString().Contains("FAIL"))throw new System.Exception(trace.ToString());return trace.ToString();
}finally{UnityEngine.Object.DestroyImmediate(go);}
