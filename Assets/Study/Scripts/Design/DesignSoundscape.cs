using System.Collections.Generic;
using UnityEngine;

// Edited CC0 field recordings + original synthesis; see Design-Audio.md.
// State cues observe gameplay. Audible sprint footsteps also notify hearing.
[DefaultExecutionOrder(100)]
public sealed class DesignSoundscape : MonoBehaviour {
 DesignPrototype g;
 readonly Dictionary<string,AudioClip> clips=new Dictionary<string,AudioClip>();
 readonly List<AudioSource> sources=new List<AudioSource>();
 AudioSource room,vent,feet,crawl,voice,breath,pulse,work,action,outcome,pen,printer,bell,page,settle,growl,endFoley;
 public int PlayerStepStarts {get;private set;}public int GripStarts {get;private set;}public int DismissalCueStarts {get;private set;}
 AudioLowPassFilter growlFilter;float growlClock;int growlTake;
 public int GrowlStarts {get;private set;} public string LastGrowl {get;private set;}
 public AudioSource GrowlSource=>growl;
 AudioLowPassFilter bodyFilter,voiceFilter,breathFilter;
 sealed class RoomOcclusion {public AudioSource source;public AudioLowPassFilter filter;public float target=18000,blocked;}
 readonly List<RoomOcclusion> roomOcclusion=new List<RoomOcclusion>();
 DesignPrototype.Phase previousPhase;
 DesignSpider.Mode previousMode;
 Vector3 lastPlayer,lastTeacher;
 float playerDistance,occlusionClock,gripCooldown,pageClock=7.6f,settleClock=19;
 float bodyCutoff=18000,headCutoff=18000;
 int playerTake,teacherTake,cutTake,heardFootfalls;
 bool suspended;
 public string LastTeacherCue {get;private set;}
 public string LastWorkCue {get;private set;}
 public bool Suspended=>suspended;
 public int LoadedClips=>clips.Count;

