using System.Collections.Generic;
using UnityEngine;
public class DesignSpider:MonoBehaviour {
 public enum Mode { OfficeWork, OfficeListen, LeavingOffice, ReturningOffice, Patrol, Warning, Chase, Search, Probe, Recover }
 public Mode mode;public Transform head;public Vector3 lastSeen;
 public bool IsThreat=>mode==Mode.Chase||mode==Mode.Search||mode==Mode.Probe;
 public string Status=>mode==Mode.Probe?"MOVE. HE'S LOOKING UNDER.":mode==Mode.Search?"HE'S SEARCHING.":"HE SAW YOU — BREAK SIGHT.";
 DesignPrototype g;ProfessorNeck neck;Transform bodyArt;ProfessorTie tieArt;ProfessorLimbs limbArt;bool probingTable;
 Vector3 lastArtPosition,artVelocity;Quaternion lastArtRotation;float gaitDistance,instantSpeed;int gaitGroup;bool artInitialized;
 readonly float[] rootWidths={.55f,.73f,.76f,.59f},rootDepths={-.87f,-.34f,.22f,.68f};
 readonly float[] stepDurations=new float[8];readonly Quaternion[] footRotations=new Quaternion[8],footGoalRotations=new Quaternion[8];
 public int FootfallCount{get;private set;}public Vector3 LastFootfallPosition{get;private set;}
 public Transform BodyArt=>bodyArt;public int PlantedFeet{get{int count=0;for(int i=0;i<8;i++)if(footPhase[i]>=1)count++;return count;}}
 public Vector3 FootContact(int i)=>feet[Mathf.Clamp(i,0,7)];public bool FootPlanted(int i)=>footPhase[Mathf.Clamp(i,0,7)]>=1;
 List<Vector3> path;int node,patrol,patrolStops;float timer,lost,repath,clock,retreatClock,pauseAtPoint,gradingRemaining;bool visible,shortRecovery;
 public Transform CritiqueFocus;public float CritiqueStrike,CritiqueGrip;
 public bool OfficeScanning=>g.phase==DesignPrototype.Phase.Playing&&mode==Mode.OfficeWork&&!CritiqueFocus&&Mathf.Repeat(clock,11)>7.5f;
 public bool DismissalHome=>g.phase==DesignPrototype.Phase.Complete&&Horizontal(transform.position,DesignPrototype.OfficeBody)<.4f;
 public bool IsGrading=>mode==Mode.OfficeWork&&!OfficeScanning&&!CritiqueFocus;
 public const float ProbeDuration=StudyTuning.ProbeWindup+StudyTuning.ProbeStrike+StudyTuning.ProbeHold+StudyTuning.ProbeRecovery;
 public const float GradingBreakSeconds=24;
 public int CompletedRounds {get;private set;}
 public float GradingRemaining=>gradingRemaining;
 Vector3 probeStart,probeTarget,travelDirection=Vector3.forward,searchForward=Vector3.back,inspectionPoint;
 readonly Vector3[] feet=new Vector3[8],footStart=new Vector3[8],footGoal=new Vector3[8];readonly float[] footPhase=new float[8];
 public Vector3 Facing=>transform.forward;public float WarningRemaining=>0;public bool HasVisualContact=>visible;
 bool OfficePose=>mode==Mode.OfficeWork||mode==Mode.OfficeListen;
 readonly Vector3[] patrolPoints={new Vector3(6,4.7f,1),new Vector3(6,4.7f,-8),new Vector3(-6,4.7f,-9),new Vector3(-6,4.7f,0)};
 public void Initialize(DesignPrototype game,Material skin,Material suit,Material shirt){
  g=game;mode=Mode.OfficeWork;travelDirection=Vector3.forward;var root=transform;root.rotation=Quaternion.LookRotation(Vector3.forward);
  var bodyAsset=Resources.Load<GameObject>("ProfessorRefined/Body");
  if(!bodyAsset)throw new System.InvalidOperationException("Professor body asset missing. Import Professor Artwork first.");
  bodyArt=Instantiate(bodyAsset,root,false).transform;bodyArt.localRotation=Quaternion.Euler(0,180,0);
  Material flesh=Resources.Load<Material>("ProfessorRefined/NeckSkin");
  var neckObject=new GameObject("Professor / continuous skin neck");neckObject.transform.SetParent(root,false);neck=neckObject.AddComponent<ProfessorNeck>();neck.Initialize(flesh);
  var tieObject=new GameObject("Professor / moving woven tie");tieObject.transform.SetParent(root,false);tieArt=tieObject.AddComponent<ProfessorTie>();tieArt.Initialize();
  head=new GameObject("Bald professor head").transform;head.SetParent(root);head.position=root.position+Vector3.down;DesignFace.Build(head,flesh);
  limbArt=gameObject.AddComponent<ProfessorLimbs>();limbArt.Initialize(root);
  head.position=new Vector3(0,1.9f,8);head.rotation=Quaternion.LookRotation(Vector3.forward);lastSeen=transform.position+Vector3.forward*4;ResetFeet();AnimateStep(0);
 }
 public bool SeesPlayer(){
  Vector3 target=g.eye.transform.position,origin=head.position,delta=target-origin,flat=delta;flat.y=0;
  // Vision comes from the visible head. The solid partition genuinely occludes it.
  Vector3 look=head.forward;look.y=0;
  return delta.magnitude<StudyTuning.SightRange&&(flat.magnitude<1.25f||Vector3.Angle(look,flat)<StudyTuning.SightHalfAngle)&&!Physics.Linecast(origin,target,DesignPrototype.SolidMask);
 }
 public void Hear(Vector3 point,float radius=StudyTuning.HearingRange){
  if(!g||g.phase!=DesignPrototype.Phase.Playing)return;
  if(Physics.Linecast(head.position,point,DesignPrototype.SolidMask))radius*=.45f;
  if(Horizontal(head.position,point)>radius)return;
  if(mode==Mode.OfficeWork||mode==Mode.OfficeListen){lastSeen=point;mode=Mode.OfficeListen;timer=3.2f;travelDirection=Flat(point-head.position);return;}
  if(mode==Mode.Patrol||mode==Mode.Search){lastSeen=point;mode=Mode.Search;timer=5;repath=0;travelDirection=Flat(point-transform.position);searchForward=travelDirection;}
 }
 public void BeginRounds(){if(OfficePose){mode=Mode.LeavingOffice;timer=4;repath=0;patrolStops=4;} }
 public void ForceChase(){lastSeen=g.player.transform.position;EnterChase();}
 void EnterChase(){mode=Mode.Chase;lost=0;repath=0;travelDirection=Flat(lastSeen-transform.position);g.Notice("He saw you. Break his line of sight.",2);}
 Vector3 Flat(Vector3 v){v.y=0;return v.sqrMagnitude>.001f?v.normalized:Facing;}
 void Move(Vector3 target,float speed,float dt){
  repath-=dt;if(repath<=0){path=DesignNavigation.Path(transform.position,target);node=0;repath=.5f;}
  if(path==null||node>=path.Count){if(Horizontal(transform.position,target)<.8f)transform.position=Vector3.MoveTowards(transform.position,new Vector3(target.x,4.7f,target.z),speed*dt);return;}
  Vector3 dest=path[node];if(Vector3.Distance(transform.position,dest)<.12f){node++;return;}
  travelDirection=Flat(dest-transform.position);transform.position=Vector3.MoveTowards(transform.position,dest,speed*dt);
 }
 float Horizontal(Vector3 a,Vector3 b){a.y=0;b.y=0;return Vector3.Distance(a,b);}
 void StartProbe(){
  mode=Mode.Probe;timer=ProbeDuration;probeTarget=visible?g.eye.transform.position:lastSeen+Vector3.up*.68f;int table=-1;for(int i=0;i<g.tables.Count;i++)if(Horizontal(probeTarget,g.tables[i])<1.5f){table=i;break;}probingTable=table>=0;
  if(table>=0){Vector3 center=g.tables[table];float sign=probeTarget.z>center.z?1:-1;probeStart=center+new Vector3(0,.65f,sign*1.65f);}
  else probeStart=probeTarget+Vector3.up*1.6f;
  g.Notice(table>=0?"His head is coming down. Get out the other side!":"He's reaching — move!",1.5f);
 }
 void ReturnToOffice(){mode=Mode.ReturningOffice;repath=0;pauseAtPoint=0;}
 public void BeginDismissal(){CritiqueFocus=null;CritiqueStrike=CritiqueGrip=0;visible=false;ReturnToOffice();}
 public void TickDismissal(float dt){if(g.phase!=DesignPrototype.Phase.Complete)return;clock+=dt;if(!DismissalHome)Move(DesignPrototype.OfficeBody,3.4f,dt);else{mode=Mode.OfficeWork;travelDirection=Vector3.forward;}AnimateStep(dt);}
 void Recover(bool quick=false){mode=Mode.Recover;shortRecovery=quick;timer=quick?StudyTuning.MissRecovery:9;retreatClock=0;inspectionPoint=DesignPrototype.OfficeBody;repath=0;}
 public void Tick(float dt){
  if(!g||g.phase!=DesignPrototype.Phase.Playing)return;
  clock+=dt;visible=SeesPlayer();timer-=dt;
  // Confirmed sight starts a chase immediately, including during the office phase.
  if(visible&&(OfficePose||mode==Mode.LeavingOffice||mode==Mode.ReturningOffice||mode==Mode.Patrol||mode==Mode.Search)){
   lastSeen=g.player.transform.position;EnterChase();
  }
  switch(mode){
   case Mode.OfficeWork:
    travelDirection=Quaternion.Euler(0,Mathf.Sin(clock*.32f)*18,0)*Vector3.forward;
    if(CritiqueFocus||(g.classroom&&g.classroom.HoldsProfessor))break;
    if(g.roundsStarted){gradingRemaining=Mathf.Max(0,gradingRemaining-dt);if(gradingRemaining<=0){g.SignalRounds();BeginRounds();}}break;
   case Mode.OfficeListen:
    travelDirection=Flat(lastSeen-head.position);
    if(timer<=0){mode=Mode.OfficeWork;travelDirection=Vector3.forward;}break;
   case Mode.LeavingOffice:
    if(timer<=0){Move(patrolPoints[0],2.25f,dt);if(Horizontal(transform.position,patrolPoints[0])<.5f){mode=Mode.Patrol;patrol=1;pauseAtPoint=2;}}break;
   case Mode.ReturningOffice:
    Move(DesignPrototype.OfficeBody,2.3f,dt);
    if(Horizontal(transform.position,DesignPrototype.OfficeBody)<.4f){mode=Mode.OfficeWork;gradingRemaining=GradingBreakSeconds;travelDirection=Vector3.forward;}break;
   case Mode.Patrol:
    if(pauseAtPoint>0){pauseAtPoint-=dt;travelDirection=Quaternion.Euler(0,dt*18,0)*travelDirection;}
    else{Move(patrolPoints[patrol],StudyTuning.PatrolSpeed,dt);if(Horizontal(transform.position,patrolPoints[patrol])<.5f){
     patrol=(patrol+1)%patrolPoints.Length;pauseAtPoint=2.5f;repath=0;
     if(--patrolStops<=0){CompletedRounds++;ReturnToOffice();}
    }}break;
   case Mode.Chase:
    if(visible){lastSeen=g.player.transform.position;lost=0;}else lost+=dt;
    Move(lastSeen,StudyTuning.ChaseSpeed,dt);
    if(Horizontal(transform.position,lastSeen)<2.1f&&(visible||(lost<1.4f&&g.tables.Exists(t=>Horizontal(t,lastSeen)<1.5f))))StartProbe();
    else if(lost>StudyTuning.ChaseMemory){mode=Mode.Search;timer=5;repath=0;searchForward=Facing;}break;
   case Mode.Search:
    if(Horizontal(transform.position,lastSeen)>1)Move(lastSeen,StudyTuning.SearchSpeed,dt);
    else travelDirection=Quaternion.Euler(0,Mathf.Sin(clock*1.8f)*55,0)*searchForward;
    if(timer<=0)Recover();break;
   case Mode.Probe:
    float age=ProbeDuration-timer;
    // Track only during the readable wind-up; the fast strike commits to a spot.
    if(age<StudyTuning.ProbeWindup-.12f&&visible)probeTarget=g.eye.transform.position;
    if(age>=StudyTuning.ProbeWindup&&age<=StudyTuning.ProbeWindup+StudyTuning.ProbeStrike+StudyTuning.ProbeHold&&Vector3.Distance(head.position,g.eye.transform.position)<StudyTuning.CaptureRadius&&!Physics.Linecast(head.position,g.eye.transform.position,DesignPrototype.SolidMask))g.Catch();
    if(timer<=0)Recover(true);break;
   case Mode.Recover:
    if(shortRecovery){if(timer<=0){if(visible){lastSeen=g.player.transform.position;EnterChase();}else{mode=Mode.Search;timer=3;repath=0;searchForward=Facing;}}break;}
    retreatClock+=dt;if(retreatClock>1)Move(inspectionPoint,2.3f,dt);
    if(retreatClock>1.5f&&visible&&Horizontal(head.position,g.player.transform.position)<3){lastSeen=g.player.transform.position;EnterChase();}
    else if(timer<=0)ReturnToOffice();break;
  }
 }
 void Update(){if(!g)return;if(g.phase==DesignPrototype.Phase.Playing){Tick(Time.deltaTime);Animate();}else if(g.phase==DesignPrototype.Phase.Complete)TickDismissal(Time.deltaTime);}
 Vector3 RestHead()=>OfficePose?new Vector3(0,1.9f,8):transform.position+bodyArt.localPosition+Vector3.down*1.10f+Facing*1.08f;
 Vector3 CeilingContact(Vector3 p){
  p.x=Mathf.Clamp(p.x,-8.7f,8.7f);p.z=Mathf.Clamp(p.z,-10.7f,10.7f);
  if(Physics.Raycast(new Vector3(p.x,4.65f,p.z),Vector3.up,out var hit,2,DesignPrototype.SolidMask))p.y=hit.point.y-.012f;else p.y=5.588f;return p;
 }
 Vector3 FootHome(int i){
  if(i==0&&OfficePose){Vector3 pen=g.layout.pen.position+Vector3.up*.025f;return CritiqueFocus?Vector3.Lerp(pen,CritiqueFocus.position+Vector3.up*.10f+Vector3.back*.045f,Mathf.SmoothStep(0,1,CritiqueGrip)):pen;}
  float side=i<4?-1:1;int pair=i%4;
  float spread=OfficePose?1.05f:Mathf.Abs(transform.position.z-3)<1.5f?1.05f:2.0f;
  // Huntsman silhouette: rear/front limbs sweep diagonally, middle limbs carry
  // the broad lateral stance. Each pair has a distinct resting contact.
  float lateral=pair==0?.84f:pair==1?1.10f:pair==2?1.13f:.90f;
  float z=(pair==0?-1.78f:pair==1?-.66f:pair==2?.63f:1.65f)*(OfficePose?.52f:1);
  return CeilingContact(transform.position+transform.rotation*new Vector3(side*spread*lateral,.9f,z));
 }
 void ResetFeet(){lastArtPosition=transform.position;lastArtRotation=transform.rotation;artVelocity=Vector3.zero;artInitialized=true;
  for(int i=0;i<8;i++){feet[i]=footGoal[i]=FootHome(i);footPhase[i]=1;footRotations[i]=footGoalRotations[i]=transform.rotation;}}
 public void RefreshArtPose(){travelDirection=Facing;bodyArt.localPosition=Vector3.zero;bodyArt.localRotation=Quaternion.Euler(0,OfficePose?180:0,0);head.position=RestHead();head.rotation=Quaternion.LookRotation(Facing);ResetFeet();AnimateStep(0);}
 public void AnimatePose(float dt){AnimateStep(dt);}
 void FeetStep(float dt){
  int moving=0;bool landed=false;Vector3 contactSum=Vector3.zero;int contacts=0;
  for(int i=0;i<8;i++){
   if(i==0&&OfficePose){feet[i]=FootHome(i);footPhase[i]=1;footRotations[i]=Quaternion.LookRotation(Vector3.back);continue;}
   if(footPhase[i]<1){
    footPhase[i]=Mathf.Min(1,footPhase[i]+dt/Mathf.Max(.05f,stepDurations[i]));float t=footPhase[i],smooth=t*t*(3-2*t);
    feet[i]=Vector3.Lerp(footStart[i],footGoal[i],smooth)+Vector3.down*Mathf.Sin(t*Mathf.PI)*(mode==Mode.Chase?.17f:.12f);
    footRotations[i]=Quaternion.Slerp(footRotations[i],footGoalRotations[i],Mathf.Min(1,dt*15));
    if(t>=1){landed=true;contacts++;contactSum+=feet[i];footRotations[i]=footGoalRotations[i];}else moving++;
   }
  }
  if(landed){FootfallCount++;LastFootfallPosition=contactSum/contacts;}
  float error=0;for(int i=0;i<8;i++)if(!(i==0&&OfficePose))error=Mathf.Max(error,Vector3.Distance(feet[i],FootHome(i)));
  // Alternate four planted support legs with four reaching legs. Root navigation keeps
  // its gameplay speed; the visible torso and contact points provide the weight shift.
  if(moving==0&&error>(mode==Mode.Chase?.60f:.38f)){
   gaitGroup=1-gaitGroup;
   for(int i=0;i<8;i++){
    if((i%4+i/4)%2!=gaitGroup||i==0&&OfficePose)continue;
    Vector3 goal=FootHome(i);if(Vector3.Distance(goal,feet[i])<.08f)continue;
    goal=CeilingContact(goal+artVelocity*.10f);footStart[i]=feet[i];footGoal[i]=goal;footGoalRotations[i]=transform.rotation;footPhase[i]=0;
    // Accelerating AI must not outrun the planted limbs while torso velocity eases in.
    float strideSpeed=Mathf.Max(instantSpeed,artVelocity.magnitude);
    stepDurations[i]=Mathf.Min(Mathf.Lerp(.30f,.15f,Mathf.Clamp01(strideSpeed/7)),1.05f/Mathf.Max(.1f,strideSpeed));
    if(Mathf.Abs(goal.y-feet[i].y)>1)stepDurations[i]=.85f;
   }
  }
 }
 void Animate(){AnimateStep(Time.deltaTime);}
 void AnimateStep(float dt){
  if(!bodyArt)return;dt=Mathf.Clamp(dt,0,.1f);Vector3 delta=transform.position-lastArtPosition;
  if(!artInitialized||delta.magnitude>3){ResetFeet();delta=Vector3.zero;}
  instantSpeed=dt>0?delta.magnitude/dt:0;
  if(dt>0)artVelocity=Vector3.Lerp(artVelocity,delta/dt,1-Mathf.Exp(-dt*10));lastArtPosition=transform.position;gaitDistance+=delta.magnitude;
  transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(travelDirection),1-Mathf.Exp(-dt*(mode==Mode.OfficeListen?2:3)));
  float yaw=dt>0?Mathf.DeltaAngle(lastArtRotation.eulerAngles.y,transform.eulerAngles.y)/dt:0;lastArtRotation=transform.rotation;
  FeetStep(dt);
  float movement=Mathf.Clamp01(artVelocity.magnitude/2),pulse=Mathf.Sin(gaitDistance*4.1f);
  Vector3 support=Vector3.zero;int planted=0;float reachWeight=0;
  for(int i=0;i<8;i++){if(footPhase[i]>=1){support+=feet[i];planted++;}else reachWeight+=Mathf.Sin(footPhase[i]*Mathf.PI);}
  if(planted>0)support=transform.InverseTransformPoint(support/planted);support.x=Mathf.Clamp(support.x,-.4f,.4f);support.z=Mathf.Clamp(support.z,-.4f,.4f);
  Vector3 lean=new Vector3(Mathf.Clamp(artVelocity.magnitude*.6f,0,5)+support.z*3,OfficePose?180:0,Mathf.Clamp(-yaw*.028f,-6,6)-support.x*5+pulse*.7f*movement);
  bodyArt.localRotation=Quaternion.Slerp(bodyArt.localRotation,Quaternion.Euler(lean),1-Mathf.Exp(-dt*8));
  bodyArt.localPosition=Vector3.Lerp(bodyArt.localPosition,new Vector3(support.x*.12f,-.018f-reachWeight*.011f+Mathf.Sin(clock*1.2f)*.008f,support.z*.07f),1-Mathf.Exp(-dt*8));
  Vector3 rest=RestHead(),target=rest;
  float probeAge=ProbeDuration-timer;
  if(mode==Mode.Probe){float strikeEnd=StudyTuning.ProbeWindup+StudyTuning.ProbeStrike,holdEnd=strikeEnd+StudyTuning.ProbeHold;
   target=probeAge<StudyTuning.ProbeWindup?Vector3.Lerp(rest,probeStart,Mathf.SmoothStep(0,1,probeAge/StudyTuning.ProbeWindup)):probeAge<strikeEnd?Vector3.Lerp(probeStart,probeTarget,Mathf.SmoothStep(0,1,(probeAge-StudyTuning.ProbeWindup)/StudyTuning.ProbeStrike)):probeAge<holdEnd?probeTarget:Vector3.Lerp(probeTarget,rest,Mathf.Clamp01((probeAge-holdEnd)/StudyTuning.ProbeRecovery));}
  // The gripping hand delivers the blow. Keep the observing face clear of the
  // student's skull instead of driving the two head meshes through each other.
  if(CritiqueFocus&&OfficePose){Vector3 direction=Flat(rest-CritiqueFocus.position);target=Vector3.Lerp(rest,CritiqueFocus.position+direction*.58f+Vector3.up*.24f,Mathf.Clamp01(CritiqueGrip*.45f+CritiqueStrike*.4f));}
  Vector3 previousHead=head.position;head.position=Vector3.MoveTowards(head.position,target,dt*(mode==Mode.Probe?22:8)+.001f);
  if(mode==Mode.Probe&&probeAge>=StudyTuning.ProbeWindup&&probeAge<=StudyTuning.ProbeWindup+StudyTuning.ProbeStrike+StudyTuning.ProbeHold){
   Vector3 step=head.position-previousHead;float t=step.sqrMagnitude>.000001f?Mathf.Clamp01(Vector3.Dot(g.eye.transform.position-previousHead,step)/step.sqrMagnitude):0;Vector3 hit=previousHead+step*t;
   if(Vector3.Distance(hit,g.eye.transform.position)<StudyTuning.CaptureRadius&&!Physics.Linecast(hit,g.eye.transform.position,DesignPrototype.SolidMask))g.Catch();
  }
  Vector3 gaze=g.phase==DesignPrototype.Phase.Complete?DesignPrototype.ModelTable+Vector3.up*1.4f:mode==Mode.Probe?probeTarget:CritiqueFocus&&OfficePose?CritiqueFocus.position:(visible&&(mode==Mode.Warning||mode==Mode.Chase)?g.eye.transform.position:head.position+Facing*5+(OfficePose?Vector3.down*.35f:Vector3.down*1.2f));
  if(OfficeScanning){float scan=(Mathf.Repeat(clock,11)-7.5f)/3.5f,side=((int)(clock/11)%2==0?1:-1);gaze=head.position+Quaternion.Euler(0,Mathf.Sin(scan*Mathf.PI)*145*side,0)*Vector3.forward*5;}
  Vector3 look=gaze-head.position;if(look.sqrMagnitude>.01f)head.rotation=Quaternion.Slerp(head.rotation,Quaternion.LookRotation(look),1-Mathf.Exp(-dt*7));
  bool bent=mode==Mode.Probe&&probingTable;
  neck.Pose(bodyArt.TransformPoint(new Vector3(0,-.07f,.83f)),probeStart+Vector3.up*1.7f,probeStart,head,bent);
  tieArt.Pose(bodyArt,artVelocity,dt);
  for(int i=0;i<8;i++){
   float side=i<4?-1:1;int k=i%4;
   Vector3 a=bodyArt.TransformPoint(new Vector3(side*rootWidths[k],-.03f,rootDepths[k]));
   float sweep=(k-1.5f)*.13f;
   Vector3 elbow=Vector3.Lerp(a,feet[i],.49f)+bodyArt.right*side*.39f+bodyArt.forward*sweep+Vector3.down*.10f;
   if(i==0&&OfficePose&&CritiqueFocus){var clearance=CritiqueFocus.position+new Vector3(-.55f,1.25f,-.25f);elbow=Vector3.Lerp(elbow,clearance,Mathf.SmoothStep(0,1,CritiqueGrip));}
   float lift=footPhase[i]<1?Mathf.Sin(footPhase[i]*Mathf.PI):0;
   limbArt.Pose(i,a,elbow,feet[i],footRotations[i],lift);
  }
 }
}
