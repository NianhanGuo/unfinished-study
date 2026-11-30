using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Runtime art direction for the procedural Design scene. Decoration has no colliders.
// All cloned materials and captured reflections are owned by this scene.
public sealed class DesignArtDirection : MonoBehaviour {
 readonly List<Object> owned = new List<Object>();
 DesignPrototype game;
 Material steel, plaster, trim, warmGlass, coolGlass, brass;
 public int ShadowLightCount { get; private set; }
 public bool ReflectionsReady { get; private set; }

 public void Initialize(DesignPrototype g) {
  game=g;
  steel=Surface("Charcoal enamel",new Color(.095f,.115f,.12f),.32f,.45f);
  plaster=Surface("Warm mineral plaster",new Color(.46f,.45f,.40f),.09f);
  trim=Surface("Deep petrol wainscot",new Color(.105f,.17f,.175f),.25f);
  brass=Surface("Aged brass",new Color(.42f,.29f,.13f),.35f,.7f);
  warmGlass=Surface("Opal task lamp",new Color(.85f,.73f,.53f),.3f);
  Emission(warmGlass,new Color(1,.69f,.36f)*1.8f);
  coolGlass=Surface("Night glass",new Color(.13f,.22f,.29f),.62f,.18f);
  Emission(coolGlass,new Color(.15f,.26f,.34f)*.55f);
  Architecture(); Prints(); CameraProp(); Lighting(); Materials();
  foreach(var label in g.GetComponentsInChildren<TextMesh>()) {
   if(label.text.StartsWith("THE CRITIQUE")){label.text="DESIGN STUDIO\nCRITIQUE / 02";label.characterSize=.065f;label.color=new Color(.52f,.61f,.6f);continue;}
   if(!label.text.Contains(" / "))continue;
   label.characterSize=.026f;label.color=new Color(.76f,.79f,.73f);
   var p=label.transform.position;p.y=2.92f;label.transform.position=p;
   DesignPrototype.Shape("Station wayfinding plaque",label.transform,PrimitiveType.Cube,new Vector3(0,0,.025f),new Vector3(1.25f,.22f,.03f),steel);
   foreach(float x in new[]{-.45f,.45f})DesignPrototype.Shape("Plaque suspension",label.transform,PrimitiveType.Cube,new Vector3(x,.18f,.025f),new Vector3(.008f,.18f,.008f),steel);
  }
  game.eye.allowHDR=true;
  game.eye.gameObject.AddComponent<DesignImageEffect>();
  StartCoroutine(CaptureReflections());
 }
 Material Surface(string name,Color c,float smooth,float metal=0) {
  var m=new Material(Shader.Find("Standard")){name=name,color=c};
  m.SetFloat("_Glossiness",smooth);m.SetFloat("_Metallic",metal);owned.Add(m);return m;
 }
 Material Clone(Material source,string name) {var m=new Material(source){name=name};owned.Add(m);return m;}
 void Emission(Material m,Color c) {m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c);}
 GameObject Box(string n,Vector3 p,Vector3 s,Material m) {return DesignPrototype.Shape(n,transform,PrimitiveType.Cube,p,s,m);}
 void Rod(string n,Vector3 a,Vector3 b,float r,Material m) {
  var o=DesignPrototype.Shape(n,transform,PrimitiveType.Cylinder,(a+b)*.5f,new Vector3(r,Vector3.Distance(a,b)*.5f,r),m);
  o.transform.rotation=Quaternion.FromToRotation(Vector3.up,b-a);
 }
 void Architecture() {
  // Broad material blocks establish a calm midground; fine detail stays at arm's length.
  foreach(var r in game.GetComponentsInChildren<Renderer>()) {
   if(r.name=="Side wall"||r.name=="End wall")r.sharedMaterial=plaster;
   if(r.name=="Ceiling")r.sharedMaterial=Surface("Soot-grey ceiling",new Color(.15f,.19f,.20f),.08f);
   if(r.name=="Window recess"||r.name=="Window mullion")r.enabled=false;
  }
  foreach(float x in new[]{-10.82f,10.82f}) {
   Box("Painted lower wall",new Vector3(x,.62f,0),new Vector3(.025f,1.24f,27.7f),trim);
   Box("Timber chair rail",new Vector3(x,.126f+1.13f,0),new Vector3(.065f,.055f,27.7f),steel);
   Box("Dark skirting",new Vector3(x,.07f,0),new Vector3(.065f,.14f,27.7f),steel);
  }
  foreach(float z in new[]{-13.82f,13.82f}) {
   Box("End wall dado",new Vector3(0,.62f,z),new Vector3(21.7f,1.24f,.025f),trim);
   Box("End wall rail",new Vector3(0,1.255f,z),new Vector3(21.7f,.055f,.065f),steel);
  }
  // Window panes are intentionally opaque night glass, with real interior sill geometry.
  for(int z=-9;z<=9;z+=6) {
   Box("Steel window reveal",new Vector3(10.78f,3.05f,z),new Vector3(.14f,3.15f,3.55f),steel);
   Box("Blue night glazing",new Vector3(10.69f,3.05f,z),new Vector3(.015f,2.94f,3.34f),coolGlass);
   Box("Deep window sill",new Vector3(10.58f,1.52f,z),new Vector3(.5f,.12f,3.65f),plaster);
   for(int k=-1;k<=1;k++)Box("Window steel vertical",new Vector3(10.63f,3.05f,z+k*1.1f),new Vector3(.08f,3.02f,.045f),steel);
   Box("Window transom",new Vector3(10.62f,3.45f,z),new Vector3(.09f,.065f,3.35f),steel);
   // Gentle asymmetry suggests an occupied building beyond the glass.
   Box("Window reflected strip",new Vector3(10.675f,3.72f,z-.8f),new Vector3(.018f,.065f,.64f),warmGlass);
  }
  for(int z=-12;z<=12;z+=6)foreach(float x in new[]{-10.73f,10.73f}) {
   Box("Structural wall pier",new Vector3(x,2.8f,z),new Vector3(.22f,5.3f,.23f),plaster);
   Box("Pier base",new Vector3(x,.18f,z),new Vector3(.28f,.36f,.31f),steel);
  }
  // Suspended fixtures visually explain each pool of useful working light.
  for(int i=0;i<game.stations.Length;i++) {
   var p=game.stations[i];
   Box("Pendant enamel housing",p+new Vector3(0,3.26f,0),new Vector3(1.5f,.15f,.38f),steel);
   Box("Pendant opal diffuser",p+new Vector3(0,3.17f,0),new Vector3(1.39f,.025f,.29f),warmGlass);
   foreach(float x in new[]{-.58f,.58f})Rod("Pendant braided suspension",p+new Vector3(x,3.32f,0),p+new Vector3(x,5.45f,0),.012f,steel);
   Box("Station brass label",p+new Vector3(-1.13f,.73f,-.574f),new Vector3(.28f,.105f,.008f),brass);
  }
  // Copper-coloured clamping strips articulate the pin-up screens without closing exits.
  foreach(var p in new[]{new Vector3(-3.5f,2.65f,3),new Vector3(3.5f,2.65f,-5)}) {
   foreach(float z in new[]{-3.01f,3.01f})Box("Pin-up end frame",p+new Vector3(0,0,z),new Vector3(.35f,5.3f,.045f),steel);
   Box("Pin-up lower frame",p+new Vector3(0,-2.60f,0),new Vector3(.34f,.1f,6),steel);
  }
  // Stacked studies and rolled drawings live against the wall, outside the navigation lane.
  for(int i=0;i<5;i++) {
   var o=Box("Stored mounting board",new Vector3(-10.47f+i*.035f,.86f,-9+i*.32f),new Vector3(.035f,1.7f,.95f),Resources.Load<Material>("Workshop/Paper"));
   o.transform.rotation=Quaternion.Euler(0,-6+i*3,8);
  }
 }
 void Prints() {
  int index=0;
  foreach(var r in game.GetComponentsInChildren<Renderer>()) {
   if(r.name=="Study line"||r.name=="Tutor's red annotation"||r.name=="Pinned design studies")r.enabled=false;
   if(r.name!="Critique drawing paper")continue;
   // Texture UVs on the broad X face preserve the portrait paper ratio.
   var m=Clone(Resources.Load<Material>("Workshop/Paper"),"Original design study "+index);
   m.mainTexture=Resources.Load<Texture2D>("DesignPrints/Study"+(index++%6));m.mainTextureScale=Vector2.one;
   m.SetFloat("_BumpScale",.16f);r.sharedMaterial=m;
   var p=r.transform.position;float side=Mathf.Sign(p.x-(p.x<0?-3.5f:3.5f));
   foreach(float z in new[]{-.26f,.26f})Box("Paper mounting pin",p+new Vector3(side*.02f,.55f,z),new Vector3(.02f,.025f,.025f),brass);
  }
 }
 Light Spot(string name,Vector3 p,Vector3 target,Color c,float intensity,float range,float angle,bool shadow) {
  var o=new GameObject(name);o.transform.SetParent(transform,false);o.transform.position=p;o.transform.LookAt(target);
  var l=o.AddComponent<Light>();l.type=LightType.Spot;l.color=c;l.intensity=intensity;l.range=range;l.spotAngle=angle;
  l.renderMode=LightRenderMode.ForcePixel;
  if(shadow){l.shadows=LightShadows.Soft;l.shadowStrength=.86f;l.shadowBias=.025f;l.shadowNormalBias=.15f;l.shadowNearPlane=.12f;l.shadowResolution=LightShadowResolution.Medium;ShadowLightCount++;}
  return l;
 }
 void Lighting() {
  foreach(var l in game.GetComponentsInChildren<Light>())if(l.name=="Practical light"||l.name=="Window / cool edge light")l.enabled=false;
  RenderSettings.ambientMode=AmbientMode.Trilight;
  RenderSettings.ambientSkyColor=new Color(.15f,.20f,.25f);
  RenderSettings.ambientEquatorColor=new Color(.095f,.115f,.12f);
  RenderSettings.ambientGroundColor=new Color(.065f,.055f,.044f);
  RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.055f,.075f,.09f);RenderSettings.fogDensity=.012f;
  RenderSettings.reflectionIntensity=.55f;
  // The runtime-created scene has no baked ambient probe. Explicitly populate the
  // hemispheric SH so Standard materials receive ambient light immediately.
  var ambient=new SphericalHarmonicsL2();ambient.AddAmbientLight(new Color(.24f,.27f,.29f));
  RenderSettings.ambientProbe=ambient;
  var lamp=game.eye.GetComponent<Light>();lamp.intensity=1.2f;lamp.spotAngle=78;lamp.shadowBias=.02f;lamp.shadowNormalBias=.1f;
  for(int i=0;i<game.stations.Length;i++) {
   var p=game.stations[i];Spot("Warm assignment pool "+i,p+Vector3.up*3.12f,p+Vector3.up*.8f,new Color(1,.86f,.69f),1.9f,7,92,true);
  }
  for(int z=-9;z<=9;z+=6)Spot("Window raking light",new Vector3(10.35f,3.5f,z),new Vector3(1.0f,1.5f,z-2),new Color(.46f,.66f,1),1.45f,15,100,z==-3||z==9);
  int index=0;
  foreach(var r in game.GetComponentsInChildren<Renderer>())if(r.name=="Fluorescent housing") {
   var m=Surface("Opal ceiling strip",new Color(.55f,.66f,.7f),.3f);Emission(m,new Color(.58f,.77f,.9f)*1.4f);r.sharedMaterial=m;
   var p=r.transform.position;Box("Ceiling strip reflector",p+Vector3.up*.07f,new Vector3(3.12f,.06f,.36f),steel);
   Spot("Ceiling route light "+index++,p+Vector3.down*.12f,p+Vector3.down*4,new Color(.66f,.79f,.88f),.92f,8,112,false);
  }
  // Broad upward fill reveals the professor against the ceiling without a player-following halo.
  foreach(float z in new[]{-8f,5f})Spot("Ceiling bounce",new Vector3(-8.5f,1.8f,z),new Vector3(0,5.3f,z+2),new Color(.48f,.62f,.72f),.65f,15,115,false);
  // Low-cost diffuse bounce fills: light reflected from the room, not extra fixtures.
  foreach(float z in new[]{-7f,6f}) {
   var o=new GameObject("Studio diffuse bounce");o.transform.SetParent(transform);o.transform.position=new Vector3(0,2.8f,z);
   var l=o.AddComponent<Light>();l.type=LightType.Point;l.range=12;l.intensity=.55f;l.color=new Color(.72f,.8f,.85f);
  }
 }
 GameObject Bevel(string name,Vector3 center,Vector3 size,float radius,Material material) {
  var vertices=new List<Vector3>();var normals=new List<Vector3>();var uv=new List<Vector2>();var indices=new List<int>();
  Vector3 half=size*.5f,inner=half-Vector3.one*radius;
  // Five samples per face retain planar centres and rounded, light-catching edges.
  foreach(var axis in new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back}) {
   Vector3 u=Mathf.Abs(axis.y)>.5f?Vector3.right:Vector3.up,v=Vector3.Cross(axis,u);int start=vertices.Count;
   float hu=Vector3.Dot(half,new Vector3(Mathf.Abs(u.x),Mathf.Abs(u.y),Mathf.Abs(u.z))),hv=Vector3.Dot(half,new Vector3(Mathf.Abs(v.x),Mathf.Abs(v.y),Mathf.Abs(v.z)));
   float hn=Vector3.Dot(half,new Vector3(Mathf.Abs(axis.x),Mathf.Abs(axis.y),Mathf.Abs(axis.z)));
   var us=new[]{-hu,-hu+radius,0,hu-radius,hu};var vs=new[]{-hv,-hv+radius,0,hv-radius,hv};
   for(int y=0;y<5;y++)for(int x=0;x<5;x++) {
    var p=axis*hn+u*us[x]+v*vs[y];var q=new Vector3(Mathf.Clamp(p.x,-inner.x,inner.x),Mathf.Clamp(p.y,-inner.y,inner.y),Mathf.Clamp(p.z,-inner.z,inner.z));var n=(p-q).normalized;
    vertices.Add(q+n*radius);normals.Add(n);uv.Add(new Vector2(x/4f,y/4f));
    if(x<4&&y<4){int a=start+y*5+x;indices.AddRange(new[]{a,a+1,a+5,a+1,a+6,a+5});}
   }
  }
  var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();mesh.RecalculateTangents();owned.Add(mesh);
  var go=new GameObject(name);go.transform.SetParent(transform,false);go.transform.localPosition=center;go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=material;return go;
 }
 void CameraProp() {
  foreach(var r in game.GetComponentsInChildren<Renderer>())if(r.name=="Camera body"||r.name=="Camera lens")r.enabled=false;
  var p=game.stations[2]+new Vector3(0,1.25f,0);
  var rubber=Surface("Camera leatherette",new Color(.04f,.047f,.049f),.17f);
  var alloy=Surface("Camera brushed alloy",new Color(.30f,.33f,.34f),.45f,.85f);
  var glass=Surface("Coated optical glass",new Color(.025f,.065f,.07f),.92f,.45f);
  Bevel("Camera die-cast body",p,new Vector3(.47f,.28f,.23f),.025f,steel);
  Bevel("Camera hand grip",p+new Vector3(.19f,-.005f,-.07f),new Vector3(.12f,.26f,.22f),.028f,rubber);
  Bevel("Viewfinder prism",p+new Vector3(-.04f,.16f,0),new Vector3(.16f,.10f,.18f),.02f,steel);
  for(int i=0;i<5;i++)Rod("Machined lens barrel",p+new Vector3(-.04f,0,-.12f-i*.027f),p+new Vector3(-.04f,0,-.145f-i*.027f),.17f-i*.006f,i==1?alloy:rubber);
  Rod("Front lens coating",p+new Vector3(-.04f,0,-.26f),p+new Vector3(-.04f,0,-.265f),.135f,glass);
  Rod("Shutter button",p+new Vector3(.17f,.14f,-.025f),p+new Vector3(.17f,.157f,-.025f),.035f,alloy);
 }
 void Materials() {
  var floor=game.transform.Find("Floor").GetComponent<Renderer>().sharedMaterial;
  floor.mainTextureScale=new Vector2(3,7);floor.SetFloat("_BumpScale",.24f);floor.SetFloat("_GlossMapScale",.65f);
  // Clone shared assets so the Drawing level and source materials remain untouched.
  var swaps=new Dictionary<Material,Material>();
  foreach(var r in game.GetComponentsInChildren<Renderer>()) {
   var source=r.sharedMaterial;if(!source)continue;
   if(source.name!="Wood"&&source.name!="Cork"&&source.name!="Paper"&&source.name!="Wool")continue;
   if(!swaps.TryGetValue(source,out var m)) {
    m=Clone(source,source.name+" / restrained surface");swaps[source]=m;
    if(source.name=="Cork"){m.SetFloat("_BumpScale",.2f);m.color=new Color(.74f,.78f,.76f);}
    else if(source.name=="Wood")m.SetFloat("_BumpScale",.3f);
    else if(source.name=="Paper")m.SetFloat("_BumpScale",.15f);
    else {m.SetFloat("_Glossiness",.19f);m.SetFloat("_BumpScale",.3f);}
   }
   r.sharedMaterial=m;
  }
 }
 IEnumerator CaptureReflections() {
  yield return null;
  foreach(float z in new[]{-7f,7f}) {
   var o=new GameObject("Local studio reflection");o.transform.SetParent(transform,false);o.transform.position=new Vector3(0,2.5f,z);
   var p=o.AddComponent<ReflectionProbe>();p.mode=ReflectionProbeMode.Realtime;p.refreshMode=ReflectionProbeRefreshMode.ViaScripting;
   p.timeSlicingMode=ReflectionProbeTimeSlicingMode.IndividualFaces;p.resolution=128;p.hdr=true;p.boxProjection=true;
   p.size=new Vector3(22,6,17);p.intensity=.65f;p.clearFlags=ReflectionProbeClearFlags.SolidColor;p.backgroundColor=RenderSettings.fogColor;p.farClipPlane=35;
   int id=p.RenderProbe();while(!p.IsFinishedRendering(id))yield return null;
  }
  ReflectionsReady=true;
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
}
