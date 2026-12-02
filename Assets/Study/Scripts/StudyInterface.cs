using UnityEngine;

// One material / type language for both chapters. Text remains live and readable;
// the generated artwork supplies paper, cloth and blood rather than baked controls.
public static class StudyInterface {
 public static readonly Color Ivory=new Color(.88f,.84f,.73f),Muted=new Color(.57f,.56f,.50f),Blood=new Color(.47f,.105f,.065f),Ink=new Color(.022f,.033f,.033f);
 public static readonly Color PaperTone=new Color(.61f,.49f,.31f),PaperInk=new Color(.18f,.12f,.07f);
 static Texture paperTexture;
 static Texture2D portfolio,notebook;static Font serif;static GUIStyle heading,label,small,button,slider,thumb;
 public static Texture2D Notebook=>notebook?notebook:notebook=Resources.Load<Texture2D>("UI/BloodiedNotebook");
 public static Texture2D Portfolio=>portfolio?portfolio:portfolio=Resources.Load<Texture2D>("UI/BloodiedPortfolio");
 public static Font Serif=>serif?serif:serif=Resources.Load<Font>("Georgia");
 static void Styles(){
  if(heading!=null)return;
  heading=new GUIStyle(GUI.skin.label){font=Serif,fontSize=82,fontStyle=FontStyle.Italic};heading.normal.textColor=Ivory;
  label=new GUIStyle(GUI.skin.label){font=Serif,fontSize=24};label.normal.textColor=Ivory;
  small=new GUIStyle(GUI.skin.label){fontSize=17};small.normal.textColor=Muted;
  button=new GUIStyle(label){fontSize=24,alignment=TextAnchor.MiddleLeft,padding=new RectOffset(24,10,0,0)};
  slider=new GUIStyle(GUI.skin.horizontalSlider){fixedHeight=5,margin=new RectOffset(0,0,9,9)};slider.normal.background=Texture2D.whiteTexture;
  thumb=new GUIStyle(GUI.skin.horizontalSliderThumb){fixedWidth=12,fixedHeight=23};thumb.normal.background=thumb.hover.background=thumb.active.background=Texture2D.whiteTexture;
 }
 public static void Fill(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 public static void Paper(Rect r){
  if(Notebook){
   var tint=GUI.color;GUI.color=new Color(0,0,0,.65f);GUI.DrawTexture(new Rect(r.x+5,r.y+8,r.width,r.height),Notebook);
   GUI.color=new Color(.86f,.84f,.78f,1);GUI.DrawTexture(r,Notebook);GUI.color=tint;return;
  }
  Fill(new Rect(r.x-8,r.y-5,r.width+16,r.height+15),new Color(.025f,.02f,.013f,.93f));
  if(!paperTexture){var mat=Resources.Load<Material>("Workshop/Paper");if(mat)paperTexture=mat.mainTexture;}
  Fill(r,PaperTone);if(paperTexture){GUI.color=new Color(.65f,.51f,.31f,1);GUI.DrawTexture(r,paperTexture,ScaleMode.StretchToFill);GUI.color=Color.white;}
  // Oxidised edge, not an emissive white sheet. Content remains live UI.
  for(int i=0;i<6;i++){float a=.10f*(1-i/6f);var c=new Color(.19f,.095f,.025f,a);Fill(new Rect(r.x+i*2,r.y+i*2,r.width-i*4,2),c);Fill(new Rect(r.x+i*2,r.yMax-2-i*2,r.width-i*4,2),c);Fill(new Rect(r.x+i*2,r.y+i*2,2,r.height-i*4),c);Fill(new Rect(r.xMax-2-i*2,r.y+i*2,2,r.height-i*4),c);}
 }
 public static void Background(float opacity=1){
  var old=GUI.matrix;GUI.matrix=Matrix4x4.identity;Fill(new Rect(0,0,Screen.width,Screen.height),new Color(.008f,.013f,.014f,opacity));GUI.matrix=old;
  if(Portfolio){GUI.color=new Color(1,1,1,opacity);GUI.DrawTexture(new Rect(0,0,1440,900),Portfolio,ScaleMode.ScaleAndCrop);GUI.color=Color.white;}
  Fill(new Rect(0,0,1440,900),new Color(.004f,.007f,.007f,.38f*opacity));
 }
 public static void Heading(Rect r,string text,int size=82,float verticalStretch=1){Styles();heading.fontSize=size;if(!StudyHandPaintedUI.Word(new Rect(r.x,r.y,r.width,Mathf.Min(r.height,size*1.32f)),text,Color.white,verticalStretch))StudyLettering.Draw(r,text,size,StudyLettering.MenuInk);}
 public static void Label(Rect r,string text,bool secondary=false){Styles();StudyLettering.Draw(r,text,secondary?17:24,secondary?StudyLettering.MutedInk:StudyLettering.MenuInk);}
 public static bool Button(Rect r,string text,bool selected=false,float verticalStretch=1,bool playSound=true){
  Styles();r=StudyHandPaintedUI.ButtonBounds(r,text);bool hover=r.Contains(Event.current.mousePosition)||selected;
  StudyHandPaintedUI.ButtonArt(r,text,hover,hover&&Input.GetMouseButton(0),verticalStretch);
  bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none);if(clicked&&playSound)StudyUISound.Play(text);return clicked;
 }
 public static void Volume(Rect r){
  Styles();Label(new Rect(r.x,r.y,r.width,26),"VOLUME",true);
  StudyHandPaintedUI.Stroke(new Rect(r.x,r.y+40,r.width,7),new Color(.7f,.7f,.7f));
  StudyHandPaintedUI.SliderThumb(new Rect(r.x+(r.width-24)*AudioListener.volume,r.y+30,24,26));
  GUI.color=new Color(1,1,1,0);float value=GUI.HorizontalSlider(new Rect(r.x,r.y+35,r.width,24),AudioListener.volume,0,1,slider,thumb);GUI.color=Color.white;
  if(!Mathf.Approximately(value,AudioListener.volume)){AudioListener.volume=value;StudyUISound.Play("TICK");PlayerPrefs.SetFloat("Study.Volume",value);}
 }
 public static void LoadVolume(){AudioListener.volume=Mathf.Clamp01(PlayerPrefs.GetFloat("Study.Volume",1));}
 public static void Controls(bool design,float x=112,float y=305){
  string[,] rows=design?new[,]{{"W A S D","Move"},{"MOUSE","Look"},{"SHIFT","Sprint"},{"C / CTRL","Crouch"},{"E","Interact / hold to work"},{"TAB","Sketchbook"}}:new[,]{{"W A S D","Move"},{"MOUSE","Aim the lamp"},{"SPACE / LMB","Hold to draw"},{"RELEASE","Look up / memorize"}};
  for(int i=0;i<rows.GetLength(0);i++){
   float py=y+i*49;StudyHandPaintedUI.KeyRow(new Rect(x,py+3,155,34),rows[i,0]);Label(new Rect(x+200,py,320,43),rows[i,1]);
  }
 }
}

