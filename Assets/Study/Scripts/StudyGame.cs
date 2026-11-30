using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class StudyGame : MonoBehaviour {
 public Camera eye;public CharacterController body;public Light headlamp;
 public Transform board,deathHand;public Renderer paper;public StudySubject[] subjects;public StudySkeleton[] skeletons;public Light[] ceilingLights;public Font serif;
 public AudioClip pencilClip,humClip;public Texture2D[] sketches;public Texture2D paperTexture;public StudyDrawing artwork;
 public enum Phase{Title,Reading,Entering,Playing,Paused,Lost,Won}
 public Phase phase=Phase.Title;
 public float memory,observation,elapsed;public int selected=-1,tutorial;public bool drawing,hasDrawn;
 [NonSerialized]public bool automation,automatedDraw;
 public StudyIntro intro;public StudySoundscape soundscape;public StudyFrontEnd frontEnd;
 public StudyJumpscare jumpscare;
 public readonly StudyCameraMotion cameraMotion=new StudyCameraMotion();
 public readonly StudyPauseMenu pauseMenu=new StudyPauseMenu();
 readonly System.Collections.Generic.List<AudioSource> pausedAudio=new System.Collections.Generic.List<AudioSource>();
 public bool Marking{get;private set;} public float Lower=>lower;
 public static StudyGame Instance;
 float observationLostAt;float yaw,pitch,lower,endTime,startTime,flashTime,lastProgress;bool lightsOn,ruined;int lookedAt=-1;
 AudioSource pencil,room;GUIStyle small,label,heading,large,serifSmall,story,titleStyle;Texture2D pixel,titleShade;readonly Color ivory=new Color(.84f,.81f,.71f),ochre=StudyInterface.Blood;
 void Awake(){Instance=this;StudyInterface.LoadVolume();}
 void Start(){
  gameObject.AddComponent<StudySurfaceRelief>().Build();
  gameObject.AddComponent<StudyFabricRelief>().Build();
  gameObject.AddComponent<StudyPlasterBust>().Build(this);
  headlamp.shadowNormalBias=.005f;headlamp.shadowBias=.02f;
  gameObject.AddComponent<StudyHorrorDressing>().Drawing(this);
  gameObject.AddComponent<StudyRoomPatina>().Build(false);
  pixel=Texture2D.whiteTexture;titleShade=new Texture2D(256,1,TextureFormat.RGBA32,false);for(int i=0;i<256;i++)titleShade.SetPixel(i,0,new Color(.006f,.008f,.009f,.96f*Mathf.Pow(1-i/255f,.72f)));titleShade.wrapMode=TextureWrapMode.Clamp;titleShade.Apply();yaw=body.transform.eulerAngles.y;artwork.Initialize();
  pencil=gameObject.AddComponent<AudioSource>();pencil.clip=pencilClip;pencil.loop=true;pencil.volume=0;pencil.Play();
  room=gameObject.AddComponent<AudioSource>();room.clip=humClip;room.loop=true;room.volume=.08f;room.Play();
  foreach(var s in skeletons)s.Init(this);StudyNavigation.Build();intro=gameObject.AddComponent<StudyIntro>();intro.Initialize(this);soundscape=gameObject.AddComponent<StudySoundscape>();soundscape.Initialize(this);frontEnd=gameObject.AddComponent<StudyFrontEnd>();frontEnd.Initialize(this);Cursor.lockState=CursorLockMode.None;Cursor.visible=true;
  jumpscare=gameObject.AddComponent<StudyJumpscare>();jumpscare.Initialize(eye);
  #if UNITY_EDITOR
  if(System.IO.File.Exists("CharacterRefineQA.request")){System.IO.File.Delete("CharacterRefineQA.request");new GameObject("Character refinement QA").AddComponent<StudyCharacterRefineQA>();}
  if(System.IO.File.Exists("DesignPolishQA.request")){System.IO.File.Delete("DesignPolishQA.request");new GameObject("Design polish QA").AddComponent<DesignPolishQA>();}
  if(System.IO.File.Exists("InterfaceQA.request")){System.IO.File.Delete("InterfaceQA.request");new GameObject("Interface QA").AddComponent<StudyInterfaceQA>();}
  if(System.IO.File.Exists("RoomQA.request")){System.IO.File.Delete("RoomQA.request");new GameObject("Room materials QA").AddComponent<StudyRoomQA>();}
  if(System.IO.File.Exists("CreatureQA.request")){System.IO.File.Delete("CreatureQA.request");new GameObject("Creature art and gait QA").AddComponent<StudyCreatureQA>();}
  if(System.IO.File.Exists("ClassmateQA.request")){System.IO.File.Delete("ClassmateQA.request");new GameObject("Classmate artwork QA").AddComponent<StudyClassmateQA>();}
  if(System.IO.File.Exists("PlasterQA.request")){System.IO.File.Delete("PlasterQA.request");gameObject.AddComponent<StudyPlasterQA>();}
  if(System.IO.File.Exists("PlaytestQA.request")){System.IO.File.Delete("PlaytestQA.request");new GameObject("Playtest revision QA runner").AddComponent<StudyPlaytestQA>();}
  if(System.IO.File.Exists("HorrorArtQA.request")){System.IO.File.Delete("HorrorArtQA.request");new GameObject("Horror art QA runner").AddComponent<StudyHorrorArtQA>();}
  if(System.IO.File.Exists("JumpscareQA.request")){System.IO.File.Delete("JumpscareQA.request");new GameObject("Capture QA runner").AddComponent<StudyJumpscareQA>();}
  if(System.IO.File.Exists("MenuQA.request")){System.IO.File.Delete("MenuQA.request");new GameObject("Menu QA runner").AddComponent<StudyMenuQA>();}
  if(System.IO.File.Exists("DesignAudioQA.request")){System.IO.File.Delete("DesignAudioQA.request");new GameObject("Design audio QA runner").AddComponent<DesignAudioQA>();}
  if(System.IO.File.Exists("DesignQA.request")){System.IO.File.Delete("DesignQA.request");new GameObject("Design QA runner").AddComponent<DesignQA>();}
  if(System.IO.File.Exists("DesignRender.request")){System.IO.File.Delete("DesignRender.request");new GameObject("Design render runner").AddComponent<DesignRenderPreview>();}
  if(System.IO.File.Exists("StudyRegression.request")){System.IO.File.Delete("StudyRegression.request");gameObject.AddComponent<StudyRegression>();}
  if(System.IO.File.Exists("StudyQA.request")){System.IO.File.Delete("StudyQA.request");gameObject.AddComponent<StudyQA>();}
  #endif
  
 }
 public void AimAt(Vector3 p){var d=p-eye.transform.position;yaw=Quaternion.LookRotation(d).eulerAngles.y;pitch=-Mathf.Asin(d.normalized.y)*Mathf.Rad2Deg;}
 public void StartStudy(){foreach(var audio in pausedAudio)if(audio)audio.UnPause();pausedAudio.Clear();pauseMenu.Reset();if(frontEnd)frontEnd.RestoreForPlay();if(intro)intro.Complete();phase=Phase.Playing;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 public void Enter(){if(frontEnd)frontEnd.RestoreForPlay();phase=Phase.Reading;intro.Complete();board.gameObject.SetActive(false);Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 public void FoldNote(){intro.Present();phase=Phase.Entering;startTime=Time.time;Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
 public void Pause(){if(phase!=Phase.Playing&&phase!=Phase.Entering)return;pauseMenu.Reset();phase=Phase.Paused;drawing=false;Marking=false;pencil.volume=0;foreach(var audio in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))if(audio.gameObject.scene==gameObject.scene&&audio.isPlaying){pausedAudio.Add(audio);audio.Pause();}Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void OnApplicationFocus(bool f){if(!automation&&!f&&(phase==Phase.Playing||phase==Phase.Entering))Pause();}
 public bool Illuminated(Vector3 p){Vector3 d=p-headlamp.transform.position;return d.magnitude<headlamp.range&&Vector3.Angle(headlamp.transform.forward,d)<headlamp.spotAngle*.44f&&!Physics.Linecast(headlamp.transform.position,p,1<<8);}
 public int GetObserved(){int target=FindSubject(true,true);return target>=0&&subjects[target].progress<1?target:-1;}
 public int GetHovered(){return FindSubject(true,false);}
 int FindSubject(bool includeComplete,bool requireClear){
  int result=-1;float best=12;
  for(int i=0;i<subjects.Length;i++){
   if(!includeComplete&&subjects[i].progress>=1)continue;
   for(int j=0;j<subjects[i].ObservationPointCount;j++){
    Vector3 point=subjects[i].ObservationPoint(j),d=point-eye.transform.position;
    float angle=Vector3.Angle(eye.transform.forward,d);
    if(angle<best&&d.magnitude<headlamp.range&&(!requireClear||Illuminated(point))){result=i;best=angle;}
   }
  }
  return result;
 }
 public void Finish(bool success,StudySkeleton attacker=null){
  if(phase!=Phase.Playing)return;phase=success?Phase.Won:Phase.Lost;endTime=Time.time;drawing=false;Marking=false;pencil.volume=0;ruined=false;lightsOn=false;
  foreach(var s in skeletons)s.Silence();Cursor.lockState=CursorLockMode.None;Cursor.visible=true;room.volume=success?.035f:0;
  if(!success){
   if(!attacker){float nearest=float.MaxValue;foreach(var s in skeletons){float d=(s.transform.position-body.transform.position).sqrMagnitude;if(d<nearest){nearest=d;attacker=s;}}}
   if(board)board.gameObject.SetActive(false);if(deathHand)deathHand.gameObject.SetActive(false);
   soundscape.SilenceForCapture();if(attacker)jumpscare.Begin(attacker.skull,StudyJumpscare.Kind.Skeleton,automation);
  }
 }
 void Update(){
  if(Input.GetKeyDown(KeyCode.Escape)){if(phase==Phase.Playing)Pause();else if(phase==Phase.Paused&&!pauseMenu.Back())StartStudy();}
  if(phase==Phase.Title){frontEnd.Tick(Time.unscaledDeltaTime);return;}
  if(phase==Phase.Reading){if(Input.GetKeyDown(KeyCode.Escape)){SceneManager.LoadScene("Studio");return;}if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter))FoldNote();return;}
  if(phase==Phase.Entering){float seconds=Time.time-startTime;float t=Mathf.Clamp01(seconds/StudyIntro.Duration);float move=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.64f)/.36f));eye.fieldOfView=Mathf.Lerp(51,66,move);eye.transform.localRotation=Quaternion.Euler(Mathf.Lerp(4,pitch,move),Mathf.Lerp(-18,0,move),0);headlamp.intensity=Mathf.Lerp(1.2f,3.2f,move);intro.Animate(seconds);if(t>=1||Input.GetKeyDown(KeyCode.Return))StartStudy();return;}

  if(phase==Phase.Won||phase==Phase.Lost){Ending();return;}
  if(phase!=Phase.Playing)return;
  eye.fieldOfView=66;elapsed+=Time.deltaTime;
  if(!automation){yaw+=Input.GetAxis("Mouse X")*1.65f;if(!drawing)pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*1.5f,-60,60);}
  bool wants=automation?automatedDraw:(Input.GetKey(KeyCode.Space)||Input.GetMouseButton(0));drawing=wants&&selected>=0&&subjects[selected].progress<1;
  lower=Mathf.MoveTowards(lower,drawing?1:0,Time.deltaTime*2.7f);body.transform.rotation=Quaternion.Euler(0,yaw,0);
  Quaternion look=Quaternion.Euler(Mathf.Lerp(pitch,49,Mathf.SmoothStep(0,1,lower)),0,0);
  board.localPosition=Vector3.Lerp(new Vector3(.12f,-.53f,.53f),new Vector3(-.04f,.005f,.66f),lower)+new Vector3(Mathf.Sin(elapsed*1.9f)*.002f,Mathf.Sin(elapsed*1.3f)*.0025f,0);
  board.localRotation=Quaternion.Euler(Mathf.Lerp(-36,-70,lower),0,Mathf.Lerp(-9,-3,lower));
  Vector3 input=automation?Vector3.zero:new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")).normalized;float speed=drawing?.62f:2.3f;
  Vector3 beforeMove=body.transform.position;
  body.Move((body.transform.TransformDirection(input)*speed+Vector3.down*4)*Time.deltaTime);
  Vector3 velocity=body.transform.InverseTransformDirection((body.transform.position-beforeMove)/Mathf.Max(Time.deltaTime,.0001f));
  cameraMotion.Tick(eye,1.58f,look,velocity,body.isGrounded,false,false,drawing?1:GetHovered()>=0?.6f:0,Time.deltaTime);
  if(!drawing&&lower<.12f){int seen=GetObserved();
   if(seen>=0&&subjects[seen].progress<1){
    if(selected!=seen){selected=seen;memory=0;observation=0;}
    if(lookedAt!=seen)observation=0;lookedAt=seen;observationLostAt=Time.time;observation+=Time.deltaTime;
    if(observation>=StudyTuning.ObserveSeconds){if(memory<4.9f)flashTime=Time.time;memory=StudyTuning.MemorySeconds;tutorial=Mathf.Max(1,tutorial);}
   }else if(Time.time-observationLostAt>StudyTuning.ObservationGrace){lookedAt=-1;observation=0;}
   if(hasDrawn)tutorial=Mathf.Max(3,tutorial);
  }
  Marking=drawing&&lower>.82f&&memory>0;
  if(Marking){hasDrawn=true;tutorial=Mathf.Max(2,tutorial);memory=Mathf.Max(0,memory-Time.deltaTime);subjects[selected].progress=Mathf.Min(1,subjects[selected].progress+Time.deltaTime/StudyTuning.DrawingSeconds[selected]);}
  if(selected>=0)artwork.RenderProgress(selected,subjects[selected].progress,Marking);
  pencil.volume=Mathf.MoveTowards(pencil.volume,Marking&&artwork.TipDown?.19f:0,Time.deltaTime*2.5f);pencil.pitch=.88f+Mathf.Sin(elapsed*2.3f)*.07f;
  bool done=true;foreach(var s in subjects)if(s.progress<1)done=false;if(done)Finish(true);
  headlamp.intensity=3.2f+Mathf.Sin(elapsed*13)*.01f;
 }
 void Ending(){
  float t=Time.time-endTime;
  if(phase==Phase.Lost){
   if(!ruined&&t>.45f){artwork.Ruin(Mathf.Max(0,selected));ruined=true;}

  }else{
   lower=Mathf.MoveTowards(lower,0,Time.deltaTime*.8f);board.localPosition=Vector3.Lerp(new Vector3(.12f,-.58f,.53f),new Vector3(-.04f,.005f,.66f),lower);eye.transform.localRotation=Quaternion.Euler(Mathf.Lerp(pitch,49,lower),0,0);
   if(t>.75f&&!lightsOn){lightsOn=true;RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;foreach(var l in ceilingLights)l.intensity=1.35f;RenderSettings.ambientLight=new Color(.18f,.2f,.18f);RenderSettings.fogDensity=.018f;headlamp.intensity=.3f;}
  }
  if(t>2&&Input.GetKeyDown(KeyCode.R))SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
 }
 void Styles(){if(small!=null)return;small=new GUIStyle(GUI.skin.label){fontSize=17};small.normal.textColor=ivory;label=new GUIStyle(small){fontSize=23};heading=new GUIStyle(small){fontSize=30,font=serif};large=new GUIStyle(heading){fontSize=83};serifSmall=new GUIStyle(heading){fontSize=23,fontStyle=FontStyle.Italic};story=new GUIStyle(label){fontSize=23,wordWrap=true};titleStyle=new GUIStyle(large){fontSize=87};}
 void Fill(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,pixel);GUI.color=Color.white;}
 void Text(float x,float y,float w,float h,string s,GUIStyle st){StudyLettering.Draw(new Rect(x,y,w,h),s,st.fontSize,StudyLettering.MenuInk);}
 void Line(Vector2 a,Vector2 b,float width,Color color){Matrix4x4 old=GUI.matrix;GUIUtility.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);Fill(new Rect(a.x,a.y,Vector2.Distance(a,b),width),color);GUI.matrix=old;}
 bool Button(float x,float y,float w,string s)=>StudyInterface.Button(new Rect(x,y,w,52),s);
 void Key(float x,float y,string key,string action){Fill(new Rect(x,y,80,35),new Color(.84f,.81f,.71f,.1f));Text(x+8,y+5,75,30,key,small);Text(x+96,y+4,400,36,action,small);}
 void Card(float x,float y,int index,bool complete,float scale=1){var tex=complete?artwork.finished[index]:artwork.Pages[index];Fill(new Rect(x+8,y+12,245*scale,330*scale),new Color(0,0,0,.55f));GUI.DrawTexture(new Rect(x,y,245*scale,330*scale),tex,ScaleMode.StretchToFill);}
 void OnGUI(){
  if(!artwork||artwork.Pages==null)return;Styles();float uiScale=Mathf.Min(Screen.width/1440f,Screen.height/900f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1440*uiScale)/2,(Screen.height-900*uiScale)/2,0),Quaternion.identity,new Vector3(uiScale,uiScale,1));
  if(phase==Phase.Title){
   frontEnd.Draw();
  }else if(phase==Phase.Reading){
   var command=StudyAssignmentNote.Draw(false);if(command==StudyAssignmentNote.Command.Begin)FoldNote();else if(command==StudyAssignmentNote.Command.Back)SceneManager.LoadScene("Studio");
  }else if(phase==Phase.Entering){
   Text(95,839,700,30,"↵",small);
  }else if(phase==Phase.Playing){
   for(int i=0;i<3;i++){float x=43+i*55;Fill(new Rect(x,43,37,48),new Color(.67f,.64f,.55f,.18f));Fill(new Rect(x,91-48*subjects[i].progress,37,48*subjects[i].progress),subjects[i].progress>=1?ivory:ochre);}
   if(!drawing&&lower<.3f){
    int seen=GetHovered();Fill(new Rect(718,448,4,4),ivory);
    if(seen>=0&&subjects[seen].progress<1){float fill=GetObserved()==seen?Mathf.Clamp01(observation/StudyTuning.ObserveSeconds):0;
     for(int k=0;k<32;k++){float a=k*Mathf.PI/16,b=(k+1)*Mathf.PI/16;Line(new Vector2(720+Mathf.Cos(a)*15,450+Mathf.Sin(a)*15),new Vector2(720+Mathf.Cos(b)*15,450+Mathf.Sin(b)*15),2,k<fill*32?ochre:new Color(.6f,.6f,.5f,.25f));}
     if(fill>=1&&memory>0){GUI.color=ivory;GUI.DrawTexture(new Rect(696,485,38,38),StudySymbols.Icon("pencil",true));GUI.color=Color.white;Text(742,491,140,32,"SPACE",small);}
    }
    for(int i=0;i<3;i++){
     if(subjects[i].progress>=1||tutorial<2&&i!=0)continue;Vector3 p=eye.WorldToViewportPoint(subjects[i].focus.position+Vector3.up*.6f);
     if(p.z<=0||p.x<.04f||p.x>.96f||p.y<.15f||p.y>.9f||Physics.Linecast(eye.transform.position,subjects[i].focus.position,1<<8))continue;
     float x=p.x*1440,y=(1-p.y)*900;Fill(new Rect(x-17,y-17,34,30),new Color(.01f,.02f,.02f,.6f));Text(x-10,y-13,60,30,(i+1).ToString("00"),small);
    }
   }
   if(drawing&&selected>=0){
    Fill(new Rect(1100,680,250,4),new Color(.5f,.5f,.45f,.25f));Fill(new Rect(1100,680,250*subjects[selected].progress,4),ochre);
    for(int j=0;j<5;j++)Fill(new Rect(1100+j*51,708,39,4),j<memory?ivory:new Color(.5f,.5f,.45f,.2f));
    if(memory<=0){GUI.color=ivory;GUI.DrawTexture(new Rect(1200,740,50,50),StudySymbols.Icon("eye",true));GUI.color=Color.white;}
   }
  }else if(phase==Phase.Paused){
   var command=pauseMenu.Draw(false);if(command==StudyPauseMenu.Command.Resume)StartStudy();else if(command==StudyPauseMenu.Command.Assignments)SceneManager.LoadScene("Studio");
  }else if(phase==Phase.Lost){
   if(jumpscare&&jumpscare.Active)return;
   float t=Time.time-endTime;StudyInterface.Background();
   if(t>1.8f){StudyInterface.Heading(new Rect(85,245,750,200),"Unfinished.",74);
    Matrix4x4 m=GUI.matrix;GUIUtility.RotateAroundPivot(-8,new Vector2(1080,460));Card(900,170,Mathf.Max(0,selected),false,1.35f);GUI.matrix=m;
    if(Button(94,620,330,"RETRY"))SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);if(Button(94,689,330,"QUIT"))Application.Quit();}
  }else if(phase==Phase.Won){
   float t=Time.time-endTime;if(t>3.0f){float fade=Mathf.Clamp01(t-3);Fill(new Rect(0,0,1440,900),new Color(.014f,.024f,.024f,.9f*fade));
    Text(92,65,1200,110,"Nothing left to draw.",large);
    for(int i=0;i<3;i++)Card(210+i*365,260+(1-fade)*120,i,true,1.08f);
    Text(210,640,1040,50,"03 / 03 STUDIES COMPLETE                                      "+TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss"),small);
    if(Button(375,750,310,"RETURN TO THE STUDIO"))SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);if(Button(730,750,290,"LEAVE"))Application.Quit();}
  }
 }

}
