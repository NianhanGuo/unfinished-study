using UnityEngine;

// Alternating support and swing: a planted shoe stays at a world-space contact.
// The injured left leg has a shorter, lower swing and a longer recovery.
public sealed class StudentGait {
 readonly Vector3[] planted=new Vector3[2],from=new Vector3[2],goal=new Vector3[2];readonly Quaternion[] yaw=new Quaternion[2],goalYaw=new Quaternion[2];
 readonly float[] progress={1,1},duration=new float[2];Transform model;int nextFoot;float phase,pain;bool initialized;
 public int Footfalls{get;private set;}public Vector3 LastFootfall{get;private set;}
 public float Phase=>phase;public float PainPulse=>pain;public Vector3 Contact(int i)=>planted[i];public bool Planted(int i)=>progress[i]>=1;
 public Quaternion Rotation(int i){float roll=progress[i]<1?Mathf.Sin(progress[i]*Mathf.PI)*-6:0;return yaw[i]*Quaternion.Euler(roll,i==0?3:-3,0);}
 public void Initialize(Transform visual){model=visual;Reset();}
 Vector3 Home(int i)=>model.TransformPoint(new Vector3(i==0?.19f:-.19f,.075f,.02f));
 void Reset(){for(int i=0;i<2;i++){planted[i]=Home(i);progress[i]=1;yaw[i]=model.rotation;}initialized=true;}
 public void Step(float dt,bool walking,bool injured,Vector3 movement){
  if(!initialized||movement.magnitude>.8f){Reset();return;}
  float speed=dt>.0001f?movement.magnitude/dt:0;phase+=movement.magnitude*(injured?7.5f:7.9f);pain=Mathf.MoveTowards(pain,0,dt*2.8f);int moving=0;
  for(int i=0;i<2;i++)if(progress[i]<1){
   progress[i]=Mathf.Min(1,progress[i]+dt/duration[i]);float t=progress[i];float horizontal=t*t*(3-2*t);
   float height=injured&&i==1?.014f:injured?.044f:.055f;
   planted[i]=Vector3.Lerp(from[i],goal[i],horizontal)+Vector3.up*Mathf.Sin(t*Mathf.PI)*height;
   yaw[i]=Quaternion.Slerp(yaw[i],goalYaw[i],Mathf.Min(1,dt*14));
   if(t>=1){Footfalls++;LastFootfall=planted[i];if(injured&&i==1)pain=1;}else moving++;
  }
  if(moving>0)return;
  int which=nextFoot;Vector3 home=Home(which);float trailing=Vector3.Dot(home-planted[which],model.forward);float turn=Quaternion.Angle(yaw[which],model.rotation);
  bool needsStep=walking?(trailing>(injured&&which==1?.055f:.04f)||Vector3.Distance(home,planted[which])>.30f):Vector3.Distance(home,planted[which])>.11f||turn>35;
  if(!needsStep){which=1-which;home=Home(which);trailing=Vector3.Dot(home-planted[which],model.forward);turn=Quaternion.Angle(yaw[which],model.rotation);needsStep=walking?trailing>.29f:Vector3.Distance(home,planted[which])>.16f||turn>40;}
  if(!needsStep)return;
  duration[which]=injured?(which==1?.28f:.23f):.23f;if(!walking)duration[which]=.24f;
  Vector3 direction=movement.sqrMagnitude>.000001f?movement.normalized:model.forward;
  float lead=Mathf.Clamp(speed*duration[which],.16f,injured?.32f:.40f);
  from[which]=planted[which];goal[which]=home+(walking?direction*lead:Vector3.zero);goalYaw[which]=model.rotation;
  progress[which]=0;nextFoot=1-which;
 }
}
