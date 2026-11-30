using UnityEngine;

// Presentation-only camera and lights; RestoreForPlay returns every altered gameplay setting.
public class StudyFrontEnd:MonoBehaviour {
 public enum Page { Cover, Assignments, Settings }
 public Page page;public bool Presenting{get;private set;}
 bool designControls;StudyGame game;GameObject rig;Vector3 localPosition;Quaternion localRotation;float fov,lampIntensity,fogDensity;Color ambient;
 Texture2D fade,drawingImage,designImage,titleImage;GUIStyle kicker,hero,section,cardTitle,body,action;float age,transition;
 public bool HasHandwrittenTitle=>titleImage;
 public static readonly Rect CoverTitleRect=new Rect(48,28,340,118);
 public void Initialize(StudyGame g){
  game=g;localPosition=g.eye.transform.localPosition;localRotation=g.eye.transform.localRotation;fov=g.eye.fieldOfView;lampIntensity=g.headlamp.intensity;ambient=RenderSettings.ambientLight;fogDensity=RenderSettings.fogDensity;
  fade=new Texture2D(256,1,TextureFormat.RGBA32,false);for(int i=0;i<256;i++)fade.SetPixel(i,0,new Color(.012f,.019f,.024f,Mathf.Pow(1-i/255f,1.6f)*.91f));fade.Apply();fade.wrapMode=TextureWrapMode.Clamp;
  drawingImage=Resources.Load<Texture2D>("MenuDrawing");designImage=Resources.Load<Texture2D>("MenuDesign");
  titleImage=Resources.Load<Texture2D>("UI/TitleHandPaintedScratch");
  rig=new GameObject("Cover / cinematic lighting");rig.transform.SetParent(transform);
  Spot("Warm studio key",new Vector3(-3,4,-3),new Vector3(0,1,-.5f),new Color(1,.81f,.61f),1.25f,75);
  Spot("Moonlit rim",new Vector3(4,4.8f,5),new Vector3(0,1,0),new Color(.45f,.62f,.77f),1.3f,90);
  Spot("Still-life pool",new Vector3(-2,4.5f,4),new Vector3(0,1.3f,3.2f),new Color(1,.84f,.65f),.85f,64);
  RenderSettings.ambientLight=new Color(.09f,.115f,.135f);RenderSettings.fogDensity=.015f;
  Presenting=true;g.board.gameObject.SetActive(false);g.headlamp.intensity=0;Tick(0);
 }
 void Spot(string name,Vector3 position,Vector3 target,Color color,float intensity,float angle){var o=new GameObject(name);o.transform.SetParent(rig.transform);o.transform.position=position;o.transform.LookAt(target);var l=o.AddComponent<Light>();l.type=LightType.Spot;l.range=18;l.spotAngle=angle;l.color=color;l.intensity=intensity;l.shadows=LightShadows.Soft;l.shadowResolution=UnityEngine.Rendering.LightShadowResolution.High;l.cullingMask=~(1<<9);}
 public void Tick(float dt){
  if(!Presenting)return;age+=dt;transition=Mathf.MoveTowards(transition,0,dt*2.4f);
  float orbit=-.38f+Mathf.Sin(age*.055f)*.48f;
  game.eye.transform.position=new Vector3(Mathf.Sin(orbit)*5.7f,2.18f+Mathf.Sin(age*.11f)*.12f,1.8f-Mathf.Cos(orbit)*7.5f);
  game.eye.transform.LookAt(new Vector3(.1f,1.5f,1.6f));game.eye.fieldOfView=page==Page.Cover?53:58;
  if(Input.GetKeyDown(KeyCode.Escape)&&page!=Page.Cover)ShowCover();
  if(page==Page.Cover){if(Input.GetKeyDown(KeyCode.Return))ShowAssignments();}
  else if(page==Page.Assignments){if(Input.GetKeyDown(KeyCode.Alpha1)||Input.GetKeyDown(KeyCode.Return)){StudyUISound.Play("CLICK");game.Enter();}if(Input.GetKeyDown(KeyCode.Alpha2)){StudyUISound.Play("CLICK");DesignPrototype.Launch();}}
 }
 public void ShowAssignments(){StudyUISound.Play("CLICK");page=Page.Assignments;transition=.3f;}
 public void ShowCover(){StudyUISound.Play("BACK");page=Page.Cover;transition=.3f;}
 public void RestoreForPlay(){if(!Presenting)return;Presenting=false;rig.SetActive(false);game.eye.transform.localPosition=localPosition;game.eye.transform.localRotation=localRotation;game.eye.fieldOfView=fov;game.headlamp.intensity=lampIntensity;RenderSettings.ambientLight=ambient;RenderSettings.fogDensity=fogDensity;game.board.gameObject.SetActive(true);}
 void Styles(){if(hero!=null)return;kicker=new GUIStyle(GUI.skin.label){fontSize=16};hero=new GUIStyle(kicker){font=game.serif,fontSize=112};section=new GUIStyle(hero){fontSize=58};cardTitle=new GUIStyle(hero){fontSize=44};body=new GUIStyle(kicker){fontSize=22};action=new GUIStyle(kicker){fontSize=19};foreach(var s in new[]{kicker,hero,section,cardTitle,body,action})s.normal.textColor=new Color(.91f,.88f,.79f);}
 void Fill(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 void Text(float x,float y,float w,float h,string value,GUIStyle style){StudyLettering.Draw(new Rect(x,y,w,h),value,style.fontSize,StudyLettering.MenuInk);}
 bool Link(Rect r,string label)=>StudyInterface.Button(r,label);
 void Assignment(Rect r,int number,string name,string subtitle,Texture2D image){
  bool hover=r.Contains(Event.current.mousePosition);
  float border=hover?3:1;
  Fill(new Rect(r.x-border,r.y-border,r.width+border*2,r.height+border*2),hover?new Color(.86f,.29f,.22f,1):new Color(.49f,.18f,.14f,.65f));
  Fill(r,hover?new Color(.095f,.043f,.040f,1):new Color(.027f,.042f,.046f,.98f));
  if(image)GUI.DrawTexture(new Rect(r.x,r.y,r.width,310),image,ScaleMode.ScaleAndCrop);
  Fill(new Rect(r.x,r.y+276,r.width,34),new Color(.025f,.04f,.04f,.42f));
  var label=new Rect(r.x+25,r.y+330,r.width-50,85);
  if(!StudyHandPaintedUI.ChapterTitle(label,name,hover))StudyLettering.Draw(label,name,cardTitle.fontSize,Color.white);
  if(hover)StudyHandPaintedUI.Stroke(new Rect(r.x+26,r.yMax-12,r.width-52,5),new Color(.86f,.29f,.22f,.95f));
  if(GUI.Button(r,GUIContent.none,GUIStyle.none)){StudyUISound.Play("CLICK");if(number==1)game.Enter();else DesignPrototype.Launch();}
 }
 public void Draw(){
  Styles();GUI.DrawTexture(new Rect(0,0,page==Page.Cover?720:1120,900),fade);
  if(page==Page.Cover){
   if(titleImage){var old=GUI.color;GUI.color=StudyHandPaintedUI.PaintTint;GUI.DrawTexture(CoverTitleRect,titleImage,ScaleMode.ScaleToFit);GUI.color=old;}
   else if(!StudyHandPaintedUI.Word(CoverTitleRect,"UNFINISHED STUDY",Color.white))StudyInterface.Heading(new Rect(54,40,360,160),"Unfinished\nStudy",48);
   if(Link(new Rect(56,655,250,65),"BEGIN"))ShowAssignments();
   if(StudyInterface.Button(new Rect(56,735,250,52),"SETTINGS"))page=Page.Settings;
   if(StudyInterface.Button(new Rect(56,797,250,52),"QUIT"))Application.Quit();
  }else if(page==Page.Assignments){
   Fill(new Rect(0,28,1440,837),new Color(.011f,.023f,.027f,.63f));
   Assignment(new Rect(94,222,606,435),1,"Drawing","",drawingImage);
   Assignment(new Rect(740,222,606,435),2,"Design","",designImage);
   if(StudyInterface.Button(new Rect(94,780,250,52),"BACK"))ShowCover();
  }else{
   StudyInterface.Background();StudyInterface.Label(new Rect(112,138,550,30),"UNFINISHED STUDY",true);StudyInterface.Heading(new Rect(106,180,650,110),"Settings");
   StudyInterface.Volume(new Rect(112,325,430,70));
   StudyInterface.Label(new Rect(112,438,550,32),"CHAPTER CONTROLS",true);
   if(StudyInterface.Button(new Rect(112,486,300,50),"DRAWING",!designControls))designControls=false;
   if(StudyInterface.Button(new Rect(460,486,300,50),"DESIGN",designControls))designControls=true;
   // Keep settings concise; the full control sheet is available while paused.
   StudyInterface.Label(new Rect(112,565,560,36),designControls?"SHIFT · Sprint     C / CTRL · Crouch":"MOUSE · Aim     SPACE / LMB · Draw",true);
   StudyInterface.Label(new Rect(112,611,560,36),designControls?"E · Interact     TAB · Sketchbook":"WASD · Move     ESC · Pause",true);
   if(StudyInterface.Button(new Rect(112,705,520,62),"BACK"))page=Page.Cover;
  }
  if(transition>0)Fill(new Rect(0,0,1440,900),new Color(.01f,.02f,.025f,transition));
 }
 void OnDestroy(){if(fade)Destroy(fade);}
}
