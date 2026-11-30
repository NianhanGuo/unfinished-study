using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Two-room Design assignment. Progress is a set of repairs, never a station index.
public class DesignPrototype:MonoBehaviour {
 public enum Phase { Brief, Playing, Paused, Caught, Complete }
 public Phase phase=Phase.Brief;
 public Camera eye;public CharacterController player;public DesignSpider teacher;
 public DesignTasks tasks;public DesignOfficeLayout layout;public DesignSoundscape soundscape;
 public DesignMaterialDetails materialDetails;
 public DesignVisualGuide guide;public DesignClassroom classroom;
 public DesignDismissal dismissal;
 public StudyJumpscare jumpscare;
 public readonly StudyCameraMotion cameraMotion=new StudyCameraMotion();
 public readonly StudyPauseMenu pauseMenu=new StudyPauseMenu();
 public bool crouching,working,moving,automation;public float stamina=4,elapsed;
 public readonly List<Vector3> tables=new List<Vector3>();
 public const int SolidMask=1<<8;
 public static readonly Vector3 OfficeDesk=new Vector3(0,0,8),OfficeBody=new Vector3(0,4.7f,8.8f);
 public static readonly Vector3 ModelTable=new Vector3(-2,0,-4),Cutter=new Vector3(-6,0,-7),Printer=new Vector3(6,0,-.5f);
 // Existing art tools use these as prop anchors, not ordered gameplay stations.
 public readonly Vector3[] stations={Cutter,ModelTable,Printer,ModelTable};
 public bool roundsStarted {get;private set;}
 public float roundsNotice {get;private set;}
 public float RoundsAt=>90;
 float yaw,pitch,staminaWait,noticeRemaining;bool exhausted;string notice="";
 public string CurrentNotice=>noticeRemaining>0?notice:"";
 GUIStyle title,text,small,button;Texture2D white;
 public static DesignPrototype Launch(){
  Scene old=SceneManager.GetActiveScene();var scene=SceneManager.CreateScene("Design — Office Hours "+System.Guid.NewGuid().ToString("N").Substring(0,6));SceneManager.SetActiveScene(scene);
  foreach(var root in old.GetRootGameObjects())root.SetActive(false);
  var g=new GameObject("Design / office hours").AddComponent<DesignPrototype>();SceneManager.UnloadSceneAsync(old);return g;
 }
 public static GameObject Shape(string name,Transform parent,PrimitiveType type,Vector3 position,Vector3 scale,Material material,bool solid=false){
  var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.SetParent(parent,false);o.transform.localPosition=position;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=material;
  if(solid)o.layer=8;else{o.GetComponent<Collider>().enabled=false;Destroy(o.GetComponent<Collider>());}return o;
 }
 void Awake(){
  StudyInterface.LoadVolume();white=Texture2D.whiteTexture;
  var body=new GameObject("Design student");body.transform.SetParent(transform,false);body.transform.position=new Vector3(0,0,-9);
  player=body.AddComponent<CharacterController>();player.height=1.75f;player.center=Vector3.up*.875f;player.radius=.28f;player.stepOffset=.15f;
  var eyes=new GameObject("Eyes");eyes.transform.SetParent(body.transform,false);eyes.transform.localPosition=Vector3.up*1.6f;
  eye=eyes.AddComponent<Camera>();eye.nearClipPlane=.04f;eye.farClipPlane=50;eye.fieldOfView=72;eye.clearFlags=CameraClearFlags.SolidColor;eye.allowHDR=true;eyes.AddComponent<AudioListener>();
  var lamp=eyes.AddComponent<Light>();lamp.type=LightType.Spot;lamp.range=11;lamp.spotAngle=74;lamp.intensity=.65f;lamp.color=new Color(.83f,.89f,1);lamp.shadows=LightShadows.Soft;
  layout=gameObject.AddComponent<DesignOfficeLayout>();layout.Build(this);
  var enemy=new GameObject("Professor / office occupant");enemy.transform.SetParent(transform,false);enemy.transform.position=OfficeBody;
  teacher=enemy.AddComponent<DesignSpider>();teacher.Initialize(this,null,null,null);
  tasks=gameObject.AddComponent<DesignTasks>();tasks.Initialize(this);
  gameObject.AddComponent<DesignRefinement>().Build(this);
  gameObject.AddComponent<StudySurfaceRelief>().Build();
  materialDetails=gameObject.AddComponent<DesignMaterialDetails>();materialDetails.Build(this);
  gameObject.AddComponent<StudyHorrorDressing>().Design(this);
  gameObject.AddComponent<StudyRoomPatina>().Build(true);
  var audioRoot=new GameObject("Design / soundscape");audioRoot.transform.SetParent(transform,false);soundscape=audioRoot.AddComponent<DesignSoundscape>();soundscape.Initialize(this);
  guide=gameObject.AddComponent<DesignVisualGuide>();guide.Initialize(this);
  classroom=gameObject.AddComponent<DesignClassroom>();classroom.Initialize(this);
  dismissal=gameObject.AddComponent<DesignDismissal>();dismissal.Initialize(this);
  jumpscare=gameObject.AddComponent<StudyJumpscare>();jumpscare.Initialize(eye);
  eyes.AddComponent<DesignImageEffect>();Physics.SyncTransforms();DesignNavigation.Build();SetCursor(false);
 }
 public void Pause(){if(phase!=Phase.Playing)return;pauseMenu.Reset();phase=Phase.Paused;working=false;SetCursor(false);}
 public void Resume(){phase=Phase.Playing;pauseMenu.Reset();SetCursor(true);}
 public void Begin(){cameraMotion.Reset(1.6f);eye.transform.localPosition=Vector3.up*1.6f;yaw=-22;pitch=8;player.transform.rotation=Quaternion.Euler(0,yaw,0);eye.transform.localRotation=Quaternion.Euler(pitch,0,0);phase=Phase.Playing;SetCursor(true);}
 public void StartRounds(){
  if(roundsStarted)return;roundsStarted=true;SignalRounds();teacher.BeginRounds();
 }
 public void SignalRounds(){roundsNotice=5;soundscape.RoundsBell();Notice("The critique bell. He's about to make his rounds.",5);}
 public void TickDirector(float dt){if(phase!=Phase.Playing)return;noticeRemaining=Mathf.Max(0,noticeRemaining-dt);elapsed+=dt;if(!roundsStarted&&elapsed>=RoundsAt&&(!classroom||!classroom.HoldsProfessor))StartRounds();roundsNotice=Mathf.Max(0,roundsNotice-dt);}
 void SetCursor(bool locked){if(automation)return;Cursor.lockState=locked?CursorLockMode.Locked:CursorLockMode.None;Cursor.visible=!locked;}
 public void Notice(string message,float seconds=2.5f){notice=message;noticeRemaining=seconds;}
 public void Catch(){if(phase!=Phase.Playing)return;phase=Phase.Caught;working=false;SetCursor(false);soundscape.SilenceForCapture();jumpscare.Begin(teacher.head,StudyJumpscare.Kind.Professor,automation);}
 public void Accept(){if(phase!=Phase.Playing||!tasks.AllComplete)return;phase=Phase.Complete;working=false;moving=false;guide.SetNotebook(false);dismissal.Begin();SetCursor(false);}
 public void ReturnToMenu(){SetCursor(false);SceneManager.LoadScene("Studio");}
 public int UnderTable(){for(int i=0;i<tables.Count;i++){Vector3 d=player.transform.position-tables[i];if(Mathf.Abs(d.x)<1.9f&&Mathf.Abs(d.z)<1.2f&&crouching)return i;}return -1;}
 public Vector3 WorkTarget=>tasks&&tasks.Focus!=null?tasks.Focus.Position:ModelTable+Vector3.up*1.3f;
 public bool CanWork()=>phase==Phase.Playing&&tasks&&tasks.Focus!=null;
 public bool TickStamina(float dt,bool wantsSprint){
  bool sprint=wantsSprint&&!exhausted&&stamina>0;
  if(sprint){stamina=Mathf.Max(0,stamina-dt);staminaWait=StudyTuning.StaminaDelay;if(stamina<=0)exhausted=true;}
  else{staminaWait=Mathf.Max(0,staminaWait-dt);if(staminaWait<=0)stamina=Mathf.Min(4,stamina+dt*StudyTuning.StaminaRecovery);if(stamina>=.8f)exhausted=false;}return sprint;
 }
 public void SetCrouch(bool want){
  if(!want&&crouching&&Physics.CheckCapsule(player.transform.position+Vector3.up*.4f,player.transform.position+Vector3.up*1.5f,.27f,SolidMask))want=true;
  crouching=want;player.height=want?.85f:1.75f;player.center=Vector3.up*player.height*.5f;
 }
 void Update(){
  if(phase==Phase.Brief){
   if(Input.GetKeyDown(KeyCode.Escape)){ReturnToMenu();return;}
   if(Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter)){Begin();return;}
   eye.transform.position=new Vector3(0,1.85f,-9);eye.transform.LookAt(new Vector3(-1,1.6f,3));return;
  }
  if(Input.GetKeyDown(KeyCode.Escape)&&guide&&guide.NotebookOpen){guide.SetNotebook(false);return;}
  if(Input.GetKeyDown(KeyCode.Escape)){if(phase==Phase.Playing)Pause();else if(phase==Phase.Paused&&!pauseMenu.Back())Resume();}
  if(phase!=Phase.Playing)return;
  TickDirector(Time.deltaTime);if(automation)return;
  if(guide.NotebookOpen){working=false;moving=false;TickStamina(Time.deltaTime,false);return;}
  yaw+=Input.GetAxis("Mouse X")*1.7f;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*1.6f,-85,80);player.transform.rotation=Quaternion.Euler(0,yaw,0);Quaternion look=Quaternion.Euler(pitch,0,0);
  SetCrouch(Input.GetKey(KeyCode.C)||Input.GetKey(KeyCode.LeftControl));
  Vector3 input=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")).normalized;moving=input.sqrMagnitude>.01f;
  bool sprint=TickStamina(Time.deltaTime,Input.GetKey(KeyCode.LeftShift)&&moving&&!crouching);
  float speed=crouching?StudyTuning.CrouchSpeed:sprint?StudyTuning.SprintSpeed:StudyTuning.WalkSpeed;
  Vector3 beforeMove=player.transform.position;
  player.Move((player.transform.TransformDirection(input)*speed+Vector3.down*5)*Time.deltaTime);
  Vector3 velocity=player.transform.InverseTransformDirection((player.transform.position-beforeMove)/Mathf.Max(Time.deltaTime,.0001f));
  cameraMotion.Tick(eye,crouching?.68f:1.6f,look,velocity,player.isGrounded,sprint,crouching,working?1:0,Time.deltaTime);
  tasks.ReadInput(Input.GetKeyDown(KeyCode.E),Input.GetKey(KeyCode.E),Time.deltaTime);
 }
 void OnApplicationFocus(bool focus){if(!automation&&!focus&&phase==Phase.Playing)Pause();}
 void Styles(){if(title!=null)return;title=new GUIStyle(GUI.skin.label){fontSize=64,font=StudyInterface.Serif,fontStyle=FontStyle.Italic};text=new GUIStyle(GUI.skin.label){fontSize=23,wordWrap=true};small=new GUIStyle(text){fontSize=18};button=new GUIStyle(GUI.skin.button){fontSize=22};foreach(var s in new[]{title,text,small})s.normal.textColor=new Color(.91f,.87f,.76f);}
 void Panel(Rect r,float alpha=.88f){GUI.color=new Color(.025f,.04f,.045f,alpha);GUI.DrawTexture(r,white);GUI.color=Color.white;}
 void Label(float x,float y,float w,float h,string caption,GUIStyle style){StudyLettering.Draw(new Rect(x,y,w,h),caption,style.fontSize,StudyLettering.MenuInk);}
 bool MenuButton(Rect r,string caption)=>StudyInterface.Button(r,caption);
 void OnGUI(){
  if(phase==Phase.Caught&&jumpscare&&jumpscare.Active)return;
  Styles();float scale=Mathf.Min(Screen.width/1440f,Screen.height/900f);GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1440*scale)/2,(Screen.height-900*scale)/2,0),Quaternion.identity,Vector3.one*scale);
  if(phase==Phase.Brief){var command=StudyAssignmentNote.Draw(true);if(command==StudyAssignmentNote.Command.Begin)Begin();else if(command==StudyAssignmentNote.Command.Back)ReturnToMenu();return;}
  if(phase==Phase.Playing){guide.Draw();return;}
  if(phase==Phase.Paused){var command=pauseMenu.Draw(true);if(command==StudyPauseMenu.Command.Resume)Resume();else if(command==StudyPauseMenu.Command.Assignments)ReturnToMenu();return;}
  if(phase==Phase.Complete){dismissal.Draw();return;}
  StudyInterface.Background();StudyInterface.Label(new Rect(112,138,550,35),"DESIGN",true);
  StudyInterface.Heading(new Rect(106,200,700,120),"Unfinished.",74);
  if(StudyInterface.Button(new Rect(112,430,520,62),"RETRY"))Launch();
  if(StudyInterface.Button(new Rect(112,510,520,62),"ASSIGNMENTS"))ReturnToMenu();
 }
}
