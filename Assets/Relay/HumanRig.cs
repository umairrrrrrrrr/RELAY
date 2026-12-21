using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using P=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;
namespace Relay {
public partial class NightRun {
 // Positions captured at 120 Hz, in metres relative to the hip midpoint.
 // At each sample: height, two sets of [hip, knee, ankle, toe, shoulder,
 // elbow, wrist], neck and head. +X forward, +Y up, +Z anatomical left.
 sealed class Take {
  public readonly P[] points;
  readonly int last;
  public Take(BinaryReader reader){
   last=reader.ReadInt32()-1;
   points=new P[(last+1)*17];
   for(int i=0;i<points.Length;i++)points[i]=new P(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
  }
  public void Layer(P[] result,float t,float weight){
   if(weight<=0)return;
   float frame=Clamp01(t)*last;
   int index=Min(last-1,FloorToInt(frame)),offset=index*17;
   for(int i=0;i<17;i++){
    var a=points[offset+i];var b=points[offset+i+17];
    result[i]=P.LerpUnclamped(result[i],P.LerpUnclamped(a,b,frame-index),weight);
   }
  }
 }
 enum ActionTake { Relax, Run, Walk, Leap, Tuck, Box, Jab, Cross, FlyingKick, Step, BoxVault, PullUp, Duck, Extend }
 Take[] takes;
 static readonly string[] outfits={"Sports_Female_02","Security_Male_01","Military_Male_01","Female_Adult_12","Male_Adult_10","Male_Adult_18"};
 sealed class Link {
  public Transform joint;
  public Q rest;
  public P axis;
  public Link(Transform t,Transform end=null){
   joint=t;rest=t.rotation;
   if(end)axis=(end.position-t.position).normalized;
  }
  public void Rotate(Q delta){joint.rotation=delta*rest;}
  public Q Aim(Q basis,P direction){
   Q rot=Q.FromToRotation(basis*axis,direction)*basis;
   Rotate(rot);return rot;
  }
 }
 sealed class Limb {
  public Link upper,lower,tip;
  public float lengthA,lengthB;
  public Limb(Transform top,Transform bend,Transform end){
   upper=new Link(top,bend);lower=new Link(bend,end);tip=new Link(end);
   lengthA=P.Distance(top.position,bend.position);
   lengthB=P.Distance(bend.position,end.position);
  }
  P lastGoal,lastBend;
  // Bound changes in actor space. Camera motion and root translation
  // must not drag the supporting limb away from its contact.
  public void Solve(Q basis,P origin,P target,P pole,float scale,bool leg,float pitch,float dt){
   P local=Q.Inverse(basis)*(target-origin)/scale;
   if(dt>0)local=P.MoveTowards(lastGoal,local,(leg?11.6f:13.2f)*dt);
   lastGoal=local;
   target=origin+basis*local*scale;
   P start=upper.joint.position;
   P mid=Joint(start,ref target,lengthA*scale,lengthB*scale,pole);
   // Choose a continuous bend plane near full extension.
   P axis=(target-start).normalized;
   P offset=P.ProjectOnPlane(mid-start,axis);
   P prev=P.ProjectOnPlane(basis*lastBend,axis);
   if(dt>0&&prev.sqrMagnitude>.0001f&&offset.sqrMagnitude>.000001f){
    var smooth=P.RotateTowards(prev.normalized,offset.normalized,dt*24,0);
    mid+=smooth*offset.magnitude-offset;
    offset=smooth;
   }
   lastBend=Q.Inverse(basis)*offset.normalized;
   Q upperRot=upper.Aim(basis,mid-start);
   Q lowerRot=lower.Aim(upperRot,target-mid);
   if(leg)tip.Rotate(basis*Q.AngleAxis(-pitch*Rad2Deg,P.right));
   else tip.Aim(lowerRot,target-mid);
  }
 }
 sealed class Performer {
  public GameObject root;
  public int role;public bool player;
  public readonly P[] capture=new P[17],history=new P[17];
  public Guard owner;
  public bool wasPreview;
  public float spine;
  public Link hips,lowerBack,back,chest,neck,head;
  public float hipHeight;
  public readonly Limb[] arms=new Limb[2],legs=new Limb[2];
  public Material[] materials;
  public SkinnedMeshRenderer skin;
  public int frame;
  public float lastTime,yaw;
  public Performer(int kind,GameObject prefab,Shader shader){
   role=kind;root=UnityEngine.Object.Instantiate(prefab);
   root.name="Relay | "+outfits[kind];root.hideFlags=HideFlags.HideAndDontSave;
   root.transform.SetPositionAndRotation(P.zero,Q.identity);
   var joints=new Dictionary<string,Transform>();
   foreach(var j in root.GetComponentsInChildren<Transform>(true))joints[j.name]=j;
   Transform B(string name)=>joints["Bip01 "+name];
   hips=new Link(B("Pelvis"));lowerBack=new Link(B("Spine"));back=new Link(B("Spine1"));chest=new Link(B("Spine2"));neck=new Link(B("Neck"));head=new Link(B("Head"));
   hipHeight=hips.joint.position.y;
   for(int n=0;n<2;n++){
    var s=n==0?"L ":"R ";
    arms[n]=new Limb(B(s+"UpperArm"),B(s+"Forearm"),B(s+"Hand"));
    arms[n].tip.axis=(B(s+"Finger2").position-B(s+"Hand").position).normalized;
    legs[n]=new Limb(B(s+"Thigh"),B(s+"Calf"),B(s+"Foot"));
    // Curl the fingers around the grip in the source bind orientation.
    for(int f=1;f<=4;f++){
     var digit=B(s+"Finger"+f);var next=B(s+"Finger"+f+"1");
     var tip=B(s+"Finger"+f+"2");
     P axis=P.Cross(next.position-digit.position,new P(n==0?.7f:-.7f,-.58f,-.12f)).normalized;
     if(axis.sqrMagnitude>.1f){
      tip.rotation=Q.AngleAxis(52,axis)*tip.rotation;
      next.rotation=Q.AngleAxis(69,axis)*next.rotation;
      digit.rotation=Q.AngleAxis(48,axis)*digit.rotation;
     }
    }
   }
   var animator=root.GetComponent<Animator>();if(animator)animator.enabled=false;
   skin=root.GetComponentInChildren<SkinnedMeshRenderer>();skin.updateWhenOffscreen=true;
   skin.quality=SkinQuality.Bone4;skin.skinnedMotionVectors=false;
   materials=skin.sharedMaterials;
   for(int i=0;i<materials.Length;i++){
    string part=materials[i].name;
    var m=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
    string path="People/"+outfits[kind]+"/"+part+"_color";
    Texture tex=Resources.Load<Texture2D>(path);
    if(!tex)tex=Resources.Load<Texture2D>(path+"_acu");
    m.mainTexture=tex;
    var detail=Resources.Load<Texture2D>("Surface/"+part);
    if(detail)m.SetTexture("_Detail",detail);
    m.SetFloat("_HasDetail",detail?1:0);
    m.SetFloat("_Face",part.EndsWith("_head")?1:0);
    m.SetFloat("_Cut",part.Contains("opacity")?.45f:0);
    m.SetFloat("_Cloth",part=="f013_body"?1:0);
    materials[i]=m;
   }
   skin.sharedMaterials=materials;
  }
 }
 readonly List<Performer> cast=new();
 int renderFrame;
 Shader skinShader;
 GameObject[] prefabs;
 void LoadPerformers(){
  var data=Resources.Load<TextAsset>("relay-motion");
  skinShader=Resources.Load<Shader>("RunnerSkin");
  if(!data||!skinShader)return;
  prefabs=new GameObject[outfits.Length];
  for(int i=0;i<prefabs.Length;i++){
   prefabs[i]=Resources.Load<GameObject>("People/"+outfits[i]+"/"+outfits[i]);
   if(!prefabs[i])return;
  }
  using var br=new BinaryReader(new MemoryStream(data.bytes));
  takes=new Take[Enum.GetValues(typeof(ActionTake)).Length];for(int i=0;i<takes.Length;i++)takes[i]=new Take(br);
 }
 Performer Acquire(int role,bool player){
  Performer a=null;
  foreach(var candidate in cast)if(candidate.role==role&&candidate.player==player&&candidate.frame!=renderFrame){a=candidate;break;}
  if(a==null){a=new Performer(role,prefabs[role],skinShader);cast.Add(a);}
  a.player=player;a.frame=renderFrame;
  if(!a.root.activeSelf)a.root.SetActive(true);
  return a;
 }
 void ReleaseCast(){
  foreach(var a in cast){
   if(a.root)a.root.SetActive(false);
   Release(a.root);foreach(var m in a.materials)Release(m);
  }
  cast.Clear();takes=null;
 }
}
}
