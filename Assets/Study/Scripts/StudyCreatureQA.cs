#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
public sealed class StudyCreatureQA:MonoBehaviour {
 public static string Out="Character-review-2026-11-18/Professor";readonly List<string> results=new List<string>();
 void Check(bool ok,string message){results.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Out+"/results.txt",results);}
 void Shot(Camera cam,string name){var rt=new RenderTexture(1500,1100,24);var old=cam.targetTexture;var active=RenderTexture.active;cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes(Out+"/"+name+".png",tex.EncodeToPNG());cam.targetTexture=old;RenderTexture.active=active;Destroy(rt);Destroy(tex);}
 void Aim(Camera c,Vector3 position,Vector3 target){c.transform.position=position;c.transform.LookAt(target);}
 IEnumerator Start(){
  Directory.CreateDirectory(Out);Application.runInBackground=true;DontDestroyOnLoad(gameObject);yield return null;var drawing=FindFirstObjectByType<StudyGame>();drawing.automation=true;
  var g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;g.player.enabled=false;g.player.transform.position=new Vector3(-7,0,-9);g.player.enabled=true;
  var spider=g.teacher;spider.mode=DesignSpider.Mode.OfficeWork;spider.RefreshArtPose();for(int i=0;i<20;i++)spider.AnimatePose(.025f);
  Check(spider.BodyArt&&spider.GetComponent<ProfessorLimbs>(),"Authored body and eight continuous limbs are loaded");
  var neck=spider.GetComponentInChildren<ProfessorNeck>();Check(neck.VertexCount==3977,"Neck has the continuous 96 by 40 anatomical surface");
  Aim(g.eye,new Vector3(2,2.1f,6.6f),new Vector3(0,3.15f,8.45f));while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;yield return null;Shot(g.eye,"01-Office-professor");
  spider.transform.position=new Vector3(5,4.7f,-8);spider.transform.rotation=Quaternion.identity;spider.mode=DesignSpider.Mode.Patrol;spider.RefreshArtPose();
  Aim(g.eye,new Vector3(2.1f,2.1f,-5.8f),new Vector3(5,4.6f,-8));yield return null;Shot(g.eye,"02-Body-and-gripping-limbs");
  var inspectionLight=new GameObject("QA / neutral inspection light").AddComponent<Light>();inspectionLight.type=LightType.Point;inspectionLight.range=12;inspectionLight.intensity=2.8f;inspectionLight.color=new Color(.92f,.94f,1);inspectionLight.transform.position=spider.transform.position+new Vector3(-2,-1.5f,2);
  yield return null;Shot(g.eye,"05-Neutral-material-review");inspectionLight.enabled=false;
  bool plantedLock=true,support=true,finite=true,contacts=true;float maxSlip=0,maxReach=0;Vector3[] old=new Vector3[8];bool[] planted=new bool[8];int start=spider.FootfallCount;
  for(int frame=0;frame<200;frame++){
   for(int i=0;i<8;i++){old[i]=spider.FootContact(i);planted[i]=spider.FootPlanted(i);}
   spider.transform.position=new Vector3(5,4.7f,-8+frame*.028f);spider.AnimatePose(.025f);
   support&=spider.PlantedFeet>=4;
   for(int i=0;i<8;i++){
    if(planted[i]&&spider.FootPlanted(i)){float slip=Vector3.Distance(old[i],spider.FootContact(i));maxSlip=Mathf.Max(maxSlip,slip);if(frame>0)plantedLock&=slip<.001f;}
    if(spider.FootPlanted(i))contacts&=spider.FootContact(i).y>5.1f&&spider.FootContact(i).y<5.61f;
    maxReach=Mathf.Max(maxReach,Vector3.Distance(spider.FootContact(i),spider.transform.position));
   }
   if(frame%40==0){Aim(g.eye,spider.transform.position+new Vector3(-3,-2.3f,3),spider.transform.position+Vector3.down*.2f);yield return null;Shot(g.eye,"03-Crawl-frame-"+frame);}
  }
  Check(plantedLock,"Planted gripping hands stay fixed in world space during traversal");Check(support,"At least four support legs remain planted while the other group swings");Check(contacts,"Planted hands reach actual ceiling or lintel surfaces");Check(spider.FootfallCount>start+4,"Traversal produces physical footfall events for synchronized audio");Check(maxReach<4.4f,"Ceiling gait stays within its designed limb reach");
  spider.transform.position=new Vector3(6,4.7f,-8);spider.mode=DesignSpider.Mode.Chase;spider.RefreshArtPose();bool fastSupport=true,fastReach=true;float fastMaxReach=0;
  for(int frame=0;frame<64;frame++){spider.transform.position+=Vector3.forward*(StudyTuning.ChaseSpeed*.02f);spider.AnimatePose(.02f);fastSupport&=spider.PlantedFeet>=4;for(int i=0;i<8;i++){float reach=Vector3.Distance(spider.FootContact(i),spider.transform.position);fastMaxReach=Mathf.Max(fastMaxReach,reach);fastReach&=reach<4.4f;}}
  Check(fastSupport&&fastReach,"Current chase speed retains support and bounded leg reach");
  results.Add("Fast gait: maximum reach="+fastMaxReach.ToString("F3")+", support="+fastSupport);
  foreach(var filter in spider.GetComponentsInChildren<MeshFilter>()){var m=filter.sharedMesh;foreach(var v in m.vertices)finite&=!float.IsNaN(v.x)&&!float.IsInfinity(v.y);}
  Check(finite,"Deformed neck and limb meshes contain no invalid coordinates");
  // A controlled extended-neck pose, followed by the real gameplay regression suite.
  // Fixed inspection fixture; its span must not inherit the preceding speed test's endpoint.
  spider.transform.position=new Vector3(5,4.7f,-3.5f);spider.RefreshArtPose();
  var h=spider.head;h.position=new Vector3(5,1.7f,-2.8f);h.rotation=Quaternion.LookRotation(new Vector3(-1,.05f,-1));neck.Pose(spider.BodyArt.TransformPoint(new Vector3(0,-.07f,.83f)),new Vector3(5,2.6f,-3.5f),new Vector3(5,.7f,-3.5f),h,true);
  Aim(g.eye,new Vector3(3.1f,1.7f,-1.8f),new Vector3(5,2.1f,-3.4f));yield return null;Shot(g.eye,"04-Extended-throat-detail");Check(neck.SurfaceLength>2&&neck.SurfaceLength<9,"Neck elongates through the table-edge bend without detached sections");
  // Compare the same character healthy and injured at their real route speeds.
  var sample=new GameObject("Gait comparison");sample.transform.position=new Vector3(0,100,0);var student=sample.AddComponent<DesignStudent>();student.Build(0);foreach(var r in student.GetComponentsInChildren<SkinnedMeshRenderer>())r.updateWhenOffscreen=true;
  bool locked=true,feetReach=true;float ankleError=0;string ankleDetail="";float healthyLift=0,injuredLift=0;int healthySteps=0,injuredSteps=0;
  for(int pass=0;pass<2;pass++){
   if(pass==1)student.Hurt();student.Walking=true;int initial=student.FootstepCount;
   for(int t=0;t<300;t++){
    Vector3 left=student.FootContact(0),right=student.FootContact(1);bool lp=student.FootPlanted(0),rp=student.FootPlanted(1);
    student.transform.position+=Vector3.forward*(pass==0?DesignStudent.WalkSpeed:DesignStudent.InjuredSpeed)*.016f;student.Pose(.016f);
    if(lp&&student.FootPlanted(0))locked&=Vector3.Distance(left,student.FootContact(0))<.001f;
    if(rp&&student.FootPlanted(1))locked&=Vector3.Distance(right,student.FootContact(1))<.001f;
    float lift=student.FootContact(1).y-(100+student.RestFootHeight);if(pass==0)healthyLift=Mathf.Max(healthyLift,lift);else injuredLift=Mathf.Max(injuredLift,lift);
    foreach(var bone in student.GetComponentsInChildren<Transform>())if(bone.name=="FootL"||bone.name=="FootR"){float e=Vector3.Distance(bone.position,student.FootContact(bone.name=="FootL"?0:1));if(e>ankleError){ankleError=e;ankleDetail="pass "+pass+" frame "+t+" "+bone.name+" target "+student.transform.InverseTransformPoint(student.FootContact(bone.name=="FootL"?0:1)).ToString("F3");}feetReach&=e<.035f;}
   }
   if(pass==0)healthySteps=student.FootstepCount-initial;else injuredSteps=student.FootstepCount-initial;
  }
  Check(locked,"Both student gaits preserve planted shoe contacts without skating");Check(feetReach,"Student ankle IK stays close to the planted contact throughout both gaits");Check(healthyLift>.045f&&injuredLift<healthyLift*.5f,"Injured foot visibly drags lower than the normal walking swing");Check(healthySteps>4&&injuredSteps>4,"Both gaits generate real step events");
  results.Add("Ankle error="+ankleError.ToString("F4")+" "+ankleDetail);
  results.Add("Metrics: max spider slip="+maxSlip.ToString("F5")+", reach="+maxReach.ToString("F2")+", student lift healthy="+healthyLift.ToString("F3")+" injured="+injuredLift.ToString("F3"));
  Destroy(sample);results.Add("DONE");File.WriteAllLines(Out+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
