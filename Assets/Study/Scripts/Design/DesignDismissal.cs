using System.Collections.Generic;
using UnityEngine;

// The completed assignment is acknowledged in the room before any end menu.
// Phase.Complete disarms capture immediately; the professor returns by navigation.
public sealed class DesignDismissal:MonoBehaviour {
 DesignPrototype g;Vector3 cameraStart;Quaternion rotationStart;float fovStart,fadeAt=-1,workStrength;Light workLight;
 readonly List<Light> lights=new List<Light>();readonly List<Material> owned=new List<Material>();
 readonly Vector3[] marks=new Vector3[3];LineRenderer mark;int cue;Material fixture;
 public bool Active {get;private set;}public float Age {get;private set;}
 public bool MenuReady=>Active&&fadeAt>=0&&Age>=fadeAt+1.4f;
 public bool MarkVisible=>mark&&mark.enabled;public float LightAmount {get;private set;}
 public float Fade=>fadeAt<0?0:Mathf.SmoothStep(0,1,(Age-fadeAt)/1.4f);
 public void Initialize(DesignPrototype game){g=game;}
 public void Begin(){
  if(Active||g.phase!=DesignPrototype.Phase.Complete)return;
  Active=true;Age=0;cameraStart=g.eye.transform.position;rotationStart=g.eye.transform.rotation;fovStart=g.eye.fieldOfView;
  g.guide.SetNotebook(false);g.guide.ClearForDismissal();g.teacher.BeginDismissal();
  foreach(var l in g.GetComponentsInChildren<Light>())if(l.name=="Model / work light"){workLight=l;workStrength=l.intensity;}
  var pen=new Material(Shader.Find("Standard")){color=new Color(.34f,.018f,.008f)};pen.SetFloat("_Glossiness",.18f);owned.Add(pen);
  var o=new GameObject("Submission / red pencil approval");o.transform.SetParent(transform,false);mark=o.AddComponent<LineRenderer>();mark.sharedMaterial=pen;mark.useWorldSpace=true;mark.widthMultiplier=.013f;mark.numCapVertices=4;mark.numCornerVertices=4;mark.positionCount=3;mark.enabled=false;
  var p=g.tasks.Find("inspect").Position+Vector3.up*.028f;
  marks[0]=p+new Vector3(-.11f,0,-.005f);marks[1]=p+new Vector3(-.035f,0,-.085f);marks[2]=p+new Vector3(.13f,0,.09f);
  fixture=new Material(Shader.Find("Standard")){color=new Color(.62f,.60f,.48f)};fixture.EnableKeyword("_EMISSION");owned.Add(fixture);
  for(int i=0;i<3;i++){
   var pos=new Vector3(-3+i*3,5.15f,-8+i*3.7f);
   DesignPrototype.Shape("Dismissal / restored fluorescent tube",transform,PrimitiveType.Cube,pos,new Vector3(1.55f,.055f,.11f),fixture);
   var lamp=new GameObject("Dismissal / studio light "+i).AddComponent<Light>();lamp.transform.SetParent(transform,false);lamp.transform.position=pos-Vector3.up*.12f;lamp.transform.rotation=Quaternion.Euler(90,0,0);lamp.type=LightType.Spot;lamp.color=new Color(1,.90f,.71f);lamp.range=12;lamp.spotAngle=108;lamp.intensity=0;lamp.shadows=LightShadows.Soft;lamp.shadowStrength=.65f;lights.Add(lamp);
  }
 }
 public void Tick(float dt){
  if(!Active||g.phase!=DesignPrototype.Phase.Complete)return;Age+=dt;
  // Ease back from the submission card rather than cutting to a score screen.
  float framing=Mathf.SmoothStep(0,1,Age/3.5f);Vector3 end=DesignPrototype.ModelTable+new Vector3(1.9f,2.18f,-2.45f);
  g.eye.transform.position=Vector3.Lerp(cameraStart,end,framing);
  var target=DesignPrototype.ModelTable+new Vector3(.15f,1.35f,.05f);
  g.eye.transform.rotation=Quaternion.Slerp(rotationStart,Quaternion.LookRotation(target-g.eye.transform.position),framing);g.eye.fieldOfView=Mathf.Lerp(fovStart,57,framing);
  if(Age>=1.15f){
   mark.enabled=true;float draw=Mathf.Clamp01((Age-1.15f)/.55f)*2;
   mark.SetPosition(0,marks[0]);mark.SetPosition(1,Vector3.Lerp(marks[0],marks[1],Mathf.Clamp01(draw)));mark.SetPosition(2,draw<1?Vector3.Lerp(marks[0],marks[1],draw):Vector3.Lerp(marks[1],marks[2],draw-1));
   if(cue==0){g.soundscape.PlayDismissalCue("EndMark",marks[1],.48f);cue=1;}
  }
  for(int i=0;i<lights.Count;i++){
   float t=Mathf.Clamp01((Age-(2.25f+i*.72f))/.42f);lights[i].intensity=t*1.2f;
   if(Age>=2.25f+i*.72f&&cue==i+1){g.soundscape.PlayDismissalCue("EndLight",lights[i].transform.position,.30f);cue++;}
  }
  LightAmount=Mathf.Clamp01((Age-2.25f)/2);fixture.SetColor("_EmissionColor",new Color(1,.82f,.55f)*LightAmount*1.4f);
  if(workLight)workLight.intensity=Mathf.Lerp(workStrength,workStrength*.38f,LightAmount);
  RenderSettings.ambientSkyColor=Color.Lerp(new Color(.13f,.17f,.20f),new Color(.29f,.29f,.24f),LightAmount);
  RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.085f,.10f,.105f),new Color(.19f,.18f,.14f),LightAmount);
  foreach(var s in g.classroom.Students){s.Walking=false;s.Carrying=false;s.PoseShock=0;s.LookTarget=Age>3?g.eye.transform.position:Vector3.zero;s.Pose(dt);}
  if(fadeAt<0&&Age>=7.5f&&(g.teacher.DismissalHome||Age>=14))fadeAt=Age;
 }
 void LateUpdate(){Tick(Time.deltaTime);}
 public void Draw(){
  if(!Active)return;
  if(Fade>0){var matrix=GUI.matrix;GUI.matrix=Matrix4x4.identity;StudyInterface.Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.008f,.012f,.011f,Fade*.90f));GUI.matrix=matrix;}
  if(!MenuReady)return;
  StudyInterface.Heading(new Rect(110,230,650,100),"Filed.",64);
  StudyInterface.Fill(new Rect(112,345,62,2),StudyInterface.Blood);
  if(StudyInterface.Button(new Rect(112,430,450,62),"ASSIGNMENTS"))g.ReturnToMenu();
  if(StudyInterface.Button(new Rect(112,510,450,62),"REPLAY"))DesignPrototype.Launch();
 }
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);}
}