public sealed class StudyPauseMenu {
 public enum Command { None,Resume,Assignments }
 public bool ControlsOpen {get;private set;}
 public bool NotesOpen {get;private set;}
 int selected;
 public void Reset(){ControlsOpen=false;NotesOpen=false;selected=0;}
 public bool Back(){if(NotesOpen){NotesOpen=false;selected=2;StudyUISound.Play("NOTE_CLOSE");return true;}if(!ControlsOpen)return false;ControlsOpen=false;selected=1;StudyUISound.Play("NOTE_CLOSE");return true;}
 public void ShowControls(){ControlsOpen=true;NotesOpen=false;StudyUISound.Play("NOTE_OPEN");}
 public void ShowAssignmentNote(){NotesOpen=true;ControlsOpen=false;StudyUISound.Play("NOTE_OPEN");}
 public Command Activate(int index){if(index==1){ShowControls();return Command.None;}if(index==2){ShowAssignmentNote();return Command.None;}StudyUISound.Play(index==3?"ASSIGNMENTS":"CLICK");return index==0?Command.Resume:Command.Assignments;}
 public Command Draw(bool design){
  if(NotesOpen){if(StudyAssignmentNote.Draw(design,true)==StudyAssignmentNote.Command.Back)Back();if(Event.current.type==EventType.KeyDown&&(Event.current.keyCode==KeyCode.Return||Event.current.keyCode==KeyCode.KeypadEnter)){Back();Event.current.Use();}return Command.None;}
  StudyInterface.Background();StudyInterface.Label(new Rect(112,138,550,30),design?"DESIGN":"DRAWING",true);
  StudyInterface.Heading(new Rect(106,180,650,110),ControlsOpen?"Controls":"Paused",82,1.15f);
  if(ControlsOpen){
   StudyInterface.Controls(design);if(StudyInterface.Button(new Rect(112,665,520,60),"BACK",playSound:false)){Back();}
   StudyInterface.Label(new Rect(112,788,500,32),"ESC  ·  Back",true);return Command.None;
  }
  var e=Event.current;
  if(e.type==EventType.KeyDown){if(e.keyCode==KeyCode.UpArrow){selected=(selected+3)%4;e.Use();}else if(e.keyCode==KeyCode.DownArrow){selected=(selected+1)%4;e.Use();}else if(e.keyCode==KeyCode.Return||e.keyCode==KeyCode.KeypadEnter){e.Use();return Activate(selected);}}
  string[] labels={"RESUME","CONTROLS","ASSIGNMENTS"};int[] actions={0,1,3};
  for(int i=0;i<labels.Length;i++){var r=StudyHandPaintedUI.ButtonBounds(new Rect(112,330+i*69,i==1?410:520,59),labels[i]);if(e.type==EventType.MouseMove&&r.Contains(e.mousePosition))selected=actions[i];if(StudyInterface.Button(r,labels[i],selected==actions[i],1.15f,playSound:false))return Activate(actions[i]);}
  var noteRect=new Rect(568,398,60,60);bool noteHover=noteRect.Contains(e.mousePosition)||selected==2;
  if(e.type==EventType.MouseMove&&noteRect.Contains(e.mousePosition))selected=2;
  var ink=GUI.color;GUI.color=noteHover?new Color(.83f,.35f,.28f):new Color(.69f,.59f,.52f);
  GUI.DrawTexture(new Rect(noteRect.x+5,noteRect.y+4,50,50),StudySymbols.Icon("book",true),ScaleMode.ScaleToFit);GUI.color=ink;
  if(noteHover)StudyHandPaintedUI.Stroke(new Rect(noteRect.x+4,noteRect.yMax-3,52,4),new Color(.64f,.20f,.15f));
  if(GUI.Button(noteRect,GUIContent.none,GUIStyle.none))return Activate(2);
  StudyInterface.Volume(new Rect(112,645,420,70));
  StudyInterface.Label(new Rect(112,788,550,32),"ESC  ·  Resume",true);return Command.None;
 }
}
