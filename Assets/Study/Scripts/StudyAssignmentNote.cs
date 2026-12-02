using UnityEngine;

// Shared chapter briefing, also readable from pause. No game state or timer is
// changed here: each chapter owns the explicit acknowledgement and transition.
public static class StudyAssignmentNote {
 public enum Command {None,Begin,Back}
 static readonly Color pencil=new Color(.21f,.16f,.12f,.92f),red=new Color(.39f,.075f,.045f,.76f);
 static void Text(float x,float y,float width,float height,string text,float size=23)=>StudyNoteLettering.Draw(new Rect(x,y,width,height),text,size);
 static void Rule(float x,float y,float width)=>StudySymbols.Stroke(new Vector2(x,y),new Vector2(x+width,y-2),red,1.5f);
 static void Icon(string id,float x,float y){var old=GUI.color;GUI.color=new Color(.60f,.51f,.43f);GUI.DrawTexture(new Rect(x,y,76,76),StudySymbols.Icon(id));GUI.color=old;}
 static void Step(float y,string number,string icon,string heading,string body){
  Icon(icon,195,y+14);Text(206,y-14,64,26,number,17);Text(290,y,465,34,heading,25);Rule(290,y+37,230);Text(290,y+48,465,102,body,22);
 }
 static void Key(float y,string binding,string action){StudyHandPaintedUI.KeyRow(new Rect(875,y,170,29),binding);StudyNoteLettering.Draw(new Rect(1048,y+2,220,34),action,19,false);}
 static bool Button(Rect r,string caption,bool playSound=true){
  bool hover=r.Contains(Event.current.mousePosition);Text(r.x+14,r.y+8,r.width-28,r.height-12,caption,27);Rule(r.x+9,r.yMax-4,r.width-18);
  if(hover)StudySymbols.Stroke(new Vector2(r.x-12,r.y+20),new Vector2(r.x+1,r.y+25),red,2);
  bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none);if(clicked&&playSound)StudyUISound.Play(caption);return clicked;
 }
 public static Command Draw(bool design,bool review=false){
  StudyInterface.Fill(new Rect(0,0,1440,900),new Color(.009f,.013f,.012f,.76f));
  var old=GUI.color;GUI.color=new Color(0,0,0,.55f);GUI.DrawTexture(new Rect(123,70,1210,776),StudyInterface.Notebook);GUI.color=Color.white;
  GUI.DrawTexture(new Rect(115,62,1210,776),StudyInterface.Notebook);GUI.color=old;
  Text(201,112,560,28,design?"ASSIGNMENT 02 / NOTES TO MYSELF":"ASSIGNMENT 01 / NOTES TO MYSELF",18);
  Text(198,155,570,70,design?"DESIGN":"DRAWING",48);Rule(200,228,555);
  Text(201,249,568,65,design?"Repair your model: base, facade and display. Any order.":"Finish 3 drawings. Fill all 3 progress sheets at the top left.",24);
  if(design){
   Step(325,"01","book","START AT YOUR MODEL","Find your model ahead and left. Aim at its book card and press E.");
   Step(475,"02","glue","COLLECT AND REPAIR","TAB: map and recipes.\nCollect. Cut. Print.\nBring parts to your model.");
   Step(625,"03","display","HAND IT IN","All 3 done? Press E on the\nbook card to submit.");
   Text(874,145,382,80,"THE PROFESSOR IS WORKING.",27);
   Text(874,235,382,150,"The clamp is in his office. Stay out of sight. Noise attracts him.",23);
   Text(874,365,382,118,"Spotted? Run around tables. Break his view, then crouch. Move if he reaches.",21);
   Key(490,"W A S D","MOVE");Key(526,"MOUSE","LOOK");Key(562,"E","USE / HOLD TO CUT");Key(598,"SHIFT","SPRINT");Key(634,"C / CTRL","CROUCH");Key(670,"TAB","MAP / RECIPES");
  }else{
   Step(335,"01","eye","LOOK AND REMEMBER","Aim your lamp at a numbered subject until the circle fills.");
   Step(470,"02","pencil","PUT IT ON PAPER","Hold SPACE or left mouse to draw from memory.");
   Step(585,"03","eye","LOOK UP AGAIN","Release to look up. Refill your memory, then draw again. Finish all 3 sheets.");
   Text(874,145,382,80,"KEEP THEM IN THE LIGHT.",27);
   Text(874,235,382,150,"Your lamp stops skeletons. Drawing leaves you exposed. Look up often, and check behind you.",23);
   Icon("eye",1020,393);Rule(875,480,375);
   Key(505,"W A S D","MOVE");Key(546,"MOUSE","LOOK / AIM LAMP");Key(587,"SPACE / LMB","HOLD TO DRAW");Key(628,"ESC","PAUSE");
   Text(874,680,380,32,"LET GO TO LOOK UP.",21);
  }
  Text(209,786,690,26,"ESC pauses. Use the notebook icon to read this again.",16);
  if(review){if(Button(new Rect(1035,745,220,51),"BACK",false))return Command.Back;}
  else{
   if(Button(new Rect(204,737,165,43),"BACK"))return Command.Back;
   if(Button(new Rect(1035,745,220,51),"BEGIN"))return Command.Begin;
   Text(1050,804,205,24,"OR PRESS ENTER",15);
  }
  return Command.None;
 }
}
