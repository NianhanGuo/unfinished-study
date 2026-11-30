using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
// The two open doorways are both usable at player and ceiling height.
public sealed class DesignOfficeLayout:MonoBehaviour {
 readonly List<Object> owned=new List<Object>();
 DesignPrototype g;Transform root;Material wall,ink,wood,steel,paper,brass;
 public Light officeLamp;public Transform pen;public bool ReflectionsReady {get;private set;}
 Material Mat(string n,Color c,float gloss=.18f){var m=new Material(Shader.Find("Standard")){name=n,color=c};m.SetFloat("_Glossiness",gloss);owned.Add(m);return m;}
 GameObject Box(string n,Vector3 p,Vector3 s,Material m,bool solid=false)=>DesignPrototype.Shape(n,root,PrimitiveType.Cube,p,s,m,solid);
 public void Prop(string n,Vector3 p){var asset=Resources.Load<GameObject>("Workshop/"+n);if(asset){var o=Instantiate(asset,root,false);o.transform.localPosition=p;}}
 void Label(string words,Vector3 p,float size,Color color,Quaternion rotation){var o=new GameObject(words);o.transform.SetParent(root,false);o.transform.localPosition=p;o.transform.rotation=rotation;var t=o.AddComponent<TextMesh>();t.text=words;t.fontSize=64;t.characterSize=size*.26f;t.anchor=TextAnchor.MiddleCenter;t.color=color;var m=new Material(Resources.Load<Shader>("StudioSign"));m.mainTexture=t.font.material.mainTexture;o.GetComponent<Renderer>().sharedMaterial=m;owned.Add(m);}
 void LightAt(string n,Vector3 p,Vector3 target,Color c,float strength,float range,float angle){var o=new GameObject(n);o.transform.SetParent(root,false);o.transform.position=p;o.transform.LookAt(target);var l=o.AddComponent<Light>();l.type=LightType.Spot;l.color=c;l.intensity=strength;l.range=range;l.spotAngle=angle;l.shadows=LightShadows.Soft;l.shadowBias=.025f;l.shadowNormalBias=.15f;}
 void Table(Vector3 p){g.tables.Add(p);Prop("Worktable",p);var top=Box("Worktable collision",p+Vector3.up*1.125f,new Vector3(3.8f,.13f,2.4f),wood,true);top.GetComponent<Renderer>().enabled=false;
  foreach(float x in new[]{-1.65f,1.65f})foreach(float z in new[]{-.9f,.9f}){var leg=Box("Table foot collision",p+new Vector3(x,.52f,z),new Vector3(.14f,1.04f,.14f),steel,true);leg.GetComponent<Renderer>().enabled=false;}}
 void Cabinet(Vector3 p){Prop("Cabinet",p);var c=Box("Cabinet collision",p+Vector3.up*.53f,new Vector3(2.8f,1.06f,1.1f),wood,true);c.GetComponent<Renderer>().enabled=false;}
 void Shelf(Vector3 p){Box("Bookcase back",p+Vector3.up*1.4f,new Vector3(2.25f,2.8f,.5f),wood,true);for(int row=0;row<4;row++){Box("Shelf edge",p+new Vector3(0,.2f+row*.7f,-.32f),new Vector3(2.3f,.06f,.3f),wood);for(int b=0;b<9;b++)Box("Archive spine",p+new Vector3(-.95f+b*.235f,.46f+row*.7f,-.31f),new Vector3(.16f,.43f+(b%3)*.07f,.18f),b%3==0?paper:ink);}}
 public void Build(DesignPrototype game){g=game;root=new GameObject("Office Hours / architecture").transform;root.SetParent(transform,false);
  wall=Mat("Aged chalk plaster",new Color(.29f,.32f,.30f));ink=Mat("Oxidized charcoal",new Color(.055f,.075f,.072f));wood=Resources.Load<Material>("Workshop/Wood");steel=Resources.Load<Material>("Workshop/Steel");paper=Resources.Load<Material>("Workshop/Paper");brass=Mat("Old brass",new Color(.34f,.25f,.11f),.6f);
  var floor=new Material(Resources.Load<Material>("Workshop/Floor"));floor.mainTextureScale=new Vector2(3.5f,11);gameObject.AddComponent<WorkshopFinishLifetime>().owned=floor;
  Box("Floor",new Vector3(0,-.12f,0),new Vector3(18,.24f,22),floor,true);
  Box("Ceiling",new Vector3(0,5.7f,0),new Vector3(18,.2f,22),ink,true);
  foreach(float x in new[]{-9f,9f})Box("Side plaster wall",new Vector3(x,2.8f,0),new Vector3(.25f,5.6f,22),wall,true);
  foreach(float z in new[]{-11f,11f})Box("End plaster wall",new Vector3(0,2.8f,z),new Vector3(18,5.6f,.25f),wall,true);
  // A solid central partition conceals the professor without faking his perception.
  Box("Office partition",new Vector3(0,2.8f,3),new Vector3(9,5.6f,.25f),wall,true);
  foreach(float side in new[]{-1f,1f}){Box("Office partition end",new Vector3(side*8.25f,2.8f,3),new Vector3(1.5f,5.6f,.25f),wall,true);Box("Door lintel",new Vector3(side*6,5.4f,3),new Vector3(3,.4f,.3f),wood,true);
   foreach(float edge in new[]{4.5f,7.5f})Box("Oak door frame",new Vector3(side*edge,2.5f,2.81f),new Vector3(.12f,5,.12f),wood);
   Label(side<0?"OFFICE / TOOLS":"OFFICE / RETURN",new Vector3(side*6,3.55f,2.75f),.07f,new Color(.76f,.68f,.47f),Quaternion.identity);}
  foreach(float z in new[]{-10.7f,2.78f,10.7f})Box("Wall skirting",new Vector3(0,.16f,z),new Vector3(z==2.78f?8.9f:17.7f,.30f,.055f),wood);
  foreach(float x in new[]{-8.79f,8.79f})Box("Side skirting",new Vector3(x,.16f,0),new Vector3(.055f,.3f,21.8f),wood);
  Label("OFFICE HOURS",new Vector3(0,3.65f,2.83f),.16f,new Color(.74f,.72f,.61f),Quaternion.identity);
  Label("Borrow. Finish. Return.",new Vector3(0,3.12f,2.82f),.055f,new Color(.64f,.63f,.53f),Quaternion.identity);
  // Low mobile boards break sight while leaving the ceiling route open.
  Box("Critique screen",new Vector3(1.7f,1.65f,-.6f),new Vector3(.18f,3.3f,3.5f),Resources.Load<Material>("Workshop/Cork"),true);
  for(int z=-9;z<=9;z+=6)Box("Ceiling beam",new Vector3(0,5.32f,z),new Vector3(18,.25f,.22f),wood);
  for(int z=-8;z<=7;z+=5){Box("Night window",new Vector3(8.83f,2.8f,z),new Vector3(.04f,2.4f,2.7f),ink);foreach(float dz in new[]{-1.3f,0,1.3f})Box("Window mullion",new Vector3(8.77f,2.8f,z+dz),new Vector3(.08f,2.5f,.06f),steel);Box("Window sill",new Vector3(8.65f,1.55f,z),new Vector3(.35f,.08f,2.9f),wood);}
  Table(DesignPrototype.ModelTable);Table(new Vector3(4,0,-6));Table(DesignPrototype.OfficeDesk);
  Cabinet(DesignPrototype.Cutter);Prop("Cutter",DesignPrototype.Cutter);Cabinet(DesignPrototype.Printer);Cabinet(new Vector3(-7,0,-1));Cabinet(new Vector3(-5,0,7));
  Shelf(new Vector3(-2.8f,0,10.45f));Shelf(new Vector3(3.2f,0,10.45f));
  Box("Office aisle archive",new Vector3(3.2f,1.25f,6.5f),new Vector3(1.1f,2.5f,2.2f),wood,true);
  Prop("PaperStack",DesignPrototype.OfficeDesk+new Vector3(0,1.2f,.3f));Prop("Ruler",DesignPrototype.Cutter+new Vector3(.7f,1.07f,0));
  Box("Desk blotter",new Vector3(0,1.2f,8),new Vector3(1.5f,.015f,1),ink);
  Box("Marked papers",new Vector3(0,1.22f,8),new Vector3(.55f,.025f,.75f),paper);
  pen=Box("Professor's red pen",new Vector3(.1f,1.25f,8),new Vector3(.025f,.025f,.25f),brass).transform;
  var lampBase=Box("Office lamp base",new Vector3(1.2f,1.22f,8.6f),new Vector3(.38f,.06f,.24f),brass);
  Box("Lamp stem",new Vector3(1.2f,1.63f,8.6f),new Vector3(.035f,.8f,.035f),brass);Box("Banker's shade",new Vector3(1.2f,2.01f,8.5f),new Vector3(.6f,.22f,.35f),ink);
  LightAt("Office / warm pool",new Vector3(1.2f,1.9f,8.4f),new Vector3(0,1.2f,8),new Color(1,.64f,.29f),3.8f,8,110);
  Box("Critique pendant shade",new Vector3(-1,3.55f,6.4f),new Vector3(.48f,.16f,.48f),ink);Box("Critique pendant cable",new Vector3(-1,4.45f,6.4f),new Vector3(.018f,1.65f,.018f),ink);
  LightAt("Office / critique pool",new Vector3(-1,3.43f,6.4f),new Vector3(-1,1.3f,6.65f),new Color(1,.77f,.51f),2.4f,6.5f,76);
  LightAt("Office / silhouette rim",new Vector3(0,5.05f,10.6f),new Vector3(0,2.5f,7.8f),new Color(.58f,.67f,.74f),2.6f,10,100);
  LightAt("Model / work light",new Vector3(-3,4,-5),DesignPrototype.ModelTable,new Color(1,.78f,.5f),2.8f,12,90);
  LightAt("Workshop / cool window",new Vector3(8,4,-4),new Vector3(0,1,-3),new Color(.42f,.61f,.78f),2.1f,19,105);
  LightAt("Office / borrowed tools",new Vector3(-5,3,8),new Vector3(-5,1,7),new Color(1,.72f,.43f),2,8,85);
  LightAt("Cutter / work light",new Vector3(-6,3,-7.6f),DesignPrototype.Cutter,new Color(.8f,.89f,.86f),2.2f,8,85);
  for(int i=0;i<6;i++){var texture=Resources.Load<Texture2D>("DesignPrints/Study"+i);if(!texture)continue;var m=Mat("Pinned study",Color.white);m.mainTexture=texture;var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name="Pinned study "+i;q.transform.SetParent(root,false);q.transform.position=new Vector3(-3.4f+i*1.35f,2.35f,2.83f);q.transform.localScale=new Vector3(.85f,1.1f,1);q.GetComponent<Renderer>().sharedMaterial=m;Destroy(q.GetComponent<Collider>());}
  Label("MATERIALS",new Vector3(-7,1.55f,-.65f),.05f,new Color(.8f,.75f,.6f),Quaternion.identity);
  Label("RETURN BORROWED TOOLS",new Vector3(-5,1.8f,7.3f),.045f,new Color(.8f,.75f,.6f),Quaternion.identity);
  RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.13f,.17f,.20f);RenderSettings.ambientEquatorColor=new Color(.085f,.10f,.105f);RenderSettings.ambientGroundColor=new Color(.04f,.035f,.025f);RenderSettings.fog=true;RenderSettings.fogColor=new Color(.025f,.04f,.045f);RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.018f;
  var ambient=new SphericalHarmonicsL2();ambient.AddAmbientLight(new Color(.115f,.135f,.15f));RenderSettings.ambientProbe=ambient;RenderSettings.reflectionIntensity=.45f;
  QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowDistance=35;
  var probe=new GameObject("Room reflection").AddComponent<ReflectionProbe>();probe.transform.SetParent(root,false);probe.transform.position=new Vector3(0,2,0);probe.size=new Vector3(18,6,22);probe.mode=ReflectionProbeMode.Realtime;probe.refreshMode=ReflectionProbeRefreshMode.OnAwake;probe.resolution=128;probe.boxProjection=true;ReflectionsReady=true;
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
 void Update(){if(g&&pen&&g.phase==DesignPrototype.Phase.Playing&&g.teacher.IsGrading)pen.localPosition=new Vector3(.1f+Mathf.Sin(Time.time*11)*.09f,1.25f,8+Mathf.Sin(Time.time*2)*.05f);}
}
