using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class DesignVisualGuide:MonoBehaviour {
 DesignPrototype g;readonly List<Object> owned=new List<Object>();readonly List<Renderer> markers=new List<Renderer>();
 readonly Dictionary<string,Renderer> tags=new Dictionary<string,Renderer>();readonly List<Transform> needRings=new List<Transform>();
 Material red,cream;GUIStyle small,title,note;public bool NotebookOpen {get;private set;}
 public const string MapHint="Red dot: you. Match the room's symbols to the repairs on the left.";
 public int DiagramTags=>tags.Count;public int VisibleNeedRings {get{int n=0;foreach(var t in needRings)if(t.gameObject.activeSelf)n++;return n;}}
 public void Initialize(DesignPrototype game){
  g=game;red=new Material(Shader.Find("Standard")){color=new Color(.39f,.045f,.026f)};red.SetFloat("_Glossiness",.1f);owned.Add(red);
  cream=new Material(Resources.Load<Material>("Workshop/Paper")){color=new Color(.8f,.76f,.63f)};owned.Add(cream);
  foreach(var text in g.GetComponentsInChildren<TextMesh>()){
   // Use physical objects, light and pictograms for navigation, never room labels.
   text.gameObject.SetActive(false);
  }
  foreach(var t in g.GetComponentsInChildren<Transform>())if(t.name.StartsWith("Mounted sign / ")||t.name=="Office sign mounting board")t.gameObject.SetActive(false);
  foreach(string id in new[]{"glue","board","clamp","sketch A","sketch B","cutter","printer","base","facade","display","inspect"}){
   var item=g.tasks.Find(id);string icon=id=="inspect"?"book":id;var mat=new Material(cream);mat.mainTexture=StudySymbols.PaperIcon(icon);mat.mainTextureScale=Vector2.one;owned.Add(mat);
   var tag=GameObject.CreatePrimitive(PrimitiveType.Quad);tag.name="Physical diagram / "+id;tag.transform.SetParent(item.Visual.transform,true);tag.transform.position=item.Position+new Vector3(0,id=="printer"?.21f:id=="clamp"?.17f:.025f,0);tag.transform.rotation=Quaternion.Euler(90,0,0);tag.transform.localScale=new Vector3(.20f,.20f,1); // reset world size after parenting below
   tag.transform.SetParent(transform,true);tag.transform.localScale=new Vector3(.20f,.20f,1);tag.transform.SetParent(item.Visual.transform,true);Destroy(tag.GetComponent<Collider>());
   var r=tag.GetComponent<Renderer>();r.sharedMaterial=mat;r.shadowCastingMode=ShadowCastingMode.Off;tags[id]=r;
   // The four flat model cards become actual pictograms at tabletop height.
   if(id=="base"||id=="facade"||id=="display"||id=="inspect")tag.transform.position=new Vector3(item.Position.x,1.242f,item.Position.z);
   if(id=="glue"||id=="board"||id.StartsWith("sketch"))tag.transform.position=new Vector3(item.Position.x,item.Visual.GetComponent<Renderer>().bounds.max.y+.005f,item.Position.z);
  }
  foreach(string id in new[]{"base","facade","display"}){
   var item=g.tasks.Find(id);var o=new GameObject("Red pencil / unfinished card");o.transform.SetParent(transform,false);o.transform.position=item.Position+Vector3.up*.014f;
   var line=o.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=40;line.widthMultiplier=.007f;line.sharedMaterial=red;line.shadowCastingMode=ShadowCastingMode.Off;
   for(int i=0;i<40;i++){float a=i*Mathf.PI/20;line.SetPosition(i,new Vector3(Mathf.Cos(a)*.163f,0,Mathf.Sin(a)*.112f));}needRings.Add(o.transform);
  }
  // Reveal the display's missing layout even before its finished mesh exists.
  var outline=DesignPrototype.Shape("Empty display / pencil layout",transform,PrimitiveType.Cube,DesignPrototype.ModelTable+new Vector3(1,1.207f,.35f),new Vector3(.77f,.005f,.92f),cream);
  var print=new Material(cream);print.mainTexture=StudySymbols.PaperIcon("display");owned.Add(print);outline.GetComponent<Renderer>().sharedMaterial=print;
 }
 public void SetNotebook(bool open){NotebookOpen=open&&g.phase==DesignPrototype.Phase.Playing;g.working=false;}
 public void OpenFromModel(){SetNotebook(true);}
 public void ClearForDismissal(){foreach(var r in tags.Values)if(r)r.enabled=false;foreach(var t in needRings)t.gameObject.SetActive(false);}
 void Update(){
  if(g.phase!=DesignPrototype.Phase.Playing){NotebookOpen=false;return;}
  if(!g.automation&&Input.GetKeyDown(KeyCode.Tab))SetNotebook(!NotebookOpen);
  for(int i=0;i<needRings.Count;i++)needRings[i].gameObject.SetActive(!g.tasks.Completed(i));
  foreach(var pair in tags){var item=g.tasks.Find(pair.Key);if(item.Taken)continue;var mat=pair.Value.sharedMaterial;bool near=Vector3.Distance(g.eye.transform.position,item.Position)<3.4f;mat.color=near?new Color(.92f,.83f,.62f):new Color(.68f,.65f,.54f);}
 }
 void Fill(Rect r,Color color){GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
 void Line(Vector2 a,Vector2 b,Color c,float w=2){StudySymbols.Stroke(a,b,c,w);}
 void DrawIcon(string id,Rect r,bool obtained){GUI.color=obtained?new Color(.65f,.40f,.24f,1):new Color(.85f,.78f,.65f,.90f);GUI.DrawTexture(r,StudySymbols.Icon(id,false,r.width<=46));GUI.color=Color.white;}
 bool Owned(string id)=>g.tasks.Has(id)||(id=="glue"||id=="clamp")&&g.tasks.Completed(0)||(id=="board"||id=="cut panel")&&g.tasks.Completed(1)||(id=="sketch A"||id=="sketch B"||id=="label")&&g.tasks.Completed(2);
 public void Draw(){
  if(small==null){small=new GUIStyle(GUI.skin.label){fontSize=18};small.normal.textColor=StudyInterface.Ivory;title=new GUIStyle(small){fontSize=23};note=new GUIStyle(GUI.skin.label){font=StudyInterface.Serif,fontSize=19,wordWrap=true};note.normal.textColor=StudyInterface.PaperInk;}
  if(NotebookOpen){
   Fill(new Rect(0,0,1440,900),new Color(.012f,.015f,.012f,.40f));StudyInterface.Paper(new Rect(244,116,952,642));
   Color ink=StudyInterface.PaperInk;string[][] needs={new[]{"glue","clamp"},new[]{"board","cutter","cut panel"},new[]{"sketch A","sketch B","printer","label"}};
   for(int row=0;row<3;row++){
    float y=160+row*180;string goal=new[]{"base","facade","display"}[row];DrawIcon(goal,new Rect(265,y,108,108),g.tasks.Completed(row));
    GUI.color=ink;StudyLettering.Draw(new Rect(273,y+113,200,30),goal,18,StudyLettering.PaperInk);GUI.color=Color.white;
    for(int i=0;i<needs[row].Length;i++){string id=needs[row][i];DrawIcon(id,new Rect(398+i*92,y+16,79,79),Owned(id));}
    // Recipes use arrows for processing and plus signs for combining materials.
    Line(new Vector2(392,y+60),new Vector2(375,y+60),ink,2);Line(new Vector2(375,y+60),new Vector2(382,y+54),ink,2);Line(new Vector2(375,y+60),new Vector2(382,y+66),ink,2);
    for(int i=0;i<needs[row].Length-1;i++){float x=479+i*92;Line(new Vector2(x,y+60),new Vector2(x+10,y+60),ink,1);
     if(row==1||(row==2&&i==2)){Line(new Vector2(x+10,y+60),new Vector2(x+6,y+56),ink,1);Line(new Vector2(x+10,y+60),new Vector2(x+6,y+64),ink,1);}else Line(new Vector2(x+5,y+55),new Vector2(x+5,y+65),ink,1);
    }
    Line(new Vector2(385,y+124),new Vector2(767,y+124),new Color(.43f,.12f,.07f,.55f),1);
    if(g.tasks.Completed(row)){Line(new Vector2(328,y+24),new Vector2(345,y+44),StudyInterface.Blood,3);Line(new Vector2(345,y+44),new Vector2(377,y+3),StudyInterface.Blood,3);}
   }
   // A hand-drawn room plan shows material locations, never the professor.
   Rect map=new Rect(842,178,300,420);System.Func<Vector3,Vector2> point=p=>new Vector2(map.x+(p.x+9)/18*map.width,map.y+(11-p.z)/22*map.height);
   Vector3[] corners={new Vector3(-9,0,-11),new Vector3(9,0,-11),new Vector3(9,0,11),new Vector3(-9,0,11)};for(int i=0;i<4;i++)Line(point(corners[i]),point(corners[(i+1)%4]),ink,3);
   foreach(var a in new[]{new Vector2(-9,-7.5f),new Vector2(-4.5f,4.5f),new Vector2(7.5f,9)})Line(point(new Vector3(a.x,0,3)),point(new Vector3(a.y,0,3)),ink,3);
   foreach(string id in new[]{"glue","board","clamp","sketch A","sketch B","cutter","printer"}){var item=g.tasks.Find(id);if(item.Taken)continue;var p=point(item.Position);var offset=id=="glue"?new Vector2(-9,-5):id=="board"?new Vector2(9,5):Vector2.zero;if(offset!=Vector2.zero)Line(p,p+offset,ink,1);p+=offset;DrawIcon(id,new Rect(p.x-17,p.y-17,34,34),true);}
   var player=point(g.player.transform.position);GUI.color=StudyInterface.Blood;GUI.DrawTexture(new Rect(player.x-15,player.y-15,30,30),StudySymbols.Icon("location",true));GUI.color=Color.white;
   var model=point(DesignPrototype.ModelTable);DrawIcon("base",new Rect(model.x-23,model.y-23,46,46),true);
   StudyLettering.Draw(new Rect(842,620,300,78),MapHint,18,StudyLettering.PaperInk,true);
   GUI.color=ink;StudyLettering.Draw(new Rect(1040,712,135,30),"TAB : CLOSE",16,StudyLettering.PaperInk);GUI.color=Color.white;return;
  }
  Fill(new Rect(718,448,4,4),new Color(.85f,.81f,.70f));
  var focus=g.tasks.Focus;
  if(focus!=null){GUI.color=new Color(.9f,.85f,.7f);GUI.DrawTexture(new Rect(683,478,33,33),StudySymbols.Icon(focus.Id=="inspect"?"book":focus.Id,true));GUI.color=Color.white;StudyLettering.Draw(new Rect(728,482,55,35),"E",20,StudyLettering.MenuInk);
   if(focus.Id=="cutter"&&g.tasks.Has("board")){Fill(new Rect(680,520,80,3),new Color(.3f,.3f,.3f));Fill(new Rect(680,520,80*g.tasks.CutProgress/2.4f,3),StudyInterface.Ivory);}
   if(focus.Id=="printer"&&g.tasks.Printing){Fill(new Rect(680,520,80,3),new Color(.3f,.3f,.3f));Fill(new Rect(680,520,80*(1-g.tasks.PrintRemaining/8),3),StudyInterface.Ivory);}
  }
  if(g.elapsed<12||g.tasks.Inspected){GUI.color=new Color(.85f,.81f,.71f,.7f);GUI.DrawTexture(new Rect(1345,825,34,34),StudySymbols.Icon("book",true));GUI.color=Color.white;StudyLettering.Draw(new Rect(1382,829,58,30),"TAB",18,StudyLettering.MenuInk);}
  if(g.stamina<3.95f){Fill(new Rect(660,857,120,3),new Color(.3f,.3f,.3f,.6f));Fill(new Rect(660,857,120*g.stamina/4,3),StudyInterface.Ivory);}
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
}
