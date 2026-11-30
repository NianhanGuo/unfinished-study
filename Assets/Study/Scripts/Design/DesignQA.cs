#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public class DesignQA:MonoBehaviour {
 readonly List<string> results=new List<string>();DesignPrototype g;
 const string Output="DesignQA-output";
 void Check(bool ok,string description){results.Add((ok?"PASS ":"FAIL ")+description);File.WriteAllLines(Output+"/results.txt",results);}
 void Place(Vector3 p){g.player.enabled=false;g.player.transform.position=p;g.player.enabled=true;Physics.SyncTransforms();}
 void At(string id){var i=g.tasks.Find(id);Place(new Vector3(i.Position.x,0,i.Position.z-1.15f));g.SetCrouch(false);g.moving=false;g.eye.transform.LookAt(i.Position);g.tasks.UpdateFocus();}
 bool Use(string id){At(id);return g.tasks.TryUse(id);}
 void Teacher(Vector3 p,Vector3 facing,DesignSpider.Mode mode){g.teacher.enabled=false;g.teacher.mode=mode;g.teacher.transform.position=p;g.teacher.transform.rotation=Quaternion.LookRotation(facing);g.teacher.RefreshArtPose();}
 IEnumerator Fresh(){g=DesignPrototype.Launch();g.automation=true;yield return null;g.Begin();g.teacher.enabled=false;g.classroom.enabled=false;}
 IEnumerator Shot(string name){yield return new WaitForEndOfFrame();var t=ScreenCapture.CaptureScreenshotAsTexture();File.WriteAllBytes(Output+"/"+name+".png",t.EncodeToPNG());Destroy(t);}
 void Repair(int n){if(n==0){Check(Use("glue")&&Use("clamp")&&Use("base"),"Base uses reachable glue and office clamp");}
  if(n==1){Check(Use("board"),"Board collected");At("cutter");g.tasks.ReadInput(false,true,2.5f);Check(Use("facade"),"Cut panel installs at the model");}
  if(n==2){Check(Use("sketch A")&&Use("sketch B")&&Use("printer"),"Sketches collected and printer started");g.tasks.Tick(8.1f);Check(Use("printer")&&Use("display"),"Independent printed label and sketches finish display");}}
 IEnumerator CheckRoundsRhythm(){
  yield return Fresh();
  // Isolate the route from detection. Perception gets separate in-room tests below.
  Place(new Vector3(0,0,-30));g.StartRounds();bool clear=true,continuous=true;float travel=0;
  for(int step=0;step<1600&&g.teacher.mode!=DesignSpider.Mode.OfficeWork;step++){
   Vector3 previous=g.teacher.transform.position;g.teacher.Tick(.1f);float distance=Vector3.Distance(previous,g.teacher.transform.position);travel+=distance;
   continuous&=distance<=StudyTuning.PatrolSpeed*.1f+.015f;clear&=!Physics.CheckBox(g.teacher.transform.position,new Vector3(.48f,.25f,.48f),Quaternion.identity,DesignPrototype.SolidMask);
  }
  Check(g.teacher.CompletedRounds==1&&g.teacher.mode==DesignSpider.Mode.OfficeWork,"One complete patrol returns to the grading desk");
  Check(clear&&continuous&&travel>35,"Patrol and return follow continuous, unobstructed ceiling routes");
  Check(g.teacher.GradingRemaining==DesignSpider.GradingBreakSeconds,"Returning to desk opens a 24-second grading interval");
  g.teacher.Tick(10);float rest=g.teacher.GradingRemaining;Check(g.teacher.mode==DesignSpider.Mode.OfficeWork&&rest>13,"Professor stays at desk during the quiet interval");
  g.Notice("A clue that should survive pause",2);g.phase=DesignPrototype.Phase.Paused;g.teacher.Tick(100);g.TickDirector(100);
  Check(g.teacher.GradingRemaining==rest&&g.CurrentNotice.Contains("survive pause"),"Pause preserves the grading interval and on-screen clues");
  g.phase=DesignPrototype.Phase.Playing;g.TickDirector(2.1f);Check(g.CurrentNotice=="","Clues expire after active play resumes");
  g.teacher.Hear(g.tasks.Find("clamp").Position,10);g.teacher.Tick(3.3f);
  Check(g.teacher.mode==DesignSpider.Mode.OfficeWork&&g.teacher.GradingRemaining==rest,"Investigating office noise does not reset the grading interval");
  g.teacher.Tick(rest+.1f);Check(g.teacher.mode==DesignSpider.Mode.LeavingOffice&&g.roundsNotice>0&&g.CurrentNotice.Contains("critique bell"),"Another patrol begins with a fresh bell and departure cue");
  g.teacher.ForceChase();g.teacher.BeginRounds();Check(g.teacher.mode==DesignSpider.Mode.Chase,"A scheduled patrol cannot interrupt a chase");
  g.teacher.Tick(StudyTuning.ChaseMemory+.1f);g.teacher.Tick(5.1f);Check(g.teacher.mode==DesignSpider.Mode.Recover,"Losing the hidden player produces search then recovery");
  for(int step=0;step<1000&&g.teacher.mode!=DesignSpider.Mode.OfficeWork;step++)g.teacher.Tick(.1f);
  Check(g.teacher.mode==DesignSpider.Mode.OfficeWork&&g.teacher.GradingRemaining>23,"An unsuccessful pursuit also returns to grading");
  Teacher(DesignPrototype.OfficeBody,Vector3.forward,DesignSpider.Mode.OfficeWork);Place(new Vector3(1.7f,0,10.5f));g.teacher.Tick(.01f);
  Check(g.teacher.mode==DesignSpider.Mode.Chase,"Being visible in the office still starts a chase during a quiet interval");
 }
 IEnumerator Start(){
  DontDestroyOnLoad(gameObject);Application.runInBackground=true;Directory.CreateDirectory(Output);File.WriteAllText(Output+"/results.txt","RUNNING\n");yield return null;
  yield return Fresh();Check(g.teacher.mode==DesignSpider.Mode.OfficeWork&&!g.teacher.IsThreat,"Professor begins grading in office, without chase alarm");
  Check(g.tables.Count==3&&g.teacher.head,"Two workshop cover tables and office desk exist");
  Check(g.soundscape.LoadedClips==40,"All 40 audio clips load including natural movement and dismissal cues");
  var art=g.GetComponent<DesignRefinement>();Check(art&&art.LibraryInstances==28&&art.RainWindows==4,"All five external prop families and four rain windows instantiate");
  Check(Resources.Load<Material>("DesignLibrary/worn_plaster_wall").GetTexture("_BumpMap"),"Photographed plaster normal map is assigned");
  Check(g.materialDetails&&g.materialDetails.CurledSheets==6&&g.materialDetails.CeilingScars==4,"Six shaped paper sheets and four localized ceiling scars exist");
  Check(FindObjectsByType<AudioListener>(FindObjectsSortMode.None).Length==1,"Exactly one listener after scene transition");
  Check(!g.teacher.SeesPlayer(),"Solid office partition hides player on entry");
  foreach(float side in new[]{-6f,6f}){Place(new Vector3(side,0,1.5f));g.player.Move(Vector3.forward*3);Check(g.player.transform.position.z>4,"Player can pass office doorway "+side);
   var path=DesignNavigation.Path(new Vector3(side,4.7f,1),new Vector3(side,4.7f,8));bool clear=path.Count>4;foreach(var p in path)clear&=!Physics.CheckBox(p,new Vector3(.6f,.3f,.6f),Quaternion.identity,DesignPrototype.SolidMask);Check(clear,"Ceiling navigation passes doorway "+side);}
  var detour=DesignNavigation.Path(new Vector3(0,4.7f,0),new Vector3(0,4.7f,8));Check(detour.Count>14,"Professor routes around the central wall instead of through it");
  Place(DesignPrototype.ModelTable);g.SetCrouch(true);g.SetCrouch(false);Check(g.crouching,"Standing under a solid tabletop is prevented");g.player.Move(Vector3.back*3);g.SetCrouch(false);Check(!g.crouching,"Player can leave table through open end");
  Check(Use("inspect")&&g.tasks.Inspected,"Inspect model reveals three independent repairs");Check(!Use("base"),"Missing materials block a repair");g.Accept();Check(g.phase==DesignPrototype.Phase.Playing,"Cannot submit unfinished work");
  Check(g.tasks.TaskStatus(0).Contains("glue + office clamp")&&g.tasks.TaskStatus(2).Contains("0/2"),"Objective list shows missing materials and sketch count");yield return Shot("03-Task-guidance");
  At("glue");g.eye.transform.rotation=Quaternion.LookRotation(Vector3.back);Check(!g.tasks.TryUse("glue"),"Looking away prevents pickup");Place(new Vector3(0,0,-9));g.eye.transform.LookAt(g.tasks.Find("glue").Position);Check(!g.tasks.TryUse("glue"),"Remote pickup is rejected");
  Check(Use("board"),"Board available before any other repair");At("cutter");Check(g.tasks.TaskStatus(1).Contains("cut board")&&g.tasks.Prompt.Contains("NOISY"),"Board pickup explains the cutter action and its noise before use");
  Teacher(DesignPrototype.Cutter+new Vector3(0,4.7f,4),Vector3.forward,DesignSpider.Mode.Patrol);g.tasks.ReadInput(false,true,.8f);
  Check(g.teacher.mode==DesignSpider.Mode.Search&&Vector3.Distance(g.teacher.lastSeen,g.tasks.Find("cutter").Position)<.01f,"Cutting attracts a nearby professor before the panel is finished");
  float saved=g.tasks.CutProgress;Place(new Vector3(0,0,-9));g.tasks.ReadInput(false,true,4);Check(saved>0&&g.tasks.CutProgress==saved,"Leaving cutter retains partial cut and blocks remote progress");
  At("cutter");g.phase=DesignPrototype.Phase.Paused;g.tasks.ReadInput(false,true,4);Check(g.tasks.CutProgress==saved,"Paused work cannot advance");g.phase=DesignPrototype.Phase.Playing;g.tasks.ReadInput(false,true,2);Check(g.tasks.Has("cut panel"),"Returning to cutter finishes the interrupted cut");
  Check(g.tasks.TaskStatus(1).Contains("install panel"),"Cutting changes the objective to installation");At("clamp");Check(g.tasks.Prompt.Contains("NOISY DRAWER"),"Borrowing the clamp warns about its noisy drawer");At("printer");Check(g.tasks.Prompt.Contains("NOISY"),"Printer prompt explains the noise before activation");
  Check(Use("printer"),"Printer starts without completing other tasks");g.phase=DesignPrototype.Phase.Paused;float remaining=g.tasks.PrintRemaining;g.tasks.Tick(9);Check(g.tasks.PrintRemaining==remaining,"Pause freezes printing");float elapsed=g.elapsed;g.TickDirector(100);Check(g.elapsed==elapsed&&!g.roundsStarted,"Pause freezes rounds clock");g.phase=DesignPrototype.Phase.Playing;Place(new Vector3(0,0,-9));g.tasks.Tick(8);Check(!g.tasks.Printing,"Printer can finish while player is elsewhere");
  // Office sound is suspicion, not omniscient detection.
  Teacher(DesignPrototype.OfficeBody,Vector3.forward,DesignSpider.Mode.OfficeWork);Place(new Vector3(-6,0,5));g.teacher.Hear(g.tasks.Find("clamp").Position,10);Check(g.teacher.mode==DesignSpider.Mode.OfficeListen&&!g.teacher.IsThreat,"Drawer noise stops writing and investigates without a chase");Check(Vector3.Distance(g.teacher.lastSeen,g.tasks.Find("clamp").Position)<.01f,"Investigation remembers noise position, not player location");
  Teacher(DesignPrototype.OfficeBody,Vector3.forward,DesignSpider.Mode.OfficeWork);Place(new Vector3(-6,0,5));Check(!g.teacher.SeesPlayer(),"Approach from behind the grading professor is not automatically detected");
  Place(new Vector3(1.7f,0,10.5f));Check(g.teacher.SeesPlayer(),"Unobstructed office gaze has actual visual contact");g.teacher.Tick(.01f);Check(g.teacher.mode==DesignSpider.Mode.Chase,"Confirmed office sight immediately starts chase");
  g.StartRounds();Check(g.teacher.mode==DesignSpider.Mode.Chase,"Rounds bell never cancels an active chase");
  Teacher(new Vector3(0,4.7f,6),Vector3.back,DesignSpider.Mode.Chase);Place(new Vector3(0,0,-5));g.teacher.ForceChase();Vector3 known=g.teacher.lastSeen;Place(new Vector3(-7,0,-8));g.teacher.Tick(StudyTuning.ChaseMemory+.1f);Check(g.teacher.mode==DesignSpider.Mode.Search&&g.teacher.lastSeen==known,"Losing sight searches the last known spot, not the hidden player");
  yield return Fresh();Use("clamp");g.SetCrouch(true);g.teacher.enabled=true;bool hidden=true;float wait=0;
  while(wait<4.5f){yield return null;wait+=Time.deltaTime;hidden&=!g.teacher.IsThreat;}
  Check(hidden&&g.tasks.Has("clamp")&&g.phase==DesignPrototype.Phase.Playing,"Clamp can be borrowed early; crouching behind cabinet survives the listening glance");
  float walk=0;while(walk<2.2f){g.player.Move((Vector3.back*StudyTuning.CrouchSpeed+Vector3.down*5)*Time.deltaTime);yield return null;walk+=Time.deltaTime;hidden&=!g.teacher.IsThreat;}
  Check(hidden&&g.player.transform.position.z<3,"Waiting for the pen to resume allows a safe retreat to the workshop");g.teacher.enabled=false;
  yield return Fresh();g.elapsed=89.8f;g.TickDirector(.3f);Check(g.roundsStarted&&g.teacher.mode==DesignSpider.Mode.LeavingOffice,"90 active seconds schedules a telegraphed departure");g.teacher.Tick(4.1f);Place(new Vector3(-7,0,-9));g.teacher.enabled=true;yield return new WaitForSeconds(7);g.teacher.enabled=false;Check(g.teacher.transform.position.z<3,"Professor actually leaves office through a door during rounds");
  Check(g.materialDetails.DustBursts>0,"Actual patrol movement produces dust on audible ceiling-grip beats");
  var dust=g.materialDetails.GetComponentInChildren<ParticleSystem>();g.phase=DesignPrototype.Phase.Paused;yield return new WaitForEndOfFrame();float dustTime=dust.time;yield return new WaitForSeconds(.25f);Check(dust.isPaused&&Mathf.Approximately(dust.time,dustTime),"Pausing freezes falling dust simulation");g.phase=DesignPrototype.Phase.Playing;yield return null;
  g.teacher.mode=DesignSpider.Mode.OfficeWork;yield return new WaitForSeconds(.3f);var sources=g.soundscape.GetComponentsInChildren<AudioSource>();var pen=System.Array.Find(sources,s=>s.name=="Office / grading pen");Check(pen&&pen.isPlaying,"Grading has an audible pen loop");g.teacher.mode=DesignSpider.Mode.OfficeListen;yield return null;yield return new WaitForEndOfFrame();Check(!pen.isPlaying,"Suspicion cuts the pen loop immediately");Check(System.Array.TrueForAll(sources,s=>!s.name.StartsWith("Office / turning")||!s.isPlaying),"Listening also silences paper handling");
  g.phase=DesignPrototype.Phase.Paused;yield return new WaitForEndOfFrame();Check(g.soundscape.Suspended&&System.Array.TrueForAll(sources,s=>!s.isPlaying),"Pause suspends all ambient and event sounds");g.phase=DesignPrototype.Phase.Playing;yield return null;
  yield return CheckRoundsRhythm();
  // Every permutation completes using real interaction reach and requirements.
  foreach(var order in new[]{new[]{0,1,2},new[]{0,2,1},new[]{1,0,2},new[]{1,2,0},new[]{2,0,1},new[]{2,1,0}}){yield return Fresh();Use("inspect");foreach(int task in order)Repair(task);Check(g.tasks.AllComplete,"All tasks finish in order "+string.Join("-",order));Check(Use("inspect")&&g.phase==DesignPrototype.Phase.Complete,"Finished model submits in order "+string.Join("-",order));}
  yield return Shot("01-Accepted");
  yield return Fresh();g.stamina=4;g.TickStamina(4,true);Check(g.stamina==0&&!g.TickStamina(.1f,true),"Sprint exhausts after four seconds without flicker");
  Place(DesignPrototype.ModelTable);g.SetCrouch(true);Teacher(DesignPrototype.ModelTable+Vector3.up*4.7f,Vector3.back,DesignSpider.Mode.Patrol);g.teacher.ForceChase();g.teacher.enabled=true;yield return null;Check(g.teacher.mode==DesignSpider.Mode.Probe,"Known table hiding spot triggers committed neck probe");yield return new WaitForSeconds(.3f);Place(new Vector3(-6,0,-7));g.SetCrouch(false);yield return new WaitForSeconds(1.7f);Check(g.phase==DesignPrototype.Phase.Playing&&g.teacher.mode==DesignSpider.Mode.Recover,"Leaving opposite side evades neck attack");
  Teacher(new Vector3(0,4.7f,-8),Vector3.back,DesignSpider.Mode.Patrol);Place(new Vector3(0,0,-8));g.teacher.ForceChase();g.teacher.enabled=true;yield return new WaitForSeconds(2.5f);Check(g.phase==DesignPrototype.Phase.Caught,"Remaining within reach is captured");Check(g.materialDetails.LiveDust==0,"Capture clears environmental dust before the jump scare");yield return Shot("02-Caught");
  yield return Fresh();Check(!g.tasks.AllComplete&&!g.tasks.Has("clamp")&&!g.roundsStarted,"Retry clears inventory, repairs and rounds");g.ReturnToMenu();yield return new WaitForSeconds(.8f);var drawing=FindFirstObjectByType<StudyGame>();Check(drawing&&drawing.phase==StudyGame.Phase.Title,"Assignment menu restores after Design");if(drawing){drawing.automation=true;drawing.StartStudy();Check(drawing.phase==StudyGame.Phase.Playing,"Drawing remains independently playable");}
  results.Add("DONE");File.WriteAllLines(Output+"/results.txt",results);UnityEditor.EditorApplication.isPlaying=false;
 }
}
#endif
