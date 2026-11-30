using System.Collections.Generic;
using UnityEngine;

// Authored continuous meshes, four-weight skinning and an anatomical hand rig.
// Movement remains driven by the existing classroom routes, never by a cutscene.
public sealed class DesignStudent:MonoBehaviour {
 readonly Dictionary<string,Transform> bones=new Dictionary<string,Transform>();
 readonly Dictionary<string,Vector3> rest=new Dictionary<string,Vector3>();
 readonly List<Object> owned=new List<Object>();
 Transform model,board,headBone;SkinnedMeshRenderer skin;MaterialPropertyBlock surface;
 readonly StudentGait locomotion=new StudentGait();
 public int FootstepCount=>locomotion.Footfalls;public Vector3 LastFootstepPosition=>locomotion.LastFootfall;
 public Vector3 FootContact(int i)=>locomotion.Contact(i);public bool FootPlanted(int i)=>locomotion.Planted(i);
 Vector3 lastPosition;float gait,clock,walkBlend,injuryBlend,blinkAt,blinkTime=-1,glanceAt;Vector2 gaze,desiredGaze;
 public Transform Head {get;private set;}
 public bool Injured {get;private set;}
 public float PoseShock {get;set;}
 public bool Carrying {get;set;}
 public bool Walking {get;set;}
 public Vector3 LookTarget {get;set;}
 public int Index {get;private set;}
 public float Recoil {get;private set;}
 public float Anticipation {get;set;}public float DeskBrace {get;set;}
 public bool DroppedModel {get;private set;}public bool ModelSettled {get;private set;}
 public float WoundSeverity {get;private set;}float woundVisible;Vector3 modelVelocity;float modelSpin;
 readonly List<SkinnedMeshRenderer> bodyRenderers=new List<SkinnedMeshRenderer>();
 public bool HasAuthoredArt=>skin&&bones.Count>=47;
 public int TriangleCount {get;private set;}
 public float BlinkWeight=>skin?skin.GetBlendShapeWeight(0):0;
 public float BodyScale {get;private set;} public float RestFootHeight=>.075f*BodyScale;
 public const float WalkSpeed=1.35f,InjuredSpeed=.95f;
 public void Build(int index){
  Index=Mathf.Clamp(index,0,2);var prefab=Resources.Load<GameObject>("Classmates/Student"+Index);
  if(!prefab){Debug.LogError("Classmate artwork has not been imported.",this);enabled=false;return;}
  model=Instantiate(prefab,transform,false).transform;
  BodyScale=new[]{1.09f,1.125f,1.07f}[Index];model.localScale=Vector3.one*BodyScale;
  foreach(var t in model.GetComponentsInChildren<Transform>())if(t!=model&&!t.GetComponent<Renderer>()){bones[t.name]=t;rest[t.name]=t.localPosition;}
  headBone=bones["Head"];Head=new GameObject("Student / face focus").transform;Head.SetParent(headBone,false);Head.localPosition=new Vector3(0,.06f,.065f);
  foreach(var r in model.GetComponentsInChildren<SkinnedMeshRenderer>()){bodyRenderers.Add(r);TriangleCount+=r.sharedMesh.triangles.Length/3;if(r.sharedMesh.blendShapeCount>0)skin=r;}
  surface=new MaterialPropertyBlock();skin.GetPropertyBlock(surface);
  // Local materials are shared; injury varies through a property block per portrait.
  surface.SetFloat("_Wound",0);skin.SetPropertyBlock(surface);
  board=new GameObject("Student / unfinished architecture model").transform;board.SetParent(model,false);
  Shape("Chipboard base",board,Vector3.zero,new Vector3(.43f,.018f,.29f),"Workshop/Paper");
  for(int i=0;i<3;i++)Shape("Folded study rib",board,new Vector3(-.12f+i*.12f,.066f,0),new Vector3(.012f,.12f,.19f),"Workshop/Paper");
  var collider=gameObject.AddComponent<CapsuleCollider>();collider.center=Vector3.up*.85f*BodyScale;collider.height=1.7f*BodyScale;collider.radius=.23f*BodyScale;
  lastPosition=transform.position;locomotion.Initialize(model);blinkAt=2.3f+Index*1.17f;clock=Index*.91f;Pose(0);
 }
 void Shape(string name,Transform parent,Vector3 position,Vector3 size,string material){var o=DesignPrototype.Shape(name,parent,PrimitiveType.Cube,position,size,Resources.Load<Material>(material));}
 public void Hurt(){Injured=true;Recoil=1;blinkTime=0;WoundSeverity=Mathf.Min(1,WoundSeverity+.65f);
  if(Carrying&&!DroppedModel){DroppedModel=true;board.SetParent(transform.parent,true);board.position+=Vector3.up*.06f;modelVelocity=transform.right*.6f+transform.forward*.9f+Vector3.up*.4f;modelSpin=0;}
 }
 void FallingModel(float dt){
  if(!DroppedModel||ModelSettled)return;
  modelVelocity+=Vector3.down*9.8f*dt;Vector3 step=modelVelocity*dt;
  if(step.sqrMagnitude>.000001f&&Physics.SphereCast(board.position,.035f,step.normalized,out var hit,step.magnitude,DesignPrototype.SolidMask)){
   board.position=hit.point+hit.normal*.025f;board.rotation=Quaternion.Euler(0,transform.eulerAngles.y+19,0);ModelSettled=true;
   for(int i=1;i<board.childCount;i++){var rib=board.GetChild(i);rib.localRotation=Quaternion.Euler(0,0,i%2==0?62:-34);rib.localPosition+=new Vector3((i-2)*.025f,-.025f,.018f*i);}
  }else{board.position+=step;modelSpin+=dt*185;board.rotation=transform.rotation*Quaternion.Euler(modelSpin*.35f,modelSpin,modelSpin*.24f);}
  if(board.position.y<.035f){board.position=new Vector3(board.position.x,.035f,board.position.z);board.rotation=Quaternion.Euler(0,transform.eulerAngles.y+19,0);ModelSettled=true;}
 }
 void Rotate(string name,Vector3 euler){bones[name].localRotation=Quaternion.Euler(euler);}
 Vector3 Point(Vector3 local)=>model.TransformPoint(local);
 // Two-bone inverse kinematics keeps hands on the model and shoes on the floor.
 void Limb(string upper,string lower,string end,Vector3 target,Vector3 pole){
  var a=bones[upper];var b=bones[lower];Vector3 origin=a.position,delta=target-origin;float l1=model.TransformVector(rest[lower]).magnitude,l2=model.TransformVector(rest[end]).magnitude;
  float distance=Mathf.Clamp(delta.magnitude,.03f,l1+l2-.001f);Vector3 dir=delta.normalized;
  Vector3 bend=Vector3.ProjectOnPlane(pole-origin,dir).normalized;if(bend.sqrMagnitude<.001f)bend=model.forward;
  float along=(l1*l1-l2*l2+distance*distance)/(2*distance);float outwards=Mathf.Sqrt(Mathf.Max(.00001f,l1*l1-along*along));Vector3 knee=origin+dir*along+bend*outwards;
  a.rotation=model.rotation*Quaternion.FromToRotation(rest[lower],model.InverseTransformDirection(knee-origin));b.rotation=model.rotation*Quaternion.FromToRotation(rest[end],model.InverseTransformDirection(target-b.position));
 }
 void Fingers(string s,float curl){
  for(int finger=1;finger<=5;finger++)for(int j=1;j<=3;j++){
   string n="Finger"+finger+j+s;var t=bones[n];
   // Flexion around the palm's lateral axis, mirrored on the two hands.
   float angle=curl*(j==1?25:j==2?43:30)*(finger==1?.55f:1);
   Vector3 axis=s=="L"?new Vector3(-.55f,.1f,-.82f):new Vector3(.55f,.1f,-.82f);
   t.localRotation=Quaternion.AngleAxis(angle,axis);
  }
 }
 public void Pose(float dt){
  if(!model)return;
  clock+=dt;Vector3 movement=transform.position-lastPosition;lastPosition=transform.position;locomotion.Step(dt,Walking,Injured,movement);
  FallingModel(dt);woundVisible=Mathf.MoveTowards(woundVisible,WoundSeverity,dt*.9f);surface.SetFloat("_Wound",woundVisible);foreach(var r in bodyRenderers)r.SetPropertyBlock(surface);
  walkBlend=Mathf.MoveTowards(walkBlend,Walking?1:0,dt*7);injuryBlend=Mathf.MoveTowards(injuryBlend,Injured?1:0,dt*1.7f);Recoil=Mathf.MoveTowards(Recoil,0,dt*3.2f);
  // Gait advances with travelled distance; a blocked student no longer walks on the spot.
  gait=locomotion.Phase;
  float shock=Mathf.Clamp01(PoseShock),anticipation=Mathf.Clamp01(Anticipation),brace=Mathf.Clamp01(DeskBrace),hunch=shock*43+injuryBlend*(11+locomotion.PainPulse*3)+anticipation*6,breath=Mathf.Sin(clock*1.8f+Index)*.45f;
  foreach(var kv in bones){kv.Value.localPosition=rest[kv.Key];kv.Value.localRotation=Quaternion.identity;}
  bones["Root"].localPosition=rest["Root"]+new Vector3(injuryBlend*.018f+Mathf.Sin(gait)*walkBlend*.009f,-(.045f+injuryBlend*.03f)*walkBlend-shock*.05f-Mathf.Abs(Mathf.Sin(gait))*.008f*walkBlend-injuryBlend*locomotion.PainPulse*.017f,shock*.03f);
  Rotate("Spine",new Vector3(hunch*.58f+breath,Mathf.Sin(gait)*walkBlend*2,-injuryBlend*4));
  Rotate("Chest",new Vector3(hunch*.42f+2,Recoil*-5,Mathf.Sin(clock*.7f+Index)*.65f+Recoil*4+anticipation*2));
  Rotate("Neck",new Vector3(shock*16+injuryBlend*8,0,-injuryBlend*7));
  // Independent, delayed eye-contact rhythm, interrupted immediately by impact.
  if(clock>=glanceAt){
   Vector3 target=LookTarget==Vector3.zero?Head.position+transform.forward*4-transform.up*.35f:LookTarget;
   Vector3 d=transform.InverseTransformDirection(target-Head.position).normalized;desiredGaze=new Vector2(Mathf.Clamp(-Mathf.Asin(d.y)*Mathf.Rad2Deg,-18,28),Mathf.Clamp(Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,-57,57));glanceAt=clock+.13f+Index*.06f;
  }
  gaze=Vector2.Lerp(gaze,desiredGaze,1-Mathf.Exp(-dt*(shock>.2f?14:3.2f)));
  Rotate("Head",new Vector3(gaze.x*(1-shock)+shock*12,gaze.y*(1-shock*.8f),-injuryBlend*5));
  for(int i=0;i<2;i++){
   string s=i==0?"L":"R";float sign=i==0?1:-1;
   Limb("Thigh"+s,"Shin"+s,"Foot"+s,locomotion.Contact(i),Point(new Vector3(sign*.16f,.45f,.35f)));
   bones["Foot"+s].rotation=locomotion.Rotation(i);
  }
  if(!DroppedModel){board.localPosition=new Vector3(0,1.03f+anticipation*.06f-shock*.15f,.35f+anticipation*.025f+shock*.04f);board.localRotation=Quaternion.Euler(shock*16+anticipation*3,0,-shock*9);board.gameObject.SetActive(Carrying&&!Injured);}
  for(int i=0;i<2;i++){
   string s=i==0?"L":"R";float sign=i==0?1:-1;
   Vector3 hand,pole=new Vector3(sign*.33f,1.05f,.02f);
   if(brace>.05f&&Injured){hand=model.InverseTransformPoint(new Vector3(transform.position.x+sign*.24f,1.245f,6.94f));pole=new Vector3(sign*.36f,1.1f,.35f);}
   else if(shock>.15f){hand=new Vector3(sign*.23f,1.24f,.53f);pole=new Vector3(sign*.35f,1.05f,.25f);}
   else if(Carrying&&!Injured)hand=new Vector3(sign*.19f,1.04f-shock*.15f,.31f+shock*.04f);
   else if(Injured&&i==1){
    // Follow the lowered cheek, not a fixed standing-height target. The elbow
    // stays below the shoulder as the student curls around the injury.
    hand=model.InverseTransformPoint(Head.position)+new Vector3(-.075f,-.145f,.105f);
    pole=new Vector3(-.22f,1.02f,.24f);
   }
   else hand=new Vector3(sign*.25f,.79f-shock*.04f,.025f-sign*Mathf.Cos(gait)*walkBlend*.12f+shock*.14f);
   Limb("UpperArm"+s,"Forearm"+s,"Hand"+s,Point(hand),Point(pole));
   // The palm rests under the chipboard; fingers hook around its edge.
   if(brace>.05f&&Injured)bones["Hand"+s].rotation=model.rotation*Quaternion.Euler(90,sign*12,0);
   else if(shock>.15f)bones["Hand"+s].rotation=model.rotation*Quaternion.FromToRotation(rest["Finger31"+s],Vector3.forward);
   else if(Injured&&i==1){
    Vector3 fingers=rest["Finger31"+s].normalized;
    Vector3 palm=Vector3.Cross(fingers,rest["Finger51"+s]-rest["Finger21"+s]).normalized;
    bones["Hand"+s].rotation=model.rotation*Quaternion.LookRotation(new Vector3(.05f,.97f,-.1f),new Vector3(.4f,-.1f,-1))
     *Quaternion.Inverse(Quaternion.LookRotation(fingers,palm));
   }
   else if(Carrying&&!Injured)bones["Hand"+s].rotation=model.rotation*Quaternion.Euler(0,sign*-55,sign*48);
   Fingers(s,shock>.15f?.12f:Carrying&&!Injured?.65f:Injured&&i==1?.34f:.28f);
  }
  if(clock>=blinkAt&&blinkTime<0){blinkTime=0;blinkAt=clock+3.7f+Mathf.Repeat(Index*1.71f+clock*.31f,3.2f);}
  float blink=0;if(blinkTime>=0){blinkTime+=dt;blink=Mathf.Sin(Mathf.Clamp01(blinkTime/.18f)*Mathf.PI)*100;if(blinkTime>=.18f)blinkTime=-1;}
  skin.SetBlendShapeWeight(0,Mathf.Max(blink,shock*85+anticipation*15));
  int pain=skin.sharedMesh.GetBlendShapeIndex("Pain");if(pain>=0)skin.SetBlendShapeWeight(pain,Mathf.Clamp01(shock*.85f+Recoil*.3f+injuryBlend*.22f)*100);
  int dread=skin.sharedMesh.GetBlendShapeIndex("Tension");if(dread>=0)skin.SetBlendShapeWeight(dread,anticipation*100);
 }
 void OnDestroy(){if(DroppedModel&&board)Destroy(board.gameObject);foreach(var o in owned)if(o)Destroy(o);}
}
