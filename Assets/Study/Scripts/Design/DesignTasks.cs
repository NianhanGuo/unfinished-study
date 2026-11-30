using System.Collections.Generic;
using UnityEngine;
// Inventory and three independent repairs. Every use validates aim, reach and solid occlusion.
public sealed class DesignTasks:MonoBehaviour {
 public sealed class Item {public string Id,Name;public Vector3 Position;public GameObject Visual;public bool Taken;}
 public static readonly string[] TaskNames={"BASE — glue + office clamp","FACADE — cut a new panel","DISPLAY — 2 sketches + printed label"};
 readonly List<Object> owned=new List<Object>();
 readonly List<Item> items=new List<Item>();readonly HashSet<string> inventory=new HashSet<string>();readonly bool[] done=new bool[3];
 DesignPrototype g;Material paper,ink,steel,amber;GameObject facade,baseBlock,display;float cut,printClock,cutNoiseWait;bool printerStarted,printed;
 public bool Inspected {get;private set;} public Item Focus {get;private set;} public bool AllComplete=>done[0]&&done[1]&&done[2];public bool Printing=>printerStarted&&!printed;
 public float CutProgress=>cut;public float PrintRemaining=>printClock;public bool Completed(int i)=>done[i];
 public bool Has(string id)=>inventory.Contains(id);public Item Find(string id)=>items.Find(i=>i.Id==id);
 public string TaskStatus(int n){
  if(n==0)return done[0]?"BASE — repaired":Has("glue")&&Has("clamp")?"BASE — repair at model":Has("glue")?"BASE — borrow office clamp":Has("clamp")?"BASE — find glue":"BASE — find glue + office clamp";
  if(n==1)return done[1]?"FACADE — installed":Has("cut panel")?"FACADE — install panel at model":Has("board")?"FACADE — cut board at cutter":"FACADE — find a board";
  int sketches=(Has("sketch A")?1:0)+(Has("sketch B")?1:0);
  if(done[2])return "DISPLAY — assembled";
  if(sketches<2)return "DISPLAY — find sketches ("+sketches+"/2)";
  return Has("label")?"DISPLAY — assemble at model":Printing?"DISPLAY — printing ("+Mathf.CeilToInt(printClock)+"s)":printed?"DISPLAY — collect printed label":"DISPLAY — start label printer";
 }
 public string InventoryText=>"CARRYING  /  "+(inventory.Count==0?"Nothing yet":string.Join(" · ",inventory));
 public string Prompt {get {if(Focus==null)return "";string id=Focus.Id;
  if(id=="inspect")return Inspected?(AllComplete?"E — present your finished model":"Three repairs. Any order. Read the cards on the model."):"E — inspect your unfinished model";
  if(id=="base")return done[0]?"Base repaired":Has("clamp")&&Has("glue")?"E — glue and clamp the base":"Base needs GLUE + the OFFICE CLAMP";
  if(id=="facade")return done[1]?"Facade installed":Has("cut panel")?"E — install the new facade":"Facade needs a CUT PANEL (board → cutter)";
  if(id=="display")return done[2]?"Display complete":HasDisplay()?"E — assemble the display":"Display needs TWO SKETCHES + PRINTED LABEL";
  if(id=="cutter")return Has("cut panel")||done[1]?"Panel is ready":Has("board")?"HOLD E — cut panel  "+Mathf.FloorToInt(cut/2.4f*100)+"%  /  NOISY":"Cutter needs a BOARD from materials";
  if(id=="printer")return printed?"E — take printed label":Printing?"Printing… "+Mathf.CeilToInt(printClock)+"s":"E — print your model label (8 seconds)  /  NOISY";
  if(id=="clamp")return "E — borrow office clamp  /  NOISY DRAWER";
  return "E — take "+Focus.Name;}}
 GameObject Shape(string n,Vector3 p,Vector3 scale,Material m)=>DesignPrototype.Shape(n,transform,PrimitiveType.Cube,p,scale,m);
 Material Mat(Color c){var m=new Material(Shader.Find("Standard"));m.color=c;owned.Add(m);return m;}
 Item Add(string id,string name,Vector3 p,Vector3 scale,Material m){var item=new Item{Id=id,Name=name,Position=p,Visual=Shape(name,p,scale,m)};items.Add(item);return item;}
 void Card(string text,Vector3 p){var o=new GameObject(text);o.transform.SetParent(transform,false);o.transform.position=p;o.transform.rotation=Quaternion.Euler(65,0,0);var t=o.AddComponent<TextMesh>();t.text=text;t.fontSize=48;t.characterSize=.011f;t.anchor=TextAnchor.MiddleCenter;t.color=new Color(.16f,.12f,.07f);var m=new Material(Resources.Load<Shader>("StudioSign"));m.mainTexture=t.font.material.mainTexture;o.GetComponent<Renderer>().sharedMaterial=m;owned.Add(m);}
 public void Initialize(DesignPrototype game){g=game;paper=Resources.Load<Material>("Workshop/Paper");steel=Resources.Load<Material>("Workshop/Steel");ink=Mat(new Color(.055f,.09f,.08f));amber=Mat(new Color(.67f,.39f,.1f));
  Add("glue","glue",new Vector3(-7.65f,1.19f,-1),new Vector3(.18f,.25f,.13f),paper);
  Add("board","board",new Vector3(-6.6f,1.12f,-1),new Vector3(.7f,.04f,.7f),paper);
  Add("clamp","office clamp",new Vector3(-5,1.2f,7),new Vector3(.4f,.10f,.18f),steel);Shape("Clamp screw",new Vector3(-5.16f,1.27f,7),new Vector3(.035f,.24f,.035f),steel).transform.SetParent(Find("clamp").Visual.transform,true);
  Add("sketch A","sketch A",new Vector3(3.3f,1.22f,-6.55f),new Vector3(.5f,.02f,.6f),paper);
  Add("sketch B","sketch B",new Vector3(5,1.22f,-5.4f),new Vector3(.5f,.02f,.6f),paper);
  foreach(string id in new[]{"sketch A","sketch B"}){var item=Find(id);for(int j=0;j<4;j++)Shape("Pencil drawing",item.Position+new Vector3(0,.012f,-.15f+j*.1f),new Vector3(.32f-j*.04f,.005f,.015f),ink).transform.SetParent(item.Visual.transform,true);}
  Add("cutter","cutter",DesignPrototype.Cutter+new Vector3(0,1.13f,0),new Vector3(.65f,.025f,.55f),paper);
  Add("printer","label printer",DesignPrototype.Printer+new Vector3(0,1.28f,0),new Vector3(.9f,.4f,.65f),ink);Shape("Printer paper slot",DesignPrototype.Printer+new Vector3(0,1.14f,-.4f),new Vector3(.6f,.035f,.25f),paper);
  var p=DesignPrototype.ModelTable;
  baseBlock=Shape("Unstable model base",p+new Vector3(-.45f,1.26f,.15f),new Vector3(1.3f,.09f,1),paper);baseBlock.transform.rotation=Quaternion.Euler(0,0,-5);
  for(int i=0;i<4;i++)Shape("Architectural model rib",p+new Vector3(-.95f+i*.33f,1.55f,.35f),new Vector3(.035f,.55f,.5f),paper);
  facade=Shape("Replacement facade",p+new Vector3(-.45f,1.58f,-.07f),new Vector3(1.35f,.56f,.035f),paper);facade.SetActive(false);
  display=Shape("Finished display",p+new Vector3(1,1.27f,.35f),new Vector3(.7f,.035f,.85f),paper);display.SetActive(false);
  Add("base","base repair",p+new Vector3(-1.2f,1.23f,-.65f),new Vector3(.35f,.02f,.25f),amber);
  Add("facade","facade repair",p+new Vector3(-.35f,1.23f,-.65f),new Vector3(.35f,.02f,.25f),amber);
  Add("display","display repair",p+new Vector3(.65f,1.23f,-.65f),new Vector3(.35f,.02f,.25f),amber);
  Add("inspect","assignment card",p+new Vector3(1.45f,1.23f,-.65f),new Vector3(.35f,.02f,.3f),paper);
  Card("BASE",Find("base").Position+Vector3.up*.04f);Card("FACADE",Find("facade").Position+Vector3.up*.04f);Card("DISPLAY",Find("display").Position+Vector3.up*.04f);Card("BRIEF",Find("inspect").Position+Vector3.up*.04f);
  Card("PRINT LABEL",DesignPrototype.Printer+new Vector3(0,1.52f,-.23f));Card("CUT PANEL",DesignPrototype.Cutter+new Vector3(0,1.18f,-.35f));
 }
 public bool Reachable(Item i){if(i==null||i.Taken||g.phase!=DesignPrototype.Phase.Playing)return false;Vector3 d=i.Position-g.eye.transform.position;return d.magnitude<=2.35f&&Vector3.Angle(g.eye.transform.forward,d)<24&&!Physics.Linecast(g.eye.transform.position,i.Position,DesignPrototype.SolidMask);}
 public void UpdateFocus(){Focus=null;float best=999;foreach(var i in items)if(Reachable(i)){float score=Vector3.Angle(g.eye.transform.forward,i.Position-g.eye.transform.position);if(score<best){best=score;Focus=i;}}}
 bool HasDisplay()=>Has("sketch A")&&Has("sketch B")&&Has("label");
 void Sound(string clip,float volume=.5f){g.soundscape.PlayAction(clip,Focus!=null?Focus.Position:g.WorkTarget,volume);}
 void Repair(int n){done[n]=true;Sound("Place");g.Notice(AllComplete?"Your model is ready. Present it using the BRIEF card.":"Repair complete. Keep going.");}
 public bool TryUse(string id){var i=Find(id);if(!Reachable(i))return false;Focus=i;
  if(id=="inspect"){if(AllComplete)g.Accept();else{Inspected=true;if(g.guide)g.guide.OpenFromModel();}return true;}
  if(id=="base"){if(done[0])return false;if(!Has("glue")||!Has("clamp")){if(g.guide)g.guide.OpenFromModel();return false;}inventory.Remove("glue");inventory.Remove("clamp");baseBlock.transform.rotation=Quaternion.identity;Shape("Installed clamp",DesignPrototype.ModelTable+new Vector3(-1.15f,1.33f,.1f),new Vector3(.1f,.22f,.25f),steel);Repair(0);return true;}
  if(id=="facade"){if(done[1])return false;if(!Has("cut panel")){if(g.guide)g.guide.OpenFromModel();return false;}inventory.Remove("cut panel");facade.SetActive(true);Repair(1);return true;}
  if(id=="display"){if(done[2])return false;if(!HasDisplay()){if(g.guide)g.guide.OpenFromModel();return false;}inventory.Remove("sketch A");inventory.Remove("sketch B");inventory.Remove("label");display.SetActive(true);for(int j=0;j<4;j++)Shape("Display diagram",display.transform.position+new Vector3(0,.022f,-.23f+j*.15f),new Vector3(.5f-j*.07f,.005f,.03f),ink);Repair(2);return true;}
  if(id=="cutter")return false;
  if(id=="printer"){if(printed){inventory.Add("label");i.Taken=true;Sound("Place",.25f);g.Notice("Printed label collected.");return true;}if(Printing)return false;printerStarted=true;printClock=8;Sound("Printer",.5f);g.teacher.Hear(i.Position,10);g.Notice("Printing takes 8 seconds. You can leave it running.");return true;}
  inventory.Add(id);i.Taken=true;i.Visual.SetActive(false);Sound(id=="clamp"?"Drawer":"Place",id=="clamp"?.6f:.25f);
  if(id=="clamp"){g.teacher.Hear(i.Position,10);g.Notice(g.teacher.mode==DesignSpider.Mode.OfficeListen?"The drawer scraped. His pen stopped.":"Clamp collected. The drawer scraped.",3);}else g.Notice(i.Name+" collected.");return true;
 }
 public void ReadInput(bool pressed,bool held,float dt){g.working=false;UpdateFocus();if(g.phase!=DesignPrototype.Phase.Playing||Focus==null){cutNoiseWait=0;return;}
  if(pressed&&Focus.Id!="cutter")TryUse(Focus.Id);
  if(held&&Focus.Id=="cutter"&&Has("board")&&!Has("cut panel")&&!g.moving){
   g.working=true;cutNoiseWait-=dt;if(cutNoiseWait<=0){g.teacher.Hear(Focus.Position,10);cutNoiseWait=.8f;}
   cut=Mathf.Min(2.4f,cut+dt);if(cut>=2.4f){inventory.Remove("board");inventory.Add("cut panel");g.working=false;Sound("Cut1",.7f);g.Notice("Panel cut. Install it on the model's FACADE card.");}
  }else cutNoiseWait=0;
 }
 public void Tick(float dt){if(g.phase!=DesignPrototype.Phase.Playing)return;if(Printing){printClock=Mathf.Max(0,printClock-dt);if(printClock<=0){printed=true;g.Notice("The printer has finished. Collect your label.",3);}}}
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
 void Update(){Tick(Time.deltaTime);}
}
