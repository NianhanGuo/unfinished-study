#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
public sealed class StudyClassmateQA:MonoBehaviour {
 const string Out="Character-review-2026-11-18/Classmates";readonly List<string> report=new List<string>();
 void Check(bool value,string text){report.Add((value?"PASS ":"FAIL ")+text);File.WriteAllLines(Out+"/results.txt",report);}
 void Photo(Camera c,string name){var r=new RenderTexture(1500,1100,24);var old=c.targetTexture;var active=RenderTexture.active;c.targetTexture=r;c.Render();RenderTexture.active=r;var t=new Texture2D(r.width,r.height,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,r.width,r.height),0,0);t.Apply();File.WriteAllBytes(Out+"/"+name+".png",t.EncodeToPNG());c.targetTexture=old;RenderTexture.active=active;Destroy(r);Destroy(t);}
 void Aim(Camera c,Vector3 p,Vector3 target){c.transform.position=p;c.transform.LookAt(target);}
 void LightAt(Vector3 p,Vector3 target,Color color,float energy){var o=new GameObject("Portrait soft light");o.transform.position=p;o.transform.LookAt(target);var l=o.AddComponent<Light>();l.type=LightType.Spot;l.range=12;l.spotAngle=65;l.intensity=energy;l.color=color;l.shadows=LightShadows.Soft;}
 IEnumerator Start(){
  Directory.CreateDirectory(Out);Application.runInBackground=true;DontDestroyOnLoad(gameObject);yield return null;
  var drawing=FindFirstObjectByType<StudyGame>();drawing.automation=true;
  var g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;
  for(int i=0;i<3;i++){
   var s=g.classroom.Students[i];Check(s.HasAuthoredArt,"Student "+i+" loads the authored 47-bone portrait");Check(s.TriangleCount<140000,"Student "+i+" stays below 140k triangles");
   bool normalized=true,bound=true;int renderers=0;
   foreach(var r in s.GetComponentsInChildren<SkinnedMeshRenderer>()){
    renderers++;bound&=r.sharedMaterial&&r.sharedMaterial.shader.isSupported&&r.bones.Length==47;foreach(var t in r.bones)bound&=t;
    foreach(var w in r.sharedMesh.boneWeights)normalized&=Mathf.Abs(w.weight0+w.weight1+w.weight2+w.weight3-1)<.001f;
   }
   Check(normalized&&bound,"Student "+i+" has valid materials, bone links and normalized skinning");Check(renderers<=12,"Student "+i+" combines hair and detail geometry into at most 12 skinned draws");
  }
  // Portrait lighting is for checking anatomy/materials; the room view below uses gameplay lighting.
  var camera=new GameObject("Classmate artwork review camera").AddComponent<Camera>();camera.backgroundColor=new Color(.045f,.052f,.048f);camera.clearFlags=CameraClearFlags.SolidColor;camera.fieldOfView=36;camera.nearClipPlane=.03f;camera.farClipPlane=30;camera.enabled=false;
  Vector3 origin=Vector3.up*100;var figures=new List<DesignStudent>();
  for(int i=0;i<3;i++){var o=new GameObject("Review student "+i);o.transform.position=origin+Vector3.right*(i-1)*.66f;var s=o.AddComponent<DesignStudent>();s.Build(i);foreach(var r in s.GetComponentsInChildren<SkinnedMeshRenderer>())r.updateWhenOffscreen=true;figures.Add(s);for(int t=0;t<20;t++)s.Pose(.05f);}
  LightAt(origin+new Vector3(-2,3.5f,3),origin+Vector3.up, new Color(1,.94f,.86f),1.55f);LightAt(origin+new Vector3(2,2,1),origin+Vector3.up,new Color(.78f,.87f,1),1.2f);LightAt(origin+new Vector3(-1,3,-2),origin+Vector3.up,new Color(1,.90f,.76f),1.6f);
  Aim(camera,origin+new Vector3(.4f,1.12f,4.6f),origin+Vector3.up*.9f);
  while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;yield return null;yield return null;Photo(camera,"01-Three-student-portraits");
  var main=figures[1];figures[0].gameObject.SetActive(false);figures[2].gameObject.SetActive(false);Aim(camera,origin+new Vector3(.48f,1.60f,1.0f),origin+new Vector3(0,1.52f,0));yield return null;Photo(camera,"02-Face-and-cloth-detail");
  main.Carrying=true;for(int t=0;t<30;t++)main.Pose(.033f);
  var hand=System.Array.Find(main.GetComponentsInChildren<Transform>(),t=>t.name=="HandL");Check(Vector3.Distance(hand.position,origin+new Vector3(.19f,1.04f,.31f)*main.BodyScale)<.025f,"Carrying wrist reaches the model support position");Aim(camera,origin+new Vector3(.8f,1.1f,2.8f),origin+Vector3.up*.95f);yield return null;Photo(camera,"03-Carrying-the-model");
  bool finite=true;
  main.Carrying=false;main.Walking=true;
  for(int t=0;t<120;t++){
   main.transform.position+=Vector3.forward*DesignStudent.WalkSpeed*.016f;main.Pose(.016f);
   foreach(var r in main.GetComponentsInChildren<SkinnedMeshRenderer>()){
    var b=new Mesh();r.BakeMesh(b);var bounds=b.bounds;finite&=!float.IsNaN(bounds.center.x)&&bounds.size.magnitude<4;Destroy(b);
   }
   if(t==30||t==38||t==46){Aim(camera,main.transform.position+new Vector3(1.6f,1.15f,2.9f),main.transform.position+Vector3.up*.99f);yield return null;Photo(camera,"04-Walking-deformation-"+t);}
  }
  Check(finite,"Moving skin remains finite and within human-scale bounds over the gait cycle");
  main.Walking=false;main.transform.position=origin;main.Hurt();main.Carrying=false;for(int t=0;t<45;t++)main.Pose(.033f);Aim(camera,origin+new Vector3(.45f,1.6f,1.25f),origin+new Vector3(0,1.44f,.05f));yield return null;Photo(camera,"05-Conforming-injury");
  Check(main.Injured&&main.Recoil<.01f,"Injury persists after the short impact recoil finishes");
  var guardingHand=System.Array.Find(main.GetComponentsInChildren<Transform>(),t=>t.name=="HandR");
  Check(guardingHand.position.y<main.Head.position.y+.03f&&Vector3.Distance(guardingHand.position,main.Head.position)<.23f,"Injured hand follows the lowered cheek without lifting above the head");
  var guardingKnuckle=System.Array.Find(main.GetComponentsInChildren<Transform>(),t=>t.name=="Finger31R");
  Check(guardingKnuckle.position.y<main.Head.position.y+.04f&&Vector3.Distance(guardingKnuckle.position,main.Head.position)<.20f,"Guarding palm and knuckles stay beside the cheek instead of rising into a raised-hand pose");
  main.Walking=true;for(int t=0;t<80;t++){main.transform.position+=Vector3.forward*DesignStudent.InjuredSpeed*.016f;main.Pose(.016f);if(t==40||t==48){Aim(camera,main.transform.position+new Vector3(1.6f,1.15f,2.9f),main.transform.position+Vector3.up*.99f);yield return null;Photo(camera,"05-Injured-walk-"+t);}}main.Walking=false;
  bool blink=false;for(int t=0;t<600;t++){main.Pose(.016f);blink|=main.BlinkWeight>50;}Check(blink,"A living portrait blinks through the eyelid blendshape");
  var face=main.Head.position;main.PoseShock=1;main.Pose(.1f);Check(main.Head.position.y<face.y-.15f,"Critique folds the connected spine and lowers the actual face target");
  Aim(camera,origin+new Vector3(1.2f,1.6f,1.5f),origin+new Vector3(0,1.15f,.3f));yield return null;Photo(camera,"06-Impact-pose");
  foreach(var s in figures)Destroy(s.gameObject);Destroy(camera.gameObject);
  g.eye.transform.position=new Vector3(5.4f,1.6f,-5.7f);g.eye.transform.LookAt(new Vector3(5.4f,1.3f,-7.8f));yield return null;yield return null;Photo(g.eye,"07-Classmates-in-the-room");
  report.Add("DONE");File.WriteAllLines(Out+"/results.txt",report);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
