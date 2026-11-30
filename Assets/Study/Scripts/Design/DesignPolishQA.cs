#if UNITY_EDITOR
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;
public sealed class DesignPolishQA:MonoBehaviour {
 const string Out="Character-review-2026-11-18/Integration";readonly List<string> results=new List<string>();DesignPrototype g;
 void Check(bool ok,string text){results.Add((ok?"PASS ":"FAIL ")+text);File.WriteAllLines(Out+"/results.txt",results);}
 IEnumerator Shot(string name){yield return null;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Out+"/"+name+".png",t.EncodeToPNG());Destroy(t);}
 void Place(Vector3 at){g.player.enabled=false;g.player.transform.position=at;g.player.enabled=true;Physics.SyncTransforms();}
 bool Use(string id){var item=g.tasks.Find(id);Place(item.Position+Vector3.back*1.15f-Vector3.up*item.Position.y);g.eye.transform.LookAt(item.Position);g.tasks.UpdateFocus();return g.tasks.TryUse(id);}
 IEnumerator Start(){
  Directory.CreateDirectory(Out);DontDestroyOnLoad(gameObject);Application.runInBackground=true;yield return null;
  var cover=FindFirstObjectByType<StudyGame>();cover.automation=true;yield return Shot("01-Compact-cover");
  Check(StudyFrontEnd.CoverTitleRect.width<=350&&StudyFrontEnd.CoverTitleRect.x<60&&StudyFrontEnd.CoverTitleRect.y<40,"Cover title is compact and anchored in the upper-left corner");
  g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;
  Check(System.Array.TrueForAll(g.GetComponentsInChildren<TextMesh>(),t=>!t.gameObject.activeInHierarchy),"No active world-space tutorial or Office Hours lettering remains");
  bool plaques=false;foreach(var t in g.GetComponentsInChildren<Transform>())plaques|=t.name.StartsWith("Mounted sign / ")||t.name=="Office sign mounting board";Check(!plaques,"Removed words do not leave mounted sign plates behind");
  g.guide.SetNotebook(true);yield return Shot("02-Aged-notebook");
  Check(DesignVisualGuide.MapHint.Contains("Red dot")&&DesignVisualGuide.MapHint.Contains("symbols"),"One short notebook legend explains location and matching symbols");g.guide.SetNotebook(false);
  for(int i=0;i<3;i++){var s=g.classroom.Students[i];Check(s.Head.position.y-s.transform.position.y>1.60f&&s.Head.position.y-s.transform.position.y<1.85f,"Student "+i+" face height reads as an adult beside the 1.6 m player eye");}
  g.eye.transform.position=new Vector3(5.4f,1.6f,-4.8f);g.eye.transform.LookAt(new Vector3(5.4f,1.0f,-7.8f));yield return Shot("03-Classmate-scale");g.eye.transform.localPosition=Vector3.up*1.6f;
  // Slower natural gait must still reach critique and walk home after injury.
  Place(new Vector3(0,0,-10));g.teacher.mode=DesignSpider.Mode.OfficeWork;bool started=g.classroom.StartNextCritique();
  for(int i=0;i<2200&&(g.classroom.CritiquesCompleted==0||g.classroom.State!=DesignClassroom.Beat.Waiting);i++)g.classroom.Tick(.04f);
  Check(started&&g.classroom.CritiquesCompleted==1&&g.classroom.Impacts==2&&g.classroom.State==DesignClassroom.Beat.Waiting,"The adjusted healthy and injured walking speeds complete a full critique and return route");
  // Real travel drives footsteps; standing and blocked movement cannot restart them.
  Place(new Vector3(-4,0,-8));yield return null;int before=g.soundscape.PlayerStepStarts;
  for(int i=0;i<100;i++){g.player.Move(Vector3.forward*.035f);yield return null;}
  int after=g.soundscape.PlayerStepStarts;Check(after>before&&after-before<=3,"Walking produces bounded travel-driven footfalls");
  yield return new WaitForSeconds(.5f);Check(g.soundscape.PlayerStepStarts==after,"Standing still produces no extra player footsteps");
  g.Pause();yield return null;before=g.soundscape.PlayerStepStarts;Place(new Vector3(0,0,-8));yield return null;Check(g.soundscape.PlayerStepStarts==before,"Moving a paused fixture cannot trigger player footsteps");g.Resume();
  // Finish the actual independent tasks, rather than forcing a victory screen.
  bool complete=Use("inspect")&&Use("glue")&&Use("clamp")&&Use("base")&&Use("board");Use("cutter");g.tasks.ReadInput(false,true,2.5f);complete&=Use("facade")&&Use("sketch A")&&Use("sketch B")&&Use("printer");g.tasks.Tick(8.1f);complete&=Use("printer")&&Use("display");g.guide.SetNotebook(false);
  Check(complete&&g.tasks.AllComplete,"All three independent repairs still finish with the refined presentation");
  g.teacher.transform.position=new Vector3(6,4.7f,-6);g.teacher.RefreshArtPose();g.teacher.mode=DesignSpider.Mode.Chase;
  Use("inspect");g.teacher.enabled=true;g.classroom.enabled=true;
  Check(g.phase==DesignPrototype.Phase.Complete&&g.dismissal.Active&&!g.dismissal.MenuReady,"Submission starts an in-room ending and disarms gameplay before revealing a menu");
  g.Catch();Check(g.phase==DesignPrototype.Phase.Complete,"A completed assignment cannot be overwritten by a late capture");
  yield return new WaitForSeconds(.45f);yield return Shot("04-Dismissal-before-mark");
  Check(!g.dismissal.MarkVisible&&!g.dismissal.MenuReady,"The scene holds briefly before the grading mark appears");
  yield return new WaitForSeconds(1.3f);Check(g.dismissal.MarkVisible,"A physical red approval mark appears on the submitted work");yield return Shot("05-Red-pencil-mark");
  yield return new WaitForSeconds(2.6f);Check(g.dismissal.LightAmount>.95f&&!g.dismissal.MenuReady,"Studio lighting returns in stages while the room remains visible");yield return Shot("06-Lights-return");
  float deadline=Time.time+14;while(!g.dismissal.MenuReady&&Time.time<deadline)yield return null;
  Check(g.teacher.DismissalHome,"The professor returns through a real doorway to his office");
  Check(g.dismissal.MenuReady&&g.soundscape.DismissalCueStarts==4,"End menu follows the scene with one pencil cue and three light relays");yield return Shot("07-Filed-menu");
  int cues=g.soundscape.DismissalCueStarts;g.Accept();yield return new WaitForSeconds(.25f);Check(g.soundscape.DismissalCueStarts==cues,"Repeated acceptance cannot replay the ending or its cues");
  g.ReturnToMenu();yield return new WaitForSeconds(.7f);var next=FindFirstObjectByType<StudyGame>();Check(next&&next.phase==StudyGame.Phase.Title,"Returning from the finished scene restores the cover");
  results.Add("DONE");File.WriteAllLines(Out+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
