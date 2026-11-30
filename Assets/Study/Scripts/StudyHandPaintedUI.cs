using System.Collections.Generic;
using UnityEngine;

// UV slices preserve the generated transparent paint, including its irregular edges.
public static class StudyHandPaintedUI {
 static Texture2D words,controls;
 public static Texture2D Words=>words?words:words=Resources.Load<Texture2D>("UI/HandPaintedWordsCrimson");
 public static Texture2D Controls=>controls?controls:controls=Resources.Load<Texture2D>("UI/HandPaintedControls");
 public static bool Ready=>Words&&Controls;
 public static readonly Color PaintTint=new Color(.72f,.54f,.54f,1);
 static readonly Dictionary<string,Rect> labels=new Dictionary<string,Rect>{
  {"UNFINISHED STUDY",new Rect(6,6,930,567)},
  {"PAUSED",new Rect(948,30,580,340)}, {"CONTROLS",new Rect(967,370,560,150)},
  {"BEGIN",new Rect(25,585,398,150)}, {"SETTINGS",new Rect(485,584,540,151)}, {"DRAWING",new Rect(1050,584,480,151)},
  {"RESUME",new Rect(20,738,410,128)}, {"ASSIGNMENTS",new Rect(466,738,570,128)}, {"DESIGN",new Rect(1060,738,470,128)},
  {"RETRY",new Rect(20,875,407,130)}, {"BACK",new Rect(510,875,485,130)}, {"QUIT",new Rect(1100,875,415,130)}
 };
 static readonly Dictionary<string,Rect> keys=new Dictionary<string,Rect>{
  {"W",new Rect(30,562,162,163)}, {"A",new Rect(200,562,163,163)}, {"S",new Rect(374,562,164,163)}, {"D",new Rect(550,562,162,163)},
  {"SHIFT",new Rect(728,562,324,163)}, {"SPACE",new Rect(1074,562,440,163)},
  {"E",new Rect(25,741,169,182)}, {"C",new Rect(210,741,167,182)}, {"CTRL",new Rect(395,741,323,182)},
  {"TAB",new Rect(734,741,266,182)}, {"ESC",new Rect(1010,741,278,182)}, {"MOUSE",new Rect(1300,720,209,211)},
  {"LMB",new Rect(1300,720,209,211)}
 };
 static void Slice(Texture2D texture,Rect source,Rect target,Color color,bool fit=true){
  if(!texture||Event.current.type!=EventType.Repaint)return;
  if(fit){float scale=Mathf.Min(target.width/source.width,target.height/source.height);target=new Rect(target.x,target.y+(target.height-source.height*scale)*.5f,source.width*scale,source.height*scale);}
  var old=GUI.color;GUI.color=color;
  // Source coordinates belong to the authored 1536 x 1024 sheet, independent
  // of texture import resizing or platform quality settings.
  GUI.DrawTextureWithTexCoords(target,texture,new Rect(source.x/1536f,1-source.yMax/1024f,source.width/1536f,source.height/1024f),true);GUI.color=old;
 }
 public static bool Word(Rect target,string text,Color color,float verticalStretch=1){
  string id=text.Trim().Replace('\n',' ').ToUpperInvariant();
  if(!Words||!labels.TryGetValue(id,out var source))return false;
  color*=PaintTint;
  if(id=="UNFINISHED STUDY")Slice(Words,source,target,color);
  else Slice(Words,source,new Rect(target.x,target.y-target.height*(verticalStretch-1)*.5f,LabelWidth(id,target.height),target.height*verticalStretch),color,false);
  return true;
 }
 public static bool Key(Rect target,string key){if(!Controls||!keys.TryGetValue(key,out var source))return false;Slice(Controls,source,target,Color.white);return true;}
 public static bool ChapterTitle(Rect target,string text,bool selected){
  string id=text.ToUpperInvariant();
  if(!Words||!labels.TryGetValue(id,out var source))return false;
  // Keep the authored whole-word brushwork and its natural aspect ratio.
  // These large chapter labels need stronger ink than secondary menu text.
  Slice(Words,source,target,selected?new Color(1.18f,.90f,.85f,1):new Color(.94f,.78f,.76f,1));
  return true;
 }
 public static void Stroke(Rect target,Color color){Slice(Controls,new Rect(418,948,455,35),target,color,false);}
 public static void Arrow(Rect target,Color color){Slice(Controls,new Rect(125,234,232,90),target,color);}
 public static void SliderThumb(Rect target){Slice(Controls,new Rect(932,921,104,93),target,Color.white);}
 public const float ButtonLetterHeight=40;
 public static float LabelWidth(string text,float height)=>StudyLettering.MeasureWidth(text,height*.84f);
 public static Rect ButtonBounds(Rect r,string text)=>new Rect(r.x,r.y,Mathf.Max(r.width,LabelWidth(text,ButtonLetterHeight)+52),r.height);
 public static void ButtonArt(Rect r,string text,bool hover,bool pressed,float verticalStretch=1){
  // Every button uses the same cap height. Longer words grow to the right;
  // the matching hit rectangle grows with them instead of shrinking the art.
  float height=ButtonLetterHeight,width=LabelWidth(text,height);
  var textRect=new Rect(r.x+26,r.y+(r.height-height)*.5f,width,height);
  Color tint=pressed?new Color(.82f,.82f,.82f):hover?new Color(1.18f,1.08f,1.06f):Color.white;
  if(!Word(textRect,text,tint,verticalStretch))StudyLettering.Draw(new Rect(textRect.x,textRect.y,width+4,height*1.4f),text,height*.84f,tint*PaintTint);
  Stroke(new Rect(textRect.x-3,r.yMax-5,width+6,5),new Color(.85f,.18f,.12f,hover?.92f:.48f));
  if(hover)Arrow(new Rect(r.x-9,r.y+r.height*.35f,29,r.height*.3f),new Color(.85f,.18f,.12f));
 }
 public static void KeyRow(Rect r,string binding){
  var tokens=binding.Split(' ');float x=r.x;
  foreach(string key in tokens){
   if(key=="/"){StudyLettering.Draw(new Rect(x,r.y+6,12,r.height-9),"/",15,Color.white);x+=15;continue;}
   if(string.IsNullOrEmpty(key))continue;
   float width=key.Length==1?r.height:key=="MOUSE"||key=="LMB"?r.height:Mathf.Min(77,r.height*key.Length*.55f);
   var target=new Rect(x,r.y,width,r.height);
   if(!Key(target,key))StudyLettering.Draw(target,key,17,Color.white,false,true);x+=width+3;
  }
 }
}
