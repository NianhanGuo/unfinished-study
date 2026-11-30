#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public sealed class StudyOnboardingQA:MonoBehaviour {
 const string Out="Onboarding-review-2026-11-29";readonly List<string> results=new List<string>();
 void Check(bool ok,string label){results.Add((ok?"PASS ":"FAIL ")+label);File.WriteAllLines(Out+"/results.txt",results);}
 void Size(int width,int height){
  var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.GameViewSizes");var single=typeof(ScriptableSingleton<>).MakeGenericType(type);var sizes=single.GetProperty("instance").GetValue(null);var group=type.GetMethod("GetGroup").Invoke(sizes,new object[]{GameViewSizeGroupType.Standalone});
  var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kind=assembly.GetType("UnityEditor.GameViewSizeType");var ctor=sizeType.GetConstructor(flags,null,new[]{kind,typeof(int),typeof(int),typeof(string)},null);var size=ctor.Invoke(new object[]{System.Enum.ToObject(kind,1),width,height,"Briefing review "+width+"x"+height});group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",flags).SetValue(view,count-1);view.Focus();
 }
 IEnumerator Shot(string label){yield return null;yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Out+"/"+label+".png",t.EncodeToPNG());Destroy(t);}
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Out);yield return null;Size(1440,900);
  Check(StudyNoteLettering.Ready&&Resources.Load<Texture2D>("UI/NoteHandwriting").width==1161,"All 42 handwritten note glyphs load at their original resolution");
  var g=FindFirstObjectByType<StudyGame>();g.automation=true;g.Enter();var position=g.skeletons[0].transform.position;var player=g.body.transform.position;float time=g.elapsed;yield return new WaitForSeconds(.5f);
  Check(g.phase==StudyGame.Phase.Reading&&g.elapsed==time&&g.skeletons[0].transform.position==position&&g.body.transform.position==player,"Drawing briefing waits for acknowledgement with player, clock and skeletons frozen");
  Check(!g.board.gameObject.activeSelf&&!g.intro.Visible,"The readable briefing is not obscured by the physical board or old note");
  yield return Shot("01-Drawing-note-16x10");Size(1920,1080);yield return Shot("02-Drawing-note-16x9");Size(1024,768);yield return Shot("03-Drawing-note-4x3");Size(1440,900);
  g.FoldNote();Check(g.phase==StudyGame.Phase.Entering&&g.intro.Visible,"Acknowledging Drawing starts the existing physical paper-fold transition");yield return new WaitForSeconds(StudyIntro.Duration+.3f);
  Check(g.phase==StudyGame.Phase.Playing&&g.board.gameObject.activeSelf,"Drawing starts only after acknowledgement and the paper transition");
  g.Pause();g.pauseMenu.ShowAssignmentNote();time=g.elapsed;yield return new WaitForSeconds(.25f);yield return Shot("04-Drawing-note-from-pause");
  Check(g.pauseMenu.NotesOpen&&g.phase==StudyGame.Phase.Paused&&g.elapsed==time,"Rereading the Drawing note preserves pause and progress");
  Check(g.pauseMenu.Back()&&!g.pauseMenu.NotesOpen&&g.phase==StudyGame.Phase.Paused,"Closing the Drawing note returns to the paused menu");g.StartStudy();
  var d=DesignPrototype.Launch();d.automation=true;yield return null;position=d.teacher.transform.position;time=d.elapsed;yield return new WaitForSeconds(.5f);
  Check(d.phase==DesignPrototype.Phase.Brief&&d.elapsed==time&&d.teacher.transform.position==position&&!d.roundsStarted,"Design briefing keeps the professor and patrol timer inactive");
  yield return Shot("05-Design-note-16x10");Size(1920,1080);yield return Shot("06-Design-note-16x9");Size(1024,768);yield return Shot("07-Design-note-4x3");Size(1440,900);
  d.Begin();yield return null;Check(d.phase==DesignPrototype.Phase.Playing&&Vector3.Distance(d.eye.transform.localPosition,Vector3.up*1.6f)<.01f,"Design acknowledgement restores the playable eye pose");
  d.Pause();d.pauseMenu.ShowAssignmentNote();time=d.elapsed;yield return new WaitForSeconds(.25f);yield return Shot("08-Design-note-from-pause");
  Check(d.pauseMenu.NotesOpen&&d.phase==DesignPrototype.Phase.Paused&&d.elapsed==time&&d.soundscape.Suspended,"Design note remains paused with sound and director suspended");
  Check(d.pauseMenu.Back()&&d.phase==DesignPrototype.Phase.Paused,"Closing the Design note returns to the paused menu");yield return Shot("09-Pause-with-note-entry");
  d.Resume();Check(d.phase==DesignPrototype.Phase.Playing&&!d.pauseMenu.NotesOpen,"Resume clears the note state and restores Design play");d.ReturnToMenu();yield return new WaitForSeconds(.5f);
  Check(FindFirstObjectByType<StudyGame>().phase==StudyGame.Phase.Title,"Returning from Design retains the normal title flow");results.Add("DONE");File.WriteAllLines(Out+"/results.txt",results);EditorApplication.isPlaying=false;
 }
}
#endif
