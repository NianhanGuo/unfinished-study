using UnityEngine;

// One 2D voice survives scene changes; paper stays softer than button feedback.
public static class StudyUISound {
 static AudioSource source;
 static readonly AudioClip[] clips=new AudioClip[5];
 static float next;
 public static void Play(string action){
  if(!Application.isPlaying)return;
  if(!source){
   var root=new GameObject("UI / feedback");Object.DontDestroyOnLoad(root);
   source=root.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;
   source.ignoreListenerPause=true;source.priority=32;next=0;
  }
  if(Time.unscaledTime<next)return;
  string label=(action??"").ToUpperInvariant();
  int kind=label=="TICK"?3:label=="NOTE_CLOSE"?4:label.Contains("NOTE")?2:label=="BACK"||label=="ASSIGNMENTS"||label=="QUIT"?1:0;
  string[] names={"Click","Back","PaperOpen","Tick","PaperClose"};
  if(!clips[kind])clips[kind]=Resources.Load<AudioClip>("UIAudio/"+names[kind]);
  if(!clips[kind])return;
  next=Time.unscaledTime+(kind==3?.10f:.055f);
  bool paper=kind==2||kind==4;
  source.Stop();source.clip=clips[kind];source.pitch=paper?1f:kind==3?.9f:.76f;
  source.volume=paper?.22f:kind==3?.18f:.42f;source.Play();
 }
}
