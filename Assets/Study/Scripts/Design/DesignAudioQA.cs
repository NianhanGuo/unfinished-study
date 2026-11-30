#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public sealed class DesignAudioQA:MonoBehaviour {
 readonly List<string> result=new List<string>();const string Output="DesignAudioQA-output";
 void Check(bool ok,string label){result.Add((ok?"PASS ":"FAIL ")+label);File.WriteAllLines(Output+"/results.txt",result);}
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Output);yield return null;
  var g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;
  g.player.enabled=false;g.player.transform.position=new Vector3(0,0,7);g.player.enabled=true;
  var sources=g.soundscape.GetComponentsInChildren<AudioSource>();
  var voice=System.Array.Find(sources,s=>s.name=="Professor / state cue at head");
  var throat=g.soundscape.GrowlSource;
  Check(throat&&g.soundscape.LoadedClips==40,"Recorded voices, natural movement and dismissal cues preload alongside the room library");
  var rain=System.Array.Find(sources,s=>s.name=="Window / rain on old glass");
  yield return new WaitForSeconds(.5f);
  Check(rain&&rain.isPlaying&&rain.clip.length>20&&rain.spatialBlend==1,"Recorded rain loops from the spatial window source");
  var pen=System.Array.Find(sources,s=>s.name=="Office / grading pen");var penFilter=pen.GetComponent<AudioLowPassFilter>();
  g.player.enabled=false;g.player.transform.position=new Vector3(0,0,5);g.player.enabled=true;
  yield return new WaitForSeconds(.7f);Check(pen.isPlaying&&penFilter.cutoffFrequency>17000,"Grading is clear with an unobstructed path inside the office");
  g.player.enabled=false;g.player.transform.position=new Vector3(0,0,0);g.player.enabled=true;
  yield return new WaitForSeconds(.7f);Check(pen.isPlaying&&penFilter.cutoffFrequency<2200,"The actual office partition muffles grading without stopping it");
  g.player.enabled=false;g.player.transform.position=new Vector3(0,0,5);g.player.enabled=true;
  yield return new WaitForSeconds(.7f);Check(penFilter.cutoffFrequency>17000,"Office sound opens smoothly again after passing the doorway");
  foreach(var mode in new[]{DesignSpider.Mode.Warning,DesignSpider.Mode.Chase,DesignSpider.Mode.Search,DesignSpider.Mode.Probe,DesignSpider.Mode.Recover}){
   g.teacher.mode=mode;yield return null;yield return new WaitForEndOfFrame();
   Check(g.soundscape.LastTeacherCue==mode.ToString()&&voice.isPlaying&&Vector3.Distance(voice.transform.position,g.teacher.head.position)<.001f,mode+" cue plays at the actual professor head");
  }
  Check(throat.isPlaying&&g.soundscape.LastGrowl=="GrowlRecover","Recover replaces the prior growl on the single throat source");
  int beforeGrowls=g.soundscape.GrowlStarts;g.teacher.mode=DesignSpider.Mode.Chase;yield return null;yield return new WaitForEndOfFrame();
  Check(g.soundscape.GrowlStarts==beforeGrowls+1&&g.soundscape.LastGrowl=="GrowlDiscover"&&Vector3.Distance(throat.transform.position,g.teacher.head.position)<.001f,"Discovery growl starts once at the moving head");
  yield return new WaitForSeconds(.25f);Check(g.soundscape.GrowlStarts==beforeGrowls+1,"Stable chase does not retrigger the discovery voice every frame");
  g.phase=DesignPrototype.Phase.Paused;yield return null;yield return new WaitForEndOfFrame();float voiceTime=throat.time;yield return new WaitForSeconds(.3f);
  Check(!throat.isPlaying&&Mathf.Abs(throat.time-voiceTime)<.01f,"Pause freezes the active throat performance");
  g.phase=DesignPrototype.Phase.Playing;yield return null;yield return new WaitForEndOfFrame();Check(throat.isPlaying,"Resume continues the paused throat performance");
  yield return new WaitForSeconds(7.4f);Check(g.soundscape.GrowlStarts>=beforeGrowls+2&&(g.soundscape.LastGrowl=="GrowlChaseA"||g.soundscape.LastGrowl=="GrowlChaseB"),"Sustained pursuit adds a spaced chase variant");
  g.teacher.mode=DesignSpider.Mode.OfficeWork;yield return null;yield return new WaitForEndOfFrame();Check(!throat.isPlaying,"Quiet grading stops the threatening voice");
  g.teacher.mode=DesignSpider.Mode.Chase;float peak=0;var samples=new float[2048];
  for(int i=0;i<60;i++){yield return null;AudioListener.GetOutputData(samples,0);foreach(var v in samples)peak=Mathf.Max(peak,Mathf.Abs(v));}
  Check(peak>.00001f&&peak<.98f,"Sampled close-range chase listener output has signal and headroom; peak="+peak.ToString("F5"));
  g.teacher.transform.position=new Vector3(6,4.7f,-8);g.teacher.mode=DesignSpider.Mode.Patrol;g.teacher.RefreshArtPose();
  for(int i=0;i<40;i++){g.teacher.transform.position+=Vector3.forward*.05f;g.teacher.AnimatePose(.025f);yield return null;}
  var crawler=System.Array.Find(sources,s=>s.name=="Professor / ceiling grip");
  Check(g.teacher.FootfallCount>0&&crawler&&Vector3.Distance(crawler.transform.position,g.teacher.LastFootfallPosition)<.001f,"Crawling emitter stays at the latest physical footfall between steps");
  // A new critique triggers one local chair movement; invalid repeats and
  // paused scene logic must not make additional chair sounds.
  g.classroom.enabled=false;g.teacher.mode=DesignSpider.Mode.OfficeWork;
  var chair=System.Array.Find(sources,s=>s.name=="Workstation / completed action");
  Check(g.classroom.StartNextCritique()&&g.soundscape.LastWorkCue=="Chair"&&chair.isPlaying&&Vector3.Distance(chair.transform.position,g.classroom.Students[0].transform.position+Vector3.up*.35f)<.001f,"Leaving the desk plays a spatial chair nudge at the actual classmate");
  Check(!g.classroom.StartNextCritique(),"An active critique cannot retrigger the chair gesture");
  g.phase=DesignPrototype.Phase.Paused;yield return null;yield return new WaitForEndOfFrame();float chairTime=chair.time;
  yield return new WaitForSeconds(.15f);Check(Mathf.Abs(chair.time-chairTime)<.01f&&!g.classroom.StartNextCritique(),"Pause freezes the chair gesture and prevents a new critique");
  Check(System.Array.TrueForAll(sources,s=>!s.isPlaying),"Pause stops output from every scene-owned source");
  g.phase=DesignPrototype.Phase.Playing;yield return new WaitForSeconds(.2f);Check(rain.isPlaying,"Resuming restores the ambient loop");
  g.phase=DesignPrototype.Phase.Complete;yield return null;yield return new WaitForEndOfFrame();
  Check(System.Array.TrueForAll(sources,s=>!s.isPlaying||s.name=="Room / electrical hum"||s.name=="Window / rain on old glass"||s.name=="Assignment / outcome"),"Submission removes professor and work sounds");
  g.phase=DesignPrototype.Phase.Caught;yield return null;yield return new WaitForEndOfFrame();Check(System.Array.TrueForAll(sources,s=>!s.isPlaying),"Capture hands the mix to the separate jump-scare system");
  result.Add("DONE");File.WriteAllLines(Output+"/results.txt",result);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
