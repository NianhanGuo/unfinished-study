#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
public sealed class StudyInterfaceQA:MonoBehaviour {
 public static string Out="Character-review-2026-11-18/UI";readonly List<string> results=new List<string>();
 void Check(bool ok,string s){results.Add((ok?"PASS ":"FAIL ")+s);File.WriteAllLines(Out+"/results.txt",results);}
 IEnumerator Shot(string name){yield return null;yield return new WaitForEndOfFrame();var tex=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Out+"/"+name+".png",tex.EncodeToPNG());Destroy(tex);}
 void Size(int width,int height){
  var assembly=typeof(Editor).Assembly;var type=assembly.GetType("UnityEditor.GameViewSizes");var single=typeof(ScriptableSingleton<>).MakeGenericType(type);var sizes=single.GetProperty("instance").GetValue(null);var group=type.GetMethod("GetGroup").Invoke(sizes,new object[]{GameViewSizeGroupType.Standalone});
  var flags=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic;var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kind=assembly.GetType("UnityEditor.GameViewSizeType");var ctor=sizeType.GetConstructor(flags,null,new[]{kind,typeof(int),typeof(int),typeof(string)},null);var size=ctor.Invoke(new object[]{System.Enum.ToObject(kind,1),width,height,"UI review "+width+"x"+height});group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});int count=(int)group.GetType().GetMethod("GetTotalCount").Invoke(group,null);var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));view.GetType().GetProperty("selectedSizeIndex",flags).SetValue(view,count-1);view.Focus();
 }
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Out);yield return null;
  var g=FindFirstObjectByType<StudyGame>();g.automation=true;float volume=AudioListener.volume;Size(1440,900);
  Check(StudyInterface.Portfolio&&StudyInterface.Portfolio.width>=1400,"Generated bloodied portfolio art loads at display resolution");
  Check(StudyHandPaintedUI.Ready&&StudyLettering.Ready&&StudyHandPaintedUI.Words.width==1536&&StudyHandPaintedUI.Words.height==1024&&StudyHandPaintedUI.Controls.width==1536,"Hand-painted words, keys and all live glyphs load without non-power-of-two rescaling");
  yield return Shot("01-Cover");g.frontEnd.page=StudyFrontEnd.Page.Settings;yield return Shot("02-Settings");
  g.StartStudy();g.hasDrawn=true;yield return new WaitForSeconds(.2f);g.Pause();
  float elapsed=g.elapsed;var position=g.skeletons[0].transform.position;yield return new WaitForSeconds(.3f);
  Check(g.phase==StudyGame.Phase.Paused&&g.elapsed==elapsed&&g.skeletons[0].transform.position==position,"Drawing pause freezes the assignment clock and enemy");
  bool silent=true;foreach(var source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))silent&=!source.isPlaying;Check(silent,"Drawing pause suspends room, music, wheels and pencil");
  yield return Shot("03-Drawing-pause-16x10");g.pauseMenu.Activate(1);yield return Shot("04-Drawing-controls");
  Check(g.pauseMenu.ControlsOpen&&g.pauseMenu.Back()&&g.phase==StudyGame.Phase.Paused,"Back from controls preserves pause rather than resuming the game");
  Check(g.pauseMenu.Activate(0)==StudyPauseMenu.Command.Resume,"Resume command is available from the shared menu");g.StartStudy();yield return new WaitForSeconds(.2f);Check(g.phase==StudyGame.Phase.Playing&&g.elapsed>elapsed,"Drawing resumes simulation after pause");
  var d=DesignPrototype.Launch();d.automation=true;yield return null;yield return Shot("05-Design-entry");d.Begin();d.teacher.enabled=false;d.teacher.mode=DesignSpider.Mode.Chase;yield return new WaitForSeconds(.2f);d.Pause();float time=d.elapsed;float stamina=d.stamina;yield return new WaitForSeconds(.3f);
  Check(d.phase==DesignPrototype.Phase.Paused&&d.elapsed==time&&d.stamina==stamina&&d.soundscape.Suspended,"Design pause preserves stamina and assignment clock and suspends audio");
  yield return Shot("06-Design-pause-16x10");Size(1920,1080);yield return Shot("07-Design-pause-16x9");Size(1024,768);yield return Shot("08-Design-pause-4x3");Size(1440,900);
  d.pauseMenu.ShowControls();yield return Shot("09-Design-controls");d.pauseMenu.Back();d.Resume();yield return null;yield return new WaitForEndOfFrame();Check(d.phase==DesignPrototype.Phase.Playing&&!d.pauseMenu.ControlsOpen&&!d.soundscape.Suspended,"Design resume closes control sheet and restores sound");
  d.guide.SetNotebook(true);yield return Shot("10-Sketchbook");Size(1920,1080);yield return Shot("10b-Sketchbook-16x9");Size(1024,768);yield return Shot("10c-Sketchbook-4x3");Size(1440,900);
  Directory.CreateDirectory(Out+"/Icons");foreach(string id in new[]{"base","facade","display","glue","clamp","board","cutter","cut panel","sketch A","sketch B","printer","label","eye","pencil","book"}){File.WriteAllBytes(Out+"/Icons/"+id+".png",StudySymbols.Icon(id).EncodeToPNG());File.WriteAllBytes(Out+"/Icons/"+id+"-compact.png",StudySymbols.Icon(id,false,true).EncodeToPNG());}
  d.guide.SetNotebook(false);d.phase=DesignPrototype.Phase.Caught;yield return Shot("11-Design-failure");d.phase=DesignPrototype.Phase.Complete;d.dismissal.Begin();yield return new WaitForSeconds(4.5f);yield return Shot("12-Design-dismissal");
  d.ReturnToMenu();yield return new WaitForSeconds(.7f);var next=FindFirstObjectByType<StudyGame>();Check(next&&next.phase==StudyGame.Phase.Title&&next.frontEnd.page==StudyFrontEnd.Page.Cover,"Assignments action returns to the intact animated cover");
  Check(Mathf.Approximately(AudioListener.volume,volume),"Opening and closing menus does not silently change master volume");
  results.Add("Screenshots cover 16:10, 16:9 and 4:3. Automated state checks; no claim of manual click-through.");results.Add("DONE");File.WriteAllLines(Out+"/results.txt",results);EditorApplication.isPlaying=false;
 }
}
#endif
