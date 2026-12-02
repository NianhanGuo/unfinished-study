#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

// Integration check: paused navigation must stay audible without restarting play
// or creating overlapping UI voices, in both independently loaded chapters.
public sealed class StudyUIAudioQA : MonoBehaviour {
 const string Output="UIAudioQA-output";
 readonly List<string> results=new List<string>();
 float savedVolume;
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
 static void Launch(){if(!File.Exists("UIAudioQA.request"))return;File.Delete("UIAudioQA.request");new GameObject("UI audio checks").AddComponent<StudyUIAudioQA>();}
 void Check(bool ok,string message){results.Add((ok?"PASS ":"FAIL ")+message);File.WriteAllLines(Output+"/results.txt",results);}
 AudioSource Voice(){var o=GameObject.Find("UI / feedback");return o?o.GetComponent<AudioSource>():null;}
 IEnumerator Paper(StudyPauseMenu menu,string chapter){
  yield return new WaitForSecondsRealtime(.12f);menu.Activate(2);yield return null;
  var voice=Voice();Check(menu.NotesOpen&&voice&&voice.isPlaying&&voice.clip.name=="PaperOpen",chapter+": notebook opens with the replacement paper recording");
  Check(voice&&voice.ignoreListenerPause&&!voice.ignoreListenerVolume&&voice.spatialBlend==0,chapter+": UI voice bypasses pause, but respects master volume");
  yield return new WaitForSecondsRealtime(.15f);bool back=menu.Back();yield return null;
  Check(back&&!menu.NotesOpen&&voice.isPlaying&&voice.clip.name=="PaperClose",chapter+": shared Back/ESC route closes with soft paper, not generic back cue");
  yield return new WaitForSecondsRealtime(.15f);menu.Activate(1);yield return null;
  Check(menu.ControlsOpen&&voice.clip.name=="PaperOpen",chapter+": controls/instructions use the same soft opening cue");
  yield return new WaitForSecondsRealtime(.15f);menu.Back();yield return null;
  Check(!menu.ControlsOpen&&voice.clip.name=="PaperClose",chapter+": controls close with the same soft closing cue");
  yield return new WaitForSecondsRealtime(.15f);float paperVolume=voice.volume;StudyUISound.Play("CLICK");yield return null;
  Check(voice.clip.name=="Click"&&voice.volume>paperVolume&&voice.volume>=.4f,chapter+": ordinary button feedback is stronger than paper");
 }
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Directory.CreateDirectory(Output);savedVolume=AudioListener.volume;Application.runInBackground=true;
  yield return new WaitForSecondsRealtime(.5f);var g=FindFirstObjectByType<StudyGame>();g.automation=true;g.StartStudy();g.Pause();float elapsed=g.elapsed;
  yield return Paper(g.pauseMenu,"Drawing");Check(g.phase==StudyGame.Phase.Paused&&g.elapsed==elapsed,"Drawing stays paused throughout instruction navigation");var voice=Voice();
  var d=DesignPrototype.Launch();d.automation=true;yield return new WaitForSecondsRealtime(.5f);d.Begin();d.Pause();elapsed=d.elapsed;
  yield return Paper(d.pauseMenu,"Design");Check(d.phase==DesignPrototype.Phase.Paused&&d.elapsed==elapsed,"Design stays paused throughout instruction navigation");
  Check(Voice()==voice,"The same UI voice survives the chapter switch");
  for(int i=0;i<100;i++)StudyUISound.Play("CLICK");int voices=0;foreach(var a in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))if(a.gameObject.name=="UI / feedback")voices++;
  Check(voices==1,"Rapid input never creates stacked UI sources");
  Check(Mathf.Approximately(AudioListener.volume,savedVolume),"Master volume is unchanged by opening and closing instructions");
  foreach(string name in new[]{"PaperOpen","PaperClose"}){var clip=Resources.Load<AudioClip>("UIAudio/"+name);var data=new float[clip.samples*clip.channels];bool readable=clip.GetData(data,0);float peak=0;foreach(float f in data)peak=Mathf.Max(peak,Mathf.Abs(f));Check(readable&&clip.length<.5f&&peak<.55f,name+": short, preloaded PCM has safe peak headroom");}
  d.ReturnToMenu();yield return new WaitForSecondsRealtime(.4f);results.Add("DONE — automated state/audio configuration checks; no claim of human listening.");File.WriteAllLines(Output+"/results.txt",results);EditorApplication.isPlaying=false;
 }
}
#endif
