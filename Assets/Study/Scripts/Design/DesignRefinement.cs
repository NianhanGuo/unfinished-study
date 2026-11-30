using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Authored dressing is scoped to this level. Small props never change the stealth routes.
public sealed class DesignRefinement : MonoBehaviour {
 readonly List<Object> owned=new List<Object>();
 Transform root; Material plaster,paint,metal,trim,paper;
 public int LibraryInstances {get;private set;}
 public int RainWindows {get;private set;}
 Material Copy(Material source,Color color){var m=new Material(source){color=color};owned.Add(m);return m;}
 GameObject Box(string name,Vector3 p,Vector3 scale,Material mat){return DesignPrototype.Shape(name,root,PrimitiveType.Cube,p,scale,mat,false);}
 // Meter-scaled UVs keep plaster grain the same size on a narrow pier and a long wall.
 void Project(Renderer r,Material mat,float tile){
  var filter=r.GetComponent<MeshFilter>();if(!filter)return;
  var mesh=Instantiate(filter.sharedMesh);mesh.name="Meter-scaled "+r.name;owned.Add(mesh);
  var v=mesh.vertices;var normals=mesh.normals;var uv=new Vector2[v.Length];
  for(int i=0;i<v.Length;i++){var p=r.transform.TransformPoint(v[i]);var n=r.transform.TransformDirection(normals[i]);
   if(Mathf.Abs(n.y)>.7f)uv[i]=new Vector2(p.x,p.z)/tile;
   else if(Mathf.Abs(n.x)>.7f)uv[i]=new Vector2(p.z,p.y)/tile;
   else uv[i]=new Vector2(p.x,p.y)/tile;
  }
  mesh.uv=uv;mesh.RecalculateTangents();filter.sharedMesh=mesh;r.sharedMaterial=mat;
 }
 GameObject Prop(string id,Vector3 position,float yaw=0,float scale=1){
  var prefab=Resources.Load<GameObject>("DesignLibrary/"+id);if(!prefab){Debug.LogError("Missing Design library: "+id);return null;}
  var o=Instantiate(prefab,root,false);o.transform.position=position;o.transform.localRotation=Quaternion.Euler(0,yaw,0);o.transform.localScale=Vector3.one*scale;LibraryInstances++;return o;
 }
 void Chair(Vector3 p,float yaw){var o=Prop("painted_wooden_chair_02",p,yaw,.83f);if(!o)return;
  // Only chairs against the perimeter are solid; none occupy a door or table escape lane.
  o.layer=8;var c=o.AddComponent<BoxCollider>();c.center=new Vector3(0,.55f,0);c.size=new Vector3(.53f,1.1f,.52f);
 }
 void Rail(Vector3 p,Vector3 s){Box("Painted picture rail",p,s,trim);}
 void Lamp(Vector3 p,float yaw,string existingLight,Vector3 target,float power){
  var lamp=Prop("desk_lamp_arm_01",p,yaw,1.08f);if(!lamp)return;
  var lightObject=GameObject.Find(existingLight);if(!lightObject)return;var light=lightObject.GetComponent<Light>();
  // Use the actual bulb geometry instead of an invisible light several metres above the lamp.
  foreach(var r in lamp.GetComponentsInChildren<Renderer>())if(r.sharedMaterial.name.Contains("light")){light.transform.position=r.bounds.center+Vector3.down*.045f;break;}
  light.transform.LookAt(target);light.color=new Color(1,.78f,.55f);light.intensity=power;light.range=7;light.spotAngle=105;light.shadowNormalBias=.08f;
 }
 void Sheet(Vector3 p,float yaw,int index){
  var m=Copy(paper,new Color(.68f,.64f,.53f));m.mainTexture=Resources.Load<Texture2D>("DesignPrints/Study"+index);
  var o=Box("Discarded design study",p,new Vector3(.44f,.003f,.58f),m);o.transform.rotation=Quaternion.Euler(0,yaw,0);
 }
 public void Build(DesignPrototype game){
  root=new GameObject("Design / refined studio").transform;root.SetParent(transform,false);
  plaster=Copy(Resources.Load<Material>("DesignLibrary/worn_plaster_wall"),new Color(.76f,.76f,.67f));plaster.SetFloat("_BumpScale",1.15f);
  paint=Copy(plaster,new Color(.28f,.40f,.37f));paint.SetFloat("_BumpScale",.6f);
  metal=Copy(Resources.Load<Material>("DesignLibrary/rusty_painted_metal"),new Color(.4f,.44f,.42f));
  trim=Copy(Resources.Load<Material>("Workshop/Wood"),new Color(.23f,.27f,.25f));
  paper=Resources.Load<Material>("Workshop/Paper");
  foreach(var r in game.layout.GetComponentsInChildren<Renderer>()){
   string n=r.name;
   if(n=="Side plaster wall"||n=="End plaster wall"||n.StartsWith("Office partition"))Project(r,plaster,1.8f);
   if(n=="Archive spine"||n=="Office lamp base"||n=="Lamp stem"||n=="Banker's shade"||n=="Bookcase back")r.enabled=false;
   if(n=="Window mullion")Project(r,metal,.5f);
  }
  // Different finishes at hand height, with raised rails catching grazing light.
  foreach(float x in new[]{-8.858f,8.858f}){
   var dado=Box("Scuffed painted dado",new Vector3(x,.82f,0),new Vector3(.025f,1.35f,21.7f),paint);Project(dado.GetComponent<Renderer>(),paint,1.8f);
   Rail(new Vector3(x,1.52f,0),new Vector3(.07f,.065f,21.7f));
   Rail(new Vector3(x,5.05f,0),new Vector3(.12f,.12f,21.7f));
  }
  foreach(float z in new[]{-10.858f,10.858f,2.858f,3.142f}){
   float width=Mathf.Abs(z)<4?8.9f:17.7f;
   var dado=Box("Scuffed painted dado",new Vector3(0,.82f,z),new Vector3(width,1.35f,.025f),paint);Project(dado.GetComponent<Renderer>(),paint,1.8f);
   Rail(new Vector3(0,1.52f,z),new Vector3(width,.065f,.07f));Rail(new Vector3(0,5.05f,z),new Vector3(width,.12f,.12f));
  }
  // Books have real paper edges, worn covers and irregular silhouettes.
  foreach(float x in new[]{-2.8f,3.2f}){
   Box("Archive recessed back",new Vector3(x,1.4f,10.70f),new Vector3(2.25f,2.8f,.08f),trim);
   foreach(float side in new[]{-1f,1f})Box("Archive side stile",new Vector3(x+side*1.12f,1.4f,10.37f),new Vector3(.10f,2.8f,.7f),trim);
   Box("Archive crown",new Vector3(x,2.86f,10.35f),new Vector3(2.42f,.12f,.78f),trim);
   for(int row=0;row<4;row++)for(int side=0;side<2;side++)Prop("book_encyclopedia_set_01",new Vector3(x-.49f+side*.96f,.233f+row*.7f,10.18f),180,1.65f);
  }
  Chair(new Vector3(-8.30f,0,-9.7f),100);Chair(new Vector3(-8.25f,0,9.5f),80);Chair(new Vector3(8.25f,0,9.3f),-80);
  Lamp(new Vector3(1.88f,1.07f,8.45f),90,"Office / warm pool",new Vector3(0,1.22f,8),2.15f);
  Lamp(new Vector3(-3.88f,1.07f,-4.5f),-90,"Model / work light",new Vector3(-2,1.3f,-4),2.4f);
  Lamp(new Vector3(-7.38f,.93f,-7.25f),-90,"Cutter / work light",new Vector3(-6,1.15f,-7),2.0f);
  Prop("stationery_supplies",new Vector3(.95f,1.22f,7.65f),15,1.45f);
  Prop("stationery_supplies",new Vector3(-3.15f,1.2f,-3.6f),-20,1.25f);
  Prop("stationery_supplies",new Vector3(5.2f,1.2f,-6.7f),140,1.4f);
  Sheet(new Vector3(3.7f,1.202f,-6.15f),-13,2);Sheet(new Vector3(3.82f,1.207f,-6.04f),6,3);
  Sheet(new Vector3(-.95f,1.203f,8.20f),-8,0);
  // Fine ceiling conduits and wall fixtures give the creature a scale reference.
  for(int i=0;i<3;i++){
   Box("Ceiling service conduit",new Vector3(-7.9f+i*.18f,5.47f,0),new Vector3(.045f,.045f,21.5f),metal);
  }
  foreach(float z in new[]{-8f,-1f,7f}){
   Prop("industrial_wall_lamp",new Vector3(-8.70f,3.6f,z),90,1.7f);
   var o=new GameObject("Wall fixture / amber spill");o.transform.SetParent(root,false);o.transform.position=new Vector3(-8.38f,3.95f,z);var l=o.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(1,.67f,.38f);l.intensity=.65f;l.range=4;l.shadows=LightShadows.None;
   Box("Fixture conduit",new Vector3(-8.8f,4.7f,z),new Vector3(.035f,1.4f,.035f),metal);
  }
  // Obscured glass carries slow rain, never a misleading visible route outside.
  for(int z=-8;z<=7;z+=5)foreach(float y in new[]{2.8f,4.02f})Box("Window crossbar",new Vector3(8.76f,y,z),new Vector3(.08f,.055f,2.7f),metal);
  var glass=new Material(Resources.Load<Shader>("DesignRainGlass"));owned.Add(glass);
  foreach(var r in game.layout.GetComponentsInChildren<Renderer>())if(r.name=="Night window"){r.sharedMaterial=glass;RainWindows++;}
  var rim=GameObject.Find("Office / silhouette rim").GetComponent<Light>();rim.intensity=1.9f;
  rim.transform.position=new Vector3(3.4f,4.85f,10.35f);rim.transform.LookAt(new Vector3(0,4.25f,8.1f));rim.spotAngle=64;rim.shadowNormalBias=.06f;
  var window=GameObject.Find("Workshop / cool window").GetComponent<Light>();window.intensity=1.85f;
  // Grazing light from the high window catches ceiling contacts and shoulders
  // while the central aisle and the professor's front remain in shadow.
  var ceilingSpill=new GameObject("Window / grazing ceiling spill").AddComponent<Light>();ceilingSpill.transform.SetParent(root,false);
  ceilingSpill.transform.position=new Vector3(8.1f,4.05f,-3);ceilingSpill.transform.LookAt(new Vector3(2.7f,5.1f,-2.6f));
  ceilingSpill.type=LightType.Spot;ceilingSpill.range=12;ceilingSpill.spotAngle=58;ceilingSpill.color=new Color(.49f,.64f,.76f);ceilingSpill.intensity=.95f;
  ceilingSpill.shadows=LightShadows.Soft;ceilingSpill.shadowBias=.025f;ceilingSpill.shadowNormalBias=.06f;
  Box("Office sign mounting board",new Vector3(0,3.65f,2.86f),new Vector3(3.2f,.5f,.04f),trim);
  var subtitle=GameObject.Find("Borrow. Finish. Return.");if(subtitle)subtitle.SetActive(false);
  var fill=new GameObject("Reflected office lamplight");fill.transform.SetParent(root,false);fill.transform.position=new Vector3(0,2.1f,7.8f);var bounce=fill.AddComponent<Light>();bounce.type=LightType.Point;bounce.color=new Color(1,.77f,.55f);bounce.intensity=.35f;bounce.range=5;bounce.shadows=LightShadows.None;
  RefineTasks(game);
  PhysicalLabel("MATERIALS",new Vector3(-7,.74f,-1.568f),new Vector2(1.45f,.26f),.62f);
  PhysicalLabel("RETURN BORROWED TOOLS",new Vector3(-5,.74f,6.432f),new Vector2(2.35f,.23f),.62f);
  foreach(float side in new[]{-1f,1f})PhysicalLabel(side<0?"OFFICE / TOOLS":"OFFICE / RETURN",new Vector3(side*6,5.4f,2.83f),new Vector2(2.8f,.30f),1);
  foreach(var text in game.layout.GetComponentsInChildren<TextMesh>()){
   var r=text.GetComponent<Renderer>();var m=new Material(Resources.Load<Shader>("DesignPhysicalSign"));m.mainTexture=r.sharedMaterial.mainTexture;r.sharedMaterial=m;owned.Add(m);
  }
 }
 void PhysicalLabel(string name,Vector3 p,Vector2 size,float scale){
  var o=GameObject.Find(name);if(!o)return;o.transform.position=p;o.transform.localScale=Vector3.one*scale;
  Box("Mounted sign / "+name,p+Vector3.forward*.018f,new Vector3(size.x,size.y,.025f),trim);
 }
 void TaskPart(Transform parent,string name,PrimitiveType shape,Vector3 p,Vector3 scale,Material m){
  var o=DesignPrototype.Shape(name,root,shape,p,scale,m);if(name=="Printer paper feed")o.transform.rotation=Quaternion.Euler(0,0,90);o.transform.SetParent(parent,true);
 }
 void RefineTasks(DesignPrototype game){
  var bottle=game.tasks.Find("glue");bottle.Visual.GetComponent<Renderer>().enabled=false;
  var plastic=Copy(paper,new Color(.67f,.65f,.55f));plastic.SetFloat("_Glossiness",.23f);
  var cap=Copy(metal,new Color(.54f,.18f,.075f));cap.SetFloat("_GlossMapScale",.35f);
  // Rounded squeeze bottle with shoulder, narrow nozzle and a contrasting cap.
  TaskPart(bottle.Visual.transform,"Glue bottle",PrimitiveType.Cylinder,bottle.Position,new Vector3(.13f,.09f,.13f),plastic);
  TaskPart(bottle.Visual.transform,"Glue shoulder",PrimitiveType.Sphere,bottle.Position+Vector3.up*.075f,new Vector3(.128f,.08f,.128f),plastic);
  TaskPart(bottle.Visual.transform,"Glue nozzle",PrimitiveType.Cylinder,bottle.Position+Vector3.up*.14f,new Vector3(.035f,.045f,.035f),cap);
  bottle.Visual.transform.position+=Vector3.down*.10f;
  game.tasks.Find("board").Visual.transform.position+=Vector3.down*.10f;
  var clamp=game.tasks.Find("clamp");clamp.Visual.GetComponent<Renderer>().enabled=false;
  foreach(var r in clamp.Visual.GetComponentsInChildren<Renderer>())r.enabled=false;
  var p=clamp.Position;
  TaskPart(clamp.Visual.transform,"Clamp cast spine",PrimitiveType.Cube,p+new Vector3(-.14f,0,0),new Vector3(.05f,.25f,.09f),metal);
  foreach(float y in new[]{-.11f,.11f})TaskPart(clamp.Visual.transform,"Clamp jaw",PrimitiveType.Cube,p+new Vector3(-.02f,y,0),new Vector3(.25f,.045f,.09f),metal);
  TaskPart(clamp.Visual.transform,"Clamp threaded screw",PrimitiveType.Cylinder,p+new Vector3(.08f,-.035f,0),new Vector3(.023f,.13f,.023f),metal);
  TaskPart(clamp.Visual.transform,"Clamp swivel pad",PrimitiveType.Cylinder,p+new Vector3(.08f,.06f,0),new Vector3(.07f,.014f,.07f),metal);
  TaskPart(clamp.Visual.transform,"Clamp screw handle",PrimitiveType.Cube,p+new Vector3(.08f,-.18f,0),new Vector3(.18f,.018f,.018f),metal);
  foreach(var id in new[]{"sketch A","sketch B"}){
   var item=game.tasks.Find(id);var mat=Copy(paper,new Color(.75f,.73f,.65f));mat.mainTexture=Resources.Load<Texture2D>("DesignPrints/Study"+(id=="sketch A"?1:4));item.Visual.GetComponent<Renderer>().sharedMaterial=mat;
   var s=item.Visual.transform.localScale;s.y=.004f;item.Visual.transform.localScale=s;item.Visual.transform.position+=Vector3.down*.035f;
   foreach(Transform child in item.Visual.transform)child.gameObject.SetActive(false);
  }
  var printer=game.tasks.Find("printer");var at=printer.Position;
  for(int i=0;i<6;i++)TaskPart(printer.Visual.transform,"Printer ventilation slot",PrimitiveType.Cube,at+new Vector3(-.452f,.045f,-.18f+i*.055f),new Vector3(.005f,.065f,.016f),trim);
  TaskPart(printer.Visual.transform,"Printer paper feed",PrimitiveType.Cylinder,at+new Vector3(0,-.12f,-.31f),new Vector3(.055f,.275f,.055f),metal);
  TaskPart(printer.Visual.transform,"Printer control button",PrimitiveType.Sphere,at+new Vector3(.27f,.205f,-.13f),new Vector3(.05f,.012f,.05f),cap);
  foreach(string id in new[]{"base","facade","display","inspect"}){
   var item=game.tasks.Find(id);var v=item.Visual.transform;var size=v.localScale;size.y=.004f;v.localScale=size;var pos=v.position;pos.y=1.186f;v.position=pos;
   string words=id=="inspect"?"BRIEF":id.ToUpperInvariant();var label=GameObject.Find(words);if(label){pos=label.transform.position;pos.y=1.198f;label.transform.position=pos;}
  }
  var pages=GameObject.Find("Marked papers");if(pages){var s=pages.transform.localScale;s.y=.006f;pages.transform.localScale=s;}
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
}
