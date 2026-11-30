#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class StudyJumpscareQA:MonoBehaviour {
 const string Output="JumpscareQA-output";
 readonly List<string> results=new List<string>();
 void Check(bool ok,string label){results.Add((ok?"PASS ":"FAIL ")+label);File.WriteAllLines(Output+"/results.txt",results);}
 IEnumerator Shot(string name){
  yield return new WaitForEndOfFrame();
  // Editor-only asynchronous variants otherwise photograph Unity's cyan placeholder.
  float deadline=Time.realtimeSinceStartup+15;while(UnityEditor.ShaderUtil.anythingCompiling&&Time.realtimeSinceStartup<deadline)yield return null;
  yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());Destroy(t);
 }
 IEnumerator Portrait(StudyJumpscare scare,string label){
  scare.enabled=false;
  Check(scare.AudioReady&&scare.PortraitMeshes>0,label+" has resident audio and actual attacker meshes");
  scare.Tick(Mathf.Max(0,.14f-scare.Age));
  Check(scare.SoundStarts==1,label+" starts exactly one stinger at impact");
  Check(scare.ImpactSource.isPlaying&&scare.ImpactSource.clip.loadState==AudioDataLoadState.Loaded,label+" actually plays the preloaded stinger");
  bool quiet=true;foreach(var source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))if(source!=scare.ImpactSource&&source.isPlaying&&source.volume>.001f)quiet=false;
  Check(quiet,label+" has no competing room or chase audio");
  yield return Shot(label+"-01-impact");
  scare.Tick(.20f);yield return Shot(label+"-02-close");
  Check(scare.Active&&scare.PortraitCamera.enabled,label+" holds the close-up before the failure menu");
  float firstDistance=scare.FaceDistance;
  if(scare.Style==StudyJumpscare.Kind.Skeleton)Check(scare.JawAngle>40,label+" hinges the mandible and lower teeth open for the scream");
  scare.Tick(.45f);yield return Shot(label+"-03-hold");
  if(scare.Style==StudyJumpscare.Kind.Skeleton)Check(scare.FaceDistance<firstDistance-.12f&&scare.JawAngle<35,label+" follows the jaw snap with a closer bite");
  Check(scare.SoundStarts==1,label+" does not retrigger audio while holding");
  scare.Tick(1);Check(!scare.Active&&!scare.PortraitCamera.enabled,label+" releases the camera after the scare");
  yield return new WaitForSeconds(1.9f);yield return Shot(label+"-04-result");
 }
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Output);
  for(int index=0;index<2;index++){
   if(index>0){SceneManager.LoadScene("Studio");yield return new WaitForSeconds(.5f);}
   var g=FindFirstObjectByType<StudyGame>();g.automation=true;g.StartStudy();g.hasDrawn=true;
   Check(!g.jumpscare.Triggered,"Drawing "+index+" starts without a scare");
   foreach(var s in g.skeletons)s.enabled=false;
   var attacker=g.skeletons[index];attacker.transform.position=g.body.transform.position-g.body.transform.forward*.5f;attacker.enabled=true;
   if(index==0){var info=new List<string>();foreach(var mesh in attacker.skull.GetComponentsInChildren<MeshFilter>())info.Add(mesh.name+" / "+mesh.sharedMesh.name+" / "+mesh.sharedMesh.vertexCount+" / "+(attacker.skull.worldToLocalMatrix*mesh.transform.localToWorldMatrix).ToString("F4"));File.WriteAllLines(Output+"/mesh-info.txt",info);}
   g.AimAt(g.eye.transform.position+g.body.transform.forward*5);Physics.SyncTransforms();
   float wait=0;while(g.phase==StudyGame.Phase.Playing&&wait<1){wait+=Time.deltaTime;yield return null;}
   Check(g.phase==StudyGame.Phase.Lost&&g.jumpscare.Triggered,"Skeleton "+index+" contact invokes the capture sequence");
   Check(!g.board.gameObject.activeSelf&&!g.Marking,"Drawing stops and the board clears the close-up");
   g.Finish(false,attacker);Check(g.jumpscare.Style==StudyJumpscare.Kind.Skeleton,"Repeated capture keeps the skeleton profile");
   yield return Portrait(g.jumpscare,"Skeleton-"+index);
  }
  var design=DesignPrototype.Launch();design.automation=true;yield return null;design.Begin();
  design.teacher.enabled=false;
  Check(!design.jumpscare.Triggered,"Design opens without a scare");
  // Use the real neck-probe contact path, including its collision/visibility gate.
  design.player.enabled=false;design.player.transform.position=new Vector3(0,0,-8);design.player.enabled=true;
  design.teacher.transform.position=new Vector3(0,4.7f,-8);design.teacher.transform.rotation=Quaternion.LookRotation(Vector3.back);design.teacher.RefreshArtPose();
  Physics.SyncTransforms();design.teacher.ForceChase();design.teacher.enabled=true;
  float seconds=0;while(design.phase==DesignPrototype.Phase.Playing&&seconds<5){seconds+=Time.deltaTime;yield return null;}
  Check(design.phase==DesignPrototype.Phase.Caught&&design.jumpscare.Triggered,"Professor probe contact invokes the capture sequence");
  Check(design.jumpscare.Style==StudyJumpscare.Kind.Professor,"Professor uses the suspended portrait and deeper stinger");
  design.Catch();Check(design.phase==DesignPrototype.Phase.Caught&&!design.working,"Repeated capture does not restart gameplay or work");
  yield return Portrait(design.jumpscare,"Professor");
  design.ReturnToMenu();yield return new WaitForSeconds(.6f);var fresh=FindFirstObjectByType<StudyGame>();
  Check(fresh&&!fresh.jumpscare.Triggered&&FindObjectsByType<StudyJumpscare>(FindObjectsSortMode.None).Length==1,"Scene reset removes portrait camera and starts with clean capture state");
  fresh.automation=true;fresh.StartStudy();foreach(var s in fresh.skeletons)s.enabled=false;fresh.Finish(true);yield return null;
  Check(!fresh.jumpscare.Triggered&&fresh.phase==StudyGame.Phase.Won,"Drawing victory does not trigger a scare");
  design=DesignPrototype.Launch();design.automation=true;yield return null;design.phase=DesignPrototype.Phase.Complete;yield return null;
  Check(!design.jumpscare.Triggered,"Design completion does not trigger a scare");
  results.Add("DONE");File.WriteAllLines(Output+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