 AudioClip Clip(string name){
  if(clips.TryGetValue(name,out var clip))return clip;
  clip=Resources.Load<AudioClip>("DesignAudio/"+name);
  if(!clip)Debug.LogError("Missing Design audio: "+name,this);
  clips[name]=clip;return clip;
 }
 AudioSource Source(string label,bool spatial,float near=1,float far=23){
  var o=new GameObject(label);o.transform.SetParent(transform,false);
  var s=o.AddComponent<AudioSource>();s.playOnAwake=false;s.spatialBlend=spatial?1:0;
  s.rolloffMode=AudioRolloffMode.Logarithmic;s.minDistance=near;s.maxDistance=far;
  s.dopplerLevel=0;s.priority=spatial?90:150;s.reverbZoneMix=0;
  sources.Add(s);return s;
 }
 AudioLowPassFilter Filter(AudioSource source){
  var f=source.gameObject.AddComponent<AudioLowPassFilter>();f.cutoffFrequency=18000;f.lowpassResonanceQ=1;return f;
 }
 void RoomFilter(AudioSource source,float blocked){roomOcclusion.Add(new RoomOcclusion{source=source,filter=Filter(source),blocked=blocked});}
 public void Initialize(DesignPrototype game){
  g=game;
  foreach(var name in new[]{"Step1","Step2","Step3","Step4","Crawl1","Crawl2","Crawl3","Cut1","Cut2",
   "Place","Shutter","Submit","Warning","Chase","Search","Probe","Recover","Caught",
   "Room","Vent","Breath","Pulse","WorkCut","WorkBuild","WorkFocus","Pen","Bell","Drawer","Printer","Page","Creak",
   "GrowlDiscover","GrowlChaseA","GrowlChaseB","GrowlSearch","GrowlStrike","GrowlRecover","Chair","EndMark","EndLight"})Clip(name);
  room=Source("Room / electrical hum",false);
  vent=Source("Window / rain on old glass",true,2,20);vent.transform.position=new Vector3(9,4,-3);
  feet=Source("Student / wooden floor",false);
  crawl=Source("Professor / ceiling grip",true,2.5f,29);bodyFilter=Filter(crawl);
  voice=Source("Professor / state cue at head",true,3,30);voice.priority=30;voiceFilter=Filter(voice);
  growl=Source("Professor / low throat voice",true,2.7f,26);growl.priority=35;growlFilter=Filter(growl);
  breath=Source("Professor / breath at head",true,1.2f,15);breathFilter=Filter(breath);
  pulse=Source("Student / tension pulse",false);
  work=Source("Workstation / material handling",true,1,10);
  action=Source("Workstation / completed action",true,1.5f,20);action.priority=60;
  outcome=Source("Assignment / outcome",false);outcome.priority=40;
  endFoley=Source("Submission / pencil and light relay",true,2,20);endFoley.priority=55;
  pen=Source("Office / grading pen",true,3,18);pen.transform.position=DesignPrototype.OfficeDesk+Vector3.up*1.25f;
  printer=Source("Printer / paper feed",true,2,18);printer.transform.position=DesignPrototype.Printer+Vector3.up*1.3f;
  bell=Source("Office / critique bell",true,8,30);bell.transform.position=DesignPrototype.OfficeDesk+Vector3.up*2;
  page=Source("Office / turning marked pages",true,2,15);page.transform.position=DesignPrototype.OfficeDesk+Vector3.up*1.25f;
  settle=Source("Office / loaded ceiling joist",true,1.5f,18);Filter(settle).cutoffFrequency=2700;
  // A pen, page or drawer behind the solid partition should not sound as if it
  // is beside the player. This only filters output; AI hearing remains unchanged.
  RoomFilter(pen,1450);RoomFilter(page,1600);RoomFilter(printer,1700);
  RoomFilter(action,1900);RoomFilter(work,1800);RoomFilter(vent,2100);RoomFilter(bell,3000);
  previousPhase=g.phase;previousMode=g.teacher.mode;ResetDistances();
 }
 void ResetDistances(){lastPlayer=g.player.transform.position;lastTeacher=g.teacher.transform.position;playerDistance=0;heardFootfalls=g.teacher.FootfallCount;}
 void OneShot(AudioSource source,string name,float volume,float pitch=1){
  var clip=Clip(name);if(!clip)return;source.pitch=pitch;source.PlayOneShot(clip,volume);
 }
 void Loop(AudioSource source,string name,float target,float dt){
  var clip=Clip(name);
  if(source.clip!=clip){source.Stop();source.clip=clip;source.volume=0;source.loop=true;}
  source.volume=Mathf.MoveTowards(source.volume,target,dt*.65f);
  if(source.volume>.001f&&!source.isPlaying)source.Play();
  else if(source.volume<=.001f&&source.isPlaying)source.Stop();
 }
 public void PlayAction(string clip,Vector3 at,float volume=.5f){if(g.phase!=DesignPrototype.Phase.Playing)return;LastWorkCue=clip;if(clip=="Printer"){OneShot(printer,clip,volume);return;}action.transform.position=at;OneShot(action,clip,volume);}
 public void RoundsBell(){OneShot(bell,"Bell",.7f);}
 public void PlayDismissalCue(string clip,Vector3 at,float gain){if(g.phase!=DesignPrototype.Phase.Complete)return;endFoley.transform.position=at;OneShot(endFoley,clip,gain);DismissalCueStarts++;}
 public void SilenceForCapture(){foreach(var s in sources)if(s)s.Stop();}
 void Growl(string clip,float gain){growl.Stop();growl.clip=Clip(clip);growl.loop=false;growl.volume=gain;growl.pitch=1+(growlTake%3-1)*.018f;growl.Play();LastGrowl=clip;GrowlStarts++;growlTake++;growlClock=5.1f+(growlTake%3)*.85f;}
 void TeacherCue(DesignSpider.Mode mode){
  // A new state replaces the previous vocal cue instead of layering chase over relief.
  voice.Stop();growl.Stop();
  switch(mode){
   case DesignSpider.Mode.ReturningOffice: LastTeacherCue="Recover";OneShot(voice,"Recover",.16f);Growl("GrowlRecover",.29f);break;
   case DesignSpider.Mode.Warning: LastTeacherCue="Warning";OneShot(voice,"Warning",.46f);Growl("GrowlDiscover",.50f);break;
   case DesignSpider.Mode.Chase: LastTeacherCue="Chase";OneShot(voice,"Chase",.26f);Growl("GrowlDiscover",.60f);break;
   case DesignSpider.Mode.Search: LastTeacherCue="Search";OneShot(voice,"Search",.21f);Growl("GrowlSearch",.42f);break;
   case DesignSpider.Mode.Probe: LastTeacherCue="Probe";OneShot(voice,"Probe",.32f);Growl("GrowlStrike",.62f);break;
   case DesignSpider.Mode.Recover: LastTeacherCue="Recover";OneShot(voice,"Recover",.18f);Growl("GrowlRecover",.32f);break;
  }
 }
 void LateUpdate(){
  if(!g||!g.teacher||!g.eye)return;
  if(g.phase==DesignPrototype.Phase.Caught){SilenceForCapture();previousPhase=g.phase;return;}
  if(g.phase==DesignPrototype.Phase.Paused){
   if(!suspended){foreach(var s in sources)s.Pause();suspended=true;}
   ResetDistances();return;
  }
  if(suspended){foreach(var s in sources)s.UnPause();suspended=false;ResetDistances();}
  float dt=Time.deltaTime;bool playing=g.phase==DesignPrototype.Phase.Playing;gripCooldown=Mathf.Max(0,gripCooldown-dt);
  var mode=g.teacher.mode;
  crawl.transform.position=g.teacher.FootfallCount>0?g.teacher.LastFootfallPosition:g.teacher.transform.position;
  voice.transform.position=breath.transform.position=growl.transform.position=g.teacher.head.position;
  if(g.phase!=previousPhase){
   if(g.phase==DesignPrototype.Phase.Complete){
    foreach(var s in new[]{crawl,voice,breath,pulse,work,action,feet,pen,printer,bell,page,settle,growl}){s.Stop();s.volume=0;}
    // One-shot sources use their own gain as well as the PlayOneShot scale.
    outcome.volume=1;
    // The ending owns its pencil mark and light relays; no instant victory jingle.
   }
   if(playing){feet.volume=crawl.volume=voice.volume=action.volume=1;ResetDistances();}
   previousPhase=g.phase;
  }
  if(playing&&mode!=previousMode)TeacherCue(mode);
  if(playing&&mode==DesignSpider.Mode.Chase){growlClock-=dt;if(growlClock<=0&&!growl.isPlaying)Growl(growlTake%2==0?"GrowlChaseA":"GrowlChaseB",.44f);}
  previousMode=mode;
  Loop(room,"Room",g.phase==DesignPrototype.Phase.Brief?.24f:playing?.18f:.16f,dt);
  Loop(vent,"Vent",playing?.14f:g.phase==DesignPrototype.Phase.Brief?.12f:0,dt);
  Loop(breath,"Breath",playing&&mode!=DesignSpider.Mode.OfficeWork&&mode!=DesignSpider.Mode.OfficeListen?(growl.isPlaying?.045f:mode==DesignSpider.Mode.Probe?.28f:mode==DesignSpider.Mode.Search?.20f:.10f):0,dt);
  Vector3 pd=g.player.transform.position-lastPlayer;pd.y=0;
  lastPlayer=g.player.transform.position;lastTeacher=g.teacher.transform.position;
  float speed=dt>.0001f?pd.magnitude/dt:0;
  bool sprinting=playing&&!g.crouching&&speed>StudyTuning.WalkSpeed+.8f&&speed<9;
  Loop(pulse,"Pulse",playing?(mode==DesignSpider.Mode.Chase?.14f:sprinting&&g.stamina<1.5f?.09f:0):0,dt);
  // Writing stops abruptly when he listens; the absence of sound is the warning.
  if(playing&&g.teacher.IsGrading)Loop(pen,"Pen",.48f,dt*4);else{pen.Stop();pen.volume=0;page.Stop();settle.Stop();}
  if(playing&&g.teacher.IsGrading){
   pageClock-=dt;settleClock-=dt;
   if(pageClock<=0){OneShot(page,"Page",.28f);pageClock=8.7f+Mathf.Sin(g.elapsed*.3f)*2.5f;}
   if(settleClock<=0){settle.transform.position=g.teacher.transform.position;OneShot(settle,"Creak",.18f);settleClock=24.5f+Mathf.Sin(g.elapsed*.2f)*4.3f;}
  }
  if(!playing||!g.tasks.Printing)printer.Stop();
  bool handling=playing&&g.working;
  work.transform.position=g.WorkTarget;
  Loop(work,"WorkCut",handling?.28f:0,dt*3);
  if(playing){
   // Accumulate real travel, so pushing into a wall does not produce footsteps.
   if(pd.magnitude<.65f)playerDistance+=pd.magnitude;else playerDistance=0;
   if(playerDistance>(g.crouching?1.05f:sprinting?1.9f:1.5f)){
    playerDistance=0;if(sprinting)g.teacher.Hear(g.player.transform.position,8);feet.panStereo=playerTake%2==0?-.035f:.035f;OneShot(feet,"Step"+(1+playerTake++%4),g.crouching?.09f:sprinting?.40f:.27f,1+(playerTake%3-1)*.009f);PlayerStepStarts++;
   }
   if(g.teacher.FootfallCount!=heardFootfalls){
    heardFootfalls=g.teacher.FootfallCount;crawl.transform.position=g.teacher.LastFootfallPosition;
    // Several legs may land almost together. Keep all physical contacts, but
    // space audible grips so faster pursuit does not pile up abrasive layers.
    if(gripCooldown<=0){OneShot(crawl,"Crawl"+(1+teacherTake++%3),mode==DesignSpider.Mode.Chase?.42f:.30f,1);gripCooldown=mode==DesignSpider.Mode.Chase?.17f:.24f;GripStarts++;}
    if(g.materialDetails)g.materialDetails.CeilingStep(g.teacher.LastFootfallPosition,mode==DesignSpider.Mode.Chase);
   }
  }
  occlusionClock-=dt;
  if(occlusionClock<=0){
   occlusionClock=.12f;
   bodyCutoff=Physics.Linecast(g.eye.transform.position,crawl.transform.position,DesignPrototype.SolidMask)?1800:18000;
   headCutoff=Physics.Linecast(g.eye.transform.position,voice.transform.position,DesignPrototype.SolidMask)?2300:18000;
   foreach(var item in roomOcclusion)item.target=Physics.Linecast(g.eye.transform.position,item.source.transform.position,DesignPrototype.SolidMask)?item.blocked:18000;
  }
  // Dividers muffle the professor; the extended head remains audible from below a table.
  bodyFilter.cutoffFrequency=Mathf.Lerp(bodyFilter.cutoffFrequency,bodyCutoff,dt*9);
  voiceFilter.cutoffFrequency=Mathf.Lerp(voiceFilter.cutoffFrequency,headCutoff,dt*9);
  breathFilter.cutoffFrequency=voiceFilter.cutoffFrequency;
  growlFilter.cutoffFrequency=Mathf.Lerp(growlFilter.cutoffFrequency,headCutoff<3000?950:6200,dt*9);
  foreach(var item in roomOcclusion)item.filter.cutoffFrequency=Mathf.Lerp(item.filter.cutoffFrequency,item.target,dt*9);
 }
 void OnDisable(){foreach(var s in sources)if(s)s.Stop();}
}
