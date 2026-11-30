#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Controlled runtime checks; images are staged review views, not a user playthrough.
public sealed class StudyPlaytestQA:MonoBehaviour {
 const string Output="Character-review-2026-11-15/Gameplay";
 readonly List<string> results=new List<string>();DesignPrototype g;
 void Check(bool ok,string message){results.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Output+"/results.txt",results);}
 void Place(Vector3 position){g.player.enabled=false;g.player.transform.position=position;g.player.enabled=true;g.eye.transform.localPosition=Vector3.up*1.6f;Physics.SyncTransforms();}
 IEnumerator Shot(string name){yield return new WaitForEndOfFrame();while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());Destroy(t);}
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Output);yield return null;
  var drawing=FindFirstObjectByType<StudyGame>();drawing.automation=true;
  Check(drawing.frontEnd.HasHandwrittenTitle,"Handwritten title texture loads on the live cover");yield return Shot("01-Handwritten-cover");
  drawing.StartStudy();drawing.hasDrawn=true;foreach(var enemy in drawing.skeletons)enemy.enabled=false;
  drawing.body.enabled=false;drawing.body.transform.position=new Vector3(0,0,-5);drawing.body.enabled=true;
  var skeleton=drawing.skeletons[0];skeleton.transform.position=new Vector3(0,0,-6.03f);skeleton.enabled=true;drawing.AimAt(skeleton.skull.position);Physics.SyncTransforms();
  yield return new WaitForSeconds(.35f);Check(drawing.phase==StudyGame.Phase.Playing&&skeleton.frozen,"Light still prevents capture at the wider contact distance");
  Check(skeleton.WheelVolume<.001f,"Illuminated stationary skeleton has no rolling loop output");
  drawing.AimAt(drawing.eye.transform.position+Vector3.forward*4);
  var blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);blocker.layer=8;blocker.transform.position=new Vector3(0,1,-5.5f);blocker.transform.localScale=new Vector3(2,2,.15f);Physics.SyncTransforms();
  yield return new WaitForSeconds(.30f);Check(drawing.phase==StudyGame.Phase.Playing,"Wider skeleton contact does not capture through solid cover");
  Destroy(blocker);skeleton.transform.position=new Vector3(0,0,-6.03f);yield return null;Physics.SyncTransforms();yield return new WaitForSeconds(.3f);
  Check(drawing.phase==StudyGame.Phase.Lost&&drawing.jumpscare.Triggered,"Unlit skeleton at 1.03 metres captures before mesh overlap");
  g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;
  Check(g.guide.DiagramTags==11&&g.guide.VisibleNeedRings==3,"Physical diagrams and three incomplete repair marks exist");
  int teachingWords=0;foreach(var text in g.GetComponentsInChildren<TextMesh>())if(text.gameObject.activeInHierarchy&&text.text!="OFFICE HOURS"&&text.text!="MATERIALS"&&text.text!="RETURN BORROWED TOOLS")teachingWords++;
  Check(teachingWords==0,"No floating task or tutorial words remain in the room");
  Place(new Vector3(-2,0,-6));g.eye.transform.LookAt(DesignPrototype.ModelTable+Vector3.up*1.3f);yield return Shot("02-Model-guidance");
  g.guide.SetNotebook(true);Check(g.guide.NotebookOpen,"Sketchbook opens during play");yield return Shot("03-Visual-sketchbook");
  g.phase=DesignPrototype.Phase.Paused;yield return null;Check(!g.guide.NotebookOpen,"Sketchbook closes when play is paused");g.phase=DesignPrototype.Phase.Playing;
  Place(new Vector3(-7,0,5));g.teacher.head.rotation=Quaternion.LookRotation(g.eye.transform.position-g.teacher.head.position);Check(g.teacher.SeesPlayer(),"Visible head can detect an exposed office corner independently of body heading");
  Place(new Vector3(0,0,-5));g.teacher.head.rotation=Quaternion.LookRotation(g.eye.transform.position-g.teacher.head.position);Check(!g.teacher.SeesPlayer(),"Partition still blocks professor sight when his head faces the player");
  g.teacher.RefreshArtPose();g.teacher.Tick(8.5f);Check(g.teacher.OfficeScanning&&!g.teacher.IsGrading,"Periodic office scan suspends grading");yield return new WaitForSeconds(.15f);
  var pen=System.Array.Find(g.soundscape.GetComponentsInChildren<AudioSource>(),s=>s.name=="Office / grading pen");Check(pen&&!pen.isPlaying,"Scan warning is accompanied by the pen falling silent");
  g.teacher.Tick(3);g.teacher.RefreshArtPose();Place(new Vector3(0,0,-9));
  bool routeClear=true,continuous=true;int routeFailures=0;bool capturedImpact=false;
  for(int studentIndex=0;studentIndex<3;studentIndex++){
   g.elapsed=0;g.teacher.mode=DesignSpider.Mode.OfficeWork;g.teacher.RefreshArtPose();
   Check(g.classroom.StartNextCritique(),"Classmate "+(studentIndex+1)+" begins an independent critique turn");
   int steps=0;
   while(g.classroom.State!=DesignClassroom.Beat.Waiting&&steps++<2500){
    var student=g.classroom.Students[studentIndex];Vector3 previous=student.transform.position;
    g.classroom.Tick(.05f);g.teacher.SendMessage("Animate");Physics.SyncTransforms();
    continuous&=Vector3.Distance(previous,student.transform.position)<.101f;
    bool clear=!Physics.CheckCapsule(student.transform.position+Vector3.up*.3f,student.transform.position+Vector3.up*1.5f,.20f,DesignPrototype.SolidMask);
    if(!clear){routeClear=false;if(routeFailures++<5)results.Add("ROUTE CONTACT "+studentIndex+" "+student.transform.position.ToString("F2"));}
    if(studentIndex==0&&g.classroom.State==DesignClassroom.Beat.Critique&&g.classroom.BeatTime>3.25f&&!capturedImpact){
     capturedImpact=true;g.eye.transform.position=new Vector3(-3.1f,1.65f,5.7f);g.eye.transform.LookAt(new Vector3(-.7f,1.7f,7));
     // Settle the real pose renderer without advancing the critique timeline.
     for(int frame=0;frame<12;frame++){g.teacher.SendMessage("Animate");yield return null;}
     yield return Shot("04-Critique-impact");Place(new Vector3(0,0,-9));
     float before=g.classroom.BeatTime;g.phase=DesignPrototype.Phase.Paused;g.classroom.Tick(10);Check(g.classroom.BeatTime==before,"Pause preserves a critique event's timing");g.phase=DesignPrototype.Phase.Playing;
    }
    if(steps%20==0)yield return null;
   }
   Check(g.classroom.CritiquesCompleted==studentIndex+1&&g.classroom.Students[studentIndex].Injured,"Classmate "+(studentIndex+1)+" returns with persistent injury after critique");
  }
  Check(routeClear,"All three classmate round trips avoid solid furniture and walls");Check(continuous,"Classmate routes move continuously without teleporting");
  Check(g.classroom.Impacts==6,"Three critique turns produce exactly two injury impacts each");Check(!g.teacher.CritiqueFocus&&!g.classroom.HoldsProfessor,"Finished critique releases the professor for normal patrol");
  Check(!g.classroom.StartNextCritique(),"Completed classmate turns do not loop indefinitely");
  g.eye.transform.position=new Vector3(5.3f,1.65f,-5.6f);g.eye.transform.LookAt(new Vector3(5.2f,1.45f,-7.8f));yield return Shot("05-Injured-classmates");
  g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;Place(new Vector3(0,0,-9));
  g.classroom.StartNextCritique();for(int i=0;i<100;i++)g.classroom.Tick(.05f);g.teacher.ForceChase();g.classroom.Tick(.05f);
  Check(g.classroom.State==DesignClassroom.Beat.WalkingBack&&!g.classroom.HoldsProfessor,"Player detection interrupts the classmate approach and releases a chase");
  Check(g.classroom.Impacts==0&&g.classroom.CritiquesCompleted==0,"An interrupted approach does not fake injury or consume a critique turn");
  Check(g.phase==DesignPrototype.Phase.Playing&&!g.teacher.CritiqueFocus,"Player remains in active gameplay during interruption");
  results.Add("DONE");File.WriteAllLines(Output+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
