using System.Collections.Generic;
using UnityEngine;

// Finite, interruptible critique scenes run inside the same playable room.
// The player keeps movement, interaction and normal enemy detection throughout.
[DefaultExecutionOrder(-30)]
public sealed class DesignClassroom:MonoBehaviour {
 public enum Beat { Waiting, WalkingIn, Critique, WalkingBack }
 public Beat State {get;private set;}
 public bool HoldsProfessor=>State==Beat.WalkingIn||State==Beat.Critique;
 public int CritiquesCompleted {get;private set;}public int Impacts {get;private set;}
 public IReadOnlyList<DesignStudent> Students=>students;
 public float BeatTime=>timer;
 readonly List<DesignStudent> students=new List<DesignStudent>();readonly List<Object> owned=new List<Object>();
 readonly int[] heardFootfalls=new int[3];
 readonly Vector3[] homes={new Vector3(4.4f,0,-7.8f),new Vector3(6.55f,0,-7.8f),new Vector3(-7.8f,0,-9.5f)};
 DesignPrototype g;int current,node,hitCount;float timer,nextAt=26;bool paused;Vector3[] route;AudioSource impact,foley;GameObject stains;ParticleSystem spray;
 public void Initialize(DesignPrototype game){g=game;
  for(int i=0;i<3;i++){var o=new GameObject("Classmate "+(i+1));o.transform.SetParent(transform,false);o.transform.position=homes[i];var student=o.AddComponent<DesignStudent>();student.Build(i);students.Add(student);}
  impact=new GameObject("Critique / injury and desk impact").AddComponent<AudioSource>();impact.transform.SetParent(transform);impact.playOnAwake=false;impact.clip=Resources.Load<AudioClip>("DesignAudio/CritiqueImpact");impact.spatialBlend=1;impact.minDistance=3;impact.maxDistance=22;impact.rolloffMode=AudioRolloffMode.Logarithmic;impact.volume=.62f;impact.dopplerLevel=0;
  foley=new GameObject("Classmates / paper and footsteps").AddComponent<AudioSource>();foley.transform.SetParent(transform);foley.playOnAwake=false;foley.spatialBlend=1;foley.minDistance=1.5f;foley.maxDistance=13;foley.volume=.2f;foley.dopplerLevel=0;
  stains=new GameObject("Critique / fresh desk blood");stains.transform.SetParent(transform,false);
  var material=new Material(Resources.Load<Shader>("BloodDecal"));material.SetFloat("_Seed",13);material.SetFloat("_Stretch",1.4f);owned.Add(material);
  for(int i=0;i<3;i++){var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name="Critique / impact stain";q.transform.SetParent(stains.transform,false);q.transform.position=new Vector3(-1+i*.12f,1.218f,6.99f+i*.12f);q.transform.rotation=Quaternion.Euler(90,0,i*27);q.transform.localScale=new Vector3(.5f+i*.12f,.42f,1);q.GetComponent<Renderer>().sharedMaterial=material;Destroy(q.GetComponent<Collider>());}stains.SetActive(false);
  var particles=new GameObject("Critique / blood spray");particles.transform.SetParent(transform);spray=particles.AddComponent<ParticleSystem>();spray.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=spray.main;main.playOnAwake=false;main.loop=false;main.maxParticles=48;main.startLifetime=.33f;main.startSpeed=0;main.startSize=new ParticleSystem.MinMaxCurve(.012f,.035f);main.startColor=new Color(.36f,.014f,.008f,1);main.gravityModifier=.9f;main.simulationSpace=ParticleSystemSimulationSpace.World;var em=spray.emission;em.enabled=false;var shape=spray.shape;shape.enabled=false;
  var bloodParticle=new Material(Resources.Load<Shader>("DesignDust"));owned.Add(bloodParticle);particles.GetComponent<ParticleSystemRenderer>().sharedMaterial=bloodParticle;
 }
 public bool StartNextCritique(){
  if(CritiquesCompleted>=3||State!=Beat.Waiting||g.teacher.mode!=DesignSpider.Mode.OfficeWork||g.phase!=DesignPrototype.Phase.Playing)return false;
  current=CritiquesCompleted;timer=0;node=0;hitCount=0;State=Beat.WalkingIn;students[current].Carrying=true;
  route=current==2?new[]{new Vector3(-4.2f,0,-9.5f),new Vector3(-4.2f,0,-6),new Vector3(-4.3f,0,-2),new Vector3(-4.8f,0,1.4f),new Vector3(-6,0,2.2f),new Vector3(-6,0,4.4f),new Vector3(-1,0,5.3f),new Vector3(-1,0,6.5f)}:new[]{new Vector3(8,0,-8.2f),new Vector3(8,0,1.4f),new Vector3(6,0,1.4f),new Vector3(6,0,4.4f),new Vector3(-1,0,5.3f),new Vector3(-1,0,6.5f)};
  foley.transform.position=g.teacher.head.position;foley.PlayOneShot(Resources.Load<AudioClip>("DesignAudio/Bell"),.6f);
  // The desk-side chair is nudged once as this student leaves for critique.
  g.soundscape.PlayAction("Chair",students[current].transform.position+Vector3.up*.35f,.28f);return true;
 }
 bool Walk(DesignStudent student,float dt){
  if(node>=route.Length){student.Walking=false;return true;}
  Vector3 target=route[node],delta=target-student.transform.position;
  if(delta.magnitude<.08f){node++;return false;}
  Vector3 next=Vector3.MoveTowards(student.transform.position,target,(student.Injured?DesignStudent.InjuredSpeed:DesignStudent.WalkSpeed)*dt);
  Vector3 player=g.player.transform.position;player.y=0;Vector3 flat=next;flat.y=0;
  if(Vector3.Distance(flat,player)<.65f){student.Walking=false;student.LookTarget=g.eye.transform.position;return false;}
  student.Walking=true;student.transform.position=next;student.transform.rotation=Quaternion.Slerp(student.transform.rotation,Quaternion.LookRotation(delta),dt*5);student.LookTarget=Vector3.zero;
  return false;
 }
 void Hit(){
  Impacts++;hitCount++;var student=students[current];student.Hurt();stains.SetActive(true);impact.transform.position=student.Head.position;impact.pitch=hitCount==1?.96f:.88f;impact.Play();
  if(hitCount==1)g.soundscape.PlayAction("Page",student.Head.position,.28f);
  for(int i=0;i<20;i++){float a=i*2.399963f;var e=new ParticleSystem.EmitParams{position=student.Head.position,velocity=new Vector3(Mathf.Cos(a)*1.1f,.6f+(i%3)*.25f,Mathf.Sin(a)*1.1f)};spray.Emit(e,1);}spray.Play();
 }
 void Return(bool completed){
  int backFrom=Mathf.Min(node-1,route.Length-2);if(completed)CritiquesCompleted++;State=Beat.WalkingBack;timer=0;node=0;var points=new List<Vector3>();for(int i=backFrom;i>=0;i--)points.Add(route[i]);points.Add(homes[current]);route=points.ToArray();
  g.teacher.CritiqueFocus=null;g.teacher.CritiqueStrike=g.teacher.CritiqueGrip=0;students[current].PoseShock=0;students[current].Anticipation=students[current].DeskBrace=0;nextAt=g.elapsed+44;
 }
 public void Tick(float dt){
  if(g.phase!=DesignPrototype.Phase.Playing)return;
  if(State==Beat.Waiting){
   if(g.elapsed>=nextAt&&(g.tasks.Inspected||g.elapsed>50)&&!g.teacher.OfficeScanning)StartNextCritique();
  }else{
   timer+=dt;var student=students[current];
   if(State==Beat.WalkingIn){
    if(g.teacher.mode!=DesignSpider.Mode.OfficeWork&&g.teacher.mode!=DesignSpider.Mode.OfficeListen||timer>50){Return(false);}
    else if(Walk(student,dt)){State=Beat.Critique;timer=0;g.teacher.CritiqueFocus=student.Head;student.transform.rotation=Quaternion.identity;}
   }else if(State==Beat.Critique){
    if(g.teacher.mode!=DesignSpider.Mode.OfficeWork&&g.teacher.mode!=DesignSpider.Mode.OfficeListen){Return(hitCount>0);}
    else{
     g.teacher.CritiqueFocus=student.Head;student.LookTarget=g.teacher.head.position;
     // Readable anticipation -> committed strike -> brief compression -> slow
     // recovery. The second hit arrives after an uneasy pause, not a loop.
     float strike=timer<3?0:timer<3.2f?Mathf.SmoothStep(0,1,(timer-3)/.2f):timer<3.38f?1:timer<4.75f?Mathf.Lerp(1,.13f,Mathf.SmoothStep(0,1,(timer-3.38f)/1.37f)):timer<5.7f?.13f:timer<5.9f?Mathf.Lerp(.13f,1,Mathf.SmoothStep(0,1,(timer-5.7f)/.2f)):timer<6.18f?1:Mathf.Lerp(1,.20f,Mathf.SmoothStep(0,1,(timer-6.18f)/2.0f));
     student.Anticipation=timer<3?Mathf.SmoothStep(0,1,(timer-1.5f)/1.5f):timer>4.75f&&timer<5.9f?.65f:0;
     student.DeskBrace=timer>3.15f&&timer<8.5f?1:0;
     student.PoseShock=timer>8.5f?Mathf.Lerp(.20f,0,(timer-8.5f)/2):strike;g.teacher.CritiqueStrike=Mathf.Clamp01(strike);
     g.teacher.CritiqueGrip=timer<2.6f?Mathf.SmoothStep(0,1,(timer-1.6f)):timer<7.9f?1:1-Mathf.SmoothStep(0,1,(timer-7.9f)/1.1f);
     if(timer>=3.2f&&hitCount==0)Hit();if(timer>=5.9f&&hitCount==1)Hit();
     if(timer>10.8f)Return(true);
    }
   }else if(State==Beat.WalkingBack){if(Walk(student,dt)||timer>58){student.Carrying=false;student.Walking=false;student.transform.rotation=Quaternion.identity;State=Beat.Waiting;}}
  }
  for(int i=0;i<students.Count;i++){
   var student=students[i];if(i!=current||State==Beat.Waiting){student.Walking=false;student.DeskBrace=0;student.Anticipation=State==Beat.Critique?.25f:0;
    // Shared glances and withdrawal are interactions, with no dialogue pop-ups.
    float phase=Mathf.Repeat(g.elapsed,19);student.PoseShock=0;
    if(g.teacher.IsThreat)student.LookTarget=g.teacher.head.position;
    else if(State==Beat.Critique){
     float sinceHit=timer-(hitCount>1?5.9f:3.2f)-i*.13f;
     student.PoseShock=hitCount>0&&sinceHit>0?.24f*Mathf.Exp(-sinceHit*2.1f):0;
     student.LookTarget=hitCount>0&&sinceHit>.4f?students[current].Head.position:g.teacher.head.position;
    }else if(State==Beat.WalkingBack&&students[current].Injured)student.LookTarget=students[current].Head.position;
    else {
     // One glances first, the neighbor returns the look, then both avoid eye contact.
     bool exchanged=i<2&&phase>11+i*.65f&&phase<14.4f+i*.4f;
     student.LookTarget=exchanged?students[1-i].Head.position:Vector3.zero;
    }
   }student.Pose(dt);
   if(student.FootstepCount!=heardFootfalls[i]){heardFootfalls[i]=student.FootstepCount;if(student.Walking){foley.transform.position=student.LastFootstepPosition;foley.pitch=student.Injured?.98f:1;foley.PlayOneShot(Resources.Load<AudioClip>("DesignAudio/Step"+(1+student.FootstepCount%4)),student.Injured?.35f:.45f);}}
  }
 }
 void Update(){
  if(g.phase==DesignPrototype.Phase.Paused){if(!paused){impact.Pause();foley.Pause();spray.Pause();paused=true;}return;}
  if(g.phase!=DesignPrototype.Phase.Playing){impact.Stop();foley.Stop();spray.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);g.teacher.CritiqueFocus=null;g.teacher.CritiqueGrip=g.teacher.CritiqueStrike=0;return;}
  if(paused){impact.UnPause();foley.UnPause();spray.Play();paused=false;}Tick(Time.deltaTime);
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
}
