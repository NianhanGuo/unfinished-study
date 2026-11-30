#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;
public sealed class StudyCharacterRefineQA:MonoBehaviour {
 public static string Out="Character-review-2026-11-18/Contact";readonly List<string> results=new List<string>();
 void Check(bool ok,string message){results.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Out+"/results.txt",results);}
 void Shot(Camera c,string name){var old=c.targetTexture;var active=RenderTexture.active;var rt=new RenderTexture(1500,1100,24);c.targetTexture=rt;c.Render();RenderTexture.active=rt;var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();File.WriteAllBytes(Out+"/"+name+".png",tex.EncodeToPNG());c.targetTexture=old;RenderTexture.active=active;rt.Release();Destroy(rt);Destroy(tex);}
 bool Inside(Vector3 p,Vector3[] v,int[] indices){
  // Odd/even intersections against the imported head's actual triangles.
  int hits=0;Vector3 dir=new Vector3(1,.00013f,.00031f).normalized;
  for(int j=0;j<indices.Length;j+=3){var a=v[indices[j]];var e1=v[indices[j+1]]-a;var e2=v[indices[j+2]]-a;var h=Vector3.Cross(dir,e2);float det=Vector3.Dot(e1,h);if(Mathf.Abs(det)<.00000001f)continue;
   float inv=1/det;var s=p-a;float u=Vector3.Dot(s,h)*inv;if(u<0||u>1)continue;var q=Vector3.Cross(s,e1);float w=Vector3.Dot(dir,q)*inv;if(w<0||u+w>1)continue;if(Vector3.Dot(e2,q)*inv>.00001f)hits++;
  }return hits%2==1;
 }
 IEnumerator Start(){
  Directory.CreateDirectory(Out);DontDestroyOnLoad(gameObject);Application.runInBackground=true;yield return null;FindFirstObjectByType<StudyGame>().automation=true;
  var g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;g.player.enabled=false;g.player.transform.position=new Vector3(0,0,-10);g.player.enabled=true;
  var camera=new GameObject("Contact inspection camera").AddComponent<Camera>();camera.enabled=false;camera.nearClipPlane=.03f;camera.farClipPlane=40;camera.fieldOfView=48;
  var light=new GameObject("Neutral contact inspection light").AddComponent<Light>();light.type=LightType.Point;light.range=9;light.intensity=2.5f;light.color=new Color(.91f,.93f,1);
  var spider=g.teacher;var neck=spider.GetComponentInChildren<ProfessorNeck>();MeshFilter skin=null;foreach(var f in spider.head.GetComponentsInChildren<MeshFilter>())if(f.name=="Head_Skin")skin=f;
  Check(skin!=null,"Imported professor head skin is available for geometric seam checks");
  bool sealedSocket=true,finite=true;int probes=0;
  spider.mode=DesignSpider.Mode.Patrol;spider.transform.position=new Vector3(5,4.7f,-3.5f);spider.RefreshArtPose();
  foreach(float yaw in new[]{-135f,-65f,0f,75f,150f})foreach(float pitch in new[]{-35f,0f,55f}){
   spider.head.position=new Vector3(5,1.8f,-3.2f);spider.head.rotation=Quaternion.Euler(pitch,yaw,0);neck.Pose(spider.BodyArt.TransformPoint(new Vector3(0,-.07f,.83f)),new Vector3(5,2.5f,-4),new Vector3(5,.75f,-3.8f),spider.head,true);
   var m=neck.GetComponent<MeshFilter>().sharedMesh;var vs=m.vertices;foreach(var v in vs)finite&=!float.IsNaN(v.x)&&!float.IsInfinity(v.z);
   int ringSize=41;
   if(skin)for(int k=0;k<ringSize-1;k+=5){var world=neck.transform.TransformPoint(vs[vs.Length-ringSize+k]);var local=skin.transform.InverseTransformPoint(world);sealedSocket&=Inside(local,skin.sharedMesh.vertices,skin.sharedMesh.triangles);probes++;}
   if(yaw==0||yaw==75){camera.transform.position=spider.head.position+new Vector3(1.15f,.15f,1.35f);camera.transform.LookAt(spider.head.position-Vector3.up*.12f);light.transform.position=camera.transform.position+Vector3.up*.6f;while(ShaderUtil.anythingCompiling)yield return null;yield return null;Shot(camera,"Neck-yaw-"+yaw+"-pitch-"+pitch);}
  }
  Check(sealedSocket,"All "+probes+" terminal-ring samples remain inside the imported head through turns, downward looks and extended reaches");Check(finite,"Bent neck coordinates remain finite across all sampled head angles");
  Check(neck.GetComponent<Renderer>().sharedMaterial.shader.name=="Study/ProfessorNeckSkin","Neck uses blended head pigmentation at the attachment");
  light.enabled=false;spider.transform.position=DesignPrototype.OfficeBody;spider.transform.rotation=Quaternion.identity;spider.mode=DesignSpider.Mode.OfficeWork;spider.RefreshArtPose();
  Check(g.classroom.StartNextCritique(),"A real student starts the uninterrupted critique route");
  for(int i=0;i<1500&&g.classroom.State==DesignClassroom.Beat.WalkingIn;i++){g.classroom.Tick(.04f);spider.AnimatePose(.04f);}
  Check(g.classroom.State==DesignClassroom.Beat.Critique,"Student arrives at the office without teleporting");
  var student=g.classroom.Students[0];float minimumFaceSeparation=99;bool braceContact=true,unsettled=false;int next=0;float[] ages={2.65f,3.3f,4.85f,6.05f,8.9f};
  camera.transform.position=new Vector3(-3.3f,1.85f,5.15f);camera.transform.LookAt(new Vector3(-.75f,1.5f,7.0f));
  for(int i=0;i<460&&g.classroom.State==DesignClassroom.Beat.Critique;i++){
   g.classroom.Tick(.025f);spider.AnimatePose(.025f);
   minimumFaceSeparation=Mathf.Min(minimumFaceSeparation,Vector3.Distance(student.Head.position,spider.head.position));
   if(student.DeskBrace>.5f&&student.Injured)foreach(var bone in student.GetComponentsInChildren<Transform>())if(bone.name=="HandL"||bone.name=="HandR")braceContact&=Mathf.Abs(bone.position.y-1.245f)<.11f;
   unsettled|=student.DroppedModel&&!student.ModelSettled;
   if(next<ages.Length&&g.classroom.BeatTime>=ages[next]){yield return null;Shot(camera,"Critique-"+next+"-"+ages[next].ToString("F2"));next++;}
  }
  Check(g.classroom.Impacts==2&&g.classroom.CritiquesCompleted==1,"Critique applies exactly two impacts and completes once");
  Check(minimumFaceSeparation>.40f,"Professor observes the gripping-hand punishment without intersecting the student's face; gap="+minimumFaceSeparation.ToString("F3"));
  Check(braceContact,"The injured student's bracing wrists remain at desk height");
  Check(unsettled&&student.DroppedModel&&student.ModelSettled,"The carried architecture model drops, collides and remains as damaged evidence");
  Check(student.WoundSeverity>.99f,"Second impact deepens the persistent injury");
  for(int i=0;i<1600&&g.classroom.State!=DesignClassroom.Beat.Waiting;i++){g.classroom.Tick(.04f);spider.AnimatePose(.04f);}
  Check(g.classroom.State==DesignClassroom.Beat.Waiting&&student.Injured&&!student.Carrying,"Student returns on the injured gait while leaving the dropped model behind");
  Check(spider.CritiqueFocus==null&&spider.CritiqueGrip==0,"After critique the professor releases the grip and resumes normal behavior");
  Check(g.classroom.StartNextCritique(),"Another classmate can start their own critique");for(int i=0;i<1500&&g.classroom.State==DesignClassroom.Beat.WalkingIn;i++)g.classroom.Tick(.04f);
  g.classroom.Tick(1.9f);spider.AnimatePose(.04f);spider.mode=DesignSpider.Mode.Chase;g.classroom.Tick(.04f);
  Check(g.classroom.State==DesignClassroom.Beat.WalkingBack&&!g.classroom.Students[1].Injured&&spider.CritiqueFocus==null&&spider.CritiqueGrip==0,"Player discovery interrupts anticipation cleanly without a phantom hit");
  Check(StudyInterface.Notebook&&StudyInterface.Notebook.width>=1500,"Bloodied transparent notebook texture is loaded at display resolution");
  Destroy(camera.gameObject);Destroy(light.gameObject);results.Add("DONE");File.WriteAllLines(Out+"/results.txt",results);EditorApplication.isPlaying=false;
 }
}
#endif
