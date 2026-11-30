using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Small, physically shaped wear belongs to the room, never to the interaction layer.
// Every generated mesh/material is owned by this scene; paper stays on its pickup root.
public sealed class DesignMaterialDetails : MonoBehaviour {
 readonly List<Object> owned=new List<Object>();
 DesignPrototype game; Transform root; Material wood,edge,plaster,rawPlaster;
 ParticleSystem dust; bool paused; int scuffIndex;
 public int CurledSheets {get;private set;}
 public int CeilingScars {get;private set;}
 public int DustBursts {get;private set;}
 public int LiveDust=>dust?dust.particleCount:0;
 Material Clone(Material source,Color color){var m=new Material(source){color=color};owned.Add(m);return m;}
 GameObject Box(string n,Vector3 p,Vector3 s,Material m)=>DesignPrototype.Shape(n,root,PrimitiveType.Cube,p,s,m);
 GameObject MeshObject(string name,Transform parent,List<Vector3> v,List<int> indices,List<Vector2> uv,Material mat){
  var mesh=new Mesh{name=name};mesh.SetVertices(v);mesh.SetTriangles(indices,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();owned.Add(mesh);
  var o=new GameObject(name);o.transform.SetParent(parent,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=mat;return o;
 }
 public void Build(DesignPrototype g){
  game=g;root=new GameObject("Design / handled materials").transform;root.SetParent(transform,false);
  wood=Clone(Resources.Load<Material>("Workshop/Wood"),new Color(.31f,.25f,.17f));
  edge=Clone(Resources.Load<Material>("DesignLibrary/rusty_painted_metal"),new Color(.30f,.34f,.32f));
  plaster=Clone(Resources.Load<Material>("DesignLibrary/worn_plaster_wall"),new Color(.40f,.43f,.39f));
  rawPlaster=Clone(plaster,new Color(.66f,.61f,.48f));
  WorkSurfaces();Paper();Screen();Ceiling();CreateDust();
 }
 void Paper(){
  // Work on a snapshot: generated sheets must never be processed again.
  foreach(var r in game.GetComponentsInChildren<MeshRenderer>()){
   if(r.name!="Discarded design study"&&r.name!="sketch A"&&r.name!="sketch B"&&r.name!="Marked papers")continue;
   bool lowerStack=r.name=="Discarded design study"&&r.transform.position.x>3&&r.transform.position.x<3.75f;
   bool upperStack=r.name=="Discarded design study"&&r.transform.position.x>3.75f;
   if(lowerStack||upperStack)r.transform.position+=new Vector3(.15f,0,.08f);
   var bounds=r.bounds;float w=bounds.size.x,l=bounds.size.z;
   // Rotated rectangles use their actual local dimensions, not world AABBs.
   var b=r.GetComponent<MeshFilter>().sharedMesh.bounds;
   w=b.size.x*Mathf.Abs(r.transform.lossyScale.x);l=b.size.z*Mathf.Abs(r.transform.lossyScale.z);
   var material=Clone(r.sharedMaterial,r.sharedMaterial.color);material.SetFloat("_Glossiness",.08f);material.SetFloat("_GlossMapScale",.18f);
   const int nx=24,nz=20;var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
   int seed=CurledSheets++;float baseY=bounds.max.y+.0015f;
   var relief=game.GetComponent<StudySurfaceRelief>();
   // The paper bridges dents; it must not intersect the uneven wood or cutting mat.
   for(int z=0;z<=4;z++)for(int x=0;x<=4;x++){
    var q=r.transform.position+r.transform.rotation*new Vector3((x/4f-.5f)*w,0,(z/4f-.5f)*l);
    baseY=Mathf.Max(baseY,relief.SurfaceHeight(q)+.002f);
    if(Mathf.Abs(q.x-4.02f)<.59f&&Mathf.Abs(q.z+6)<.365f)baseY=Mathf.Max(baseY,1.210f);
   }
   // These two overlapping discarded studies share one stable stack, with only
   // the upper page curled. Their original world placement determines the layer.
   if(upperStack)baseY+=.004f;
   for(int face=0;face<2;face++)for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){
    float u=x/(float)nx,q=z/(float)nz,corner=(seed%2==0?u:1-u)*q;
    float curl=(lowerStack?.001f:.030f)*Mathf.Pow(corner,8)+(lowerStack?.001f:.008f)*Mathf.Pow(1-q,12)*Mathf.Pow(u,3);
    float crease=.0018f*Mathf.Exp(-Mathf.Pow((u-.62f-q*.1f)/.035f,2));
    v.Add(new Vector3((u-.5f)*w,curl+crease-face*.0008f,(q-.5f)*l));uv.Add(new Vector2(u,q));
    if(x<nx&&z<nz){int a=v.Count-1;if(face==0)t.AddRange(new[]{a,a+nx+1,a+1,a+1,a+nx+1,a+nx+2});else t.AddRange(new[]{a,a+1,a+nx+1,a+1,a+nx+2,a+nx+1});}
   }
   var o=MeshObject("Paper / curled corner and pressed fold",root,v,t,uv,material);
   o.transform.position=new Vector3(r.transform.position.x,baseY,r.transform.position.z);o.transform.rotation=r.transform.rotation;
   o.transform.SetParent(r.transform,true);r.enabled=false;
  }
 }
 Material WorkMaterial(string name,Color c,float grid){
  var m=new Material(Resources.Load<Shader>("DesignWorkSurface")){name=name,color=c};m.SetFloat("_Grid",grid);
  m.SetTexture("_BumpMap",Resources.Load<Material>("DesignLibrary/worn_plaster_wall").GetTexture("_BumpMap"));owned.Add(m);return m;
 }
 void WorkSurfaces(){
  var mat=WorkMaterial("Scored self-healing cutting mat",new Color(.085f,.18f,.16f),1);
  // The side table's rear half stays clear of the two collectible sketches.
  Vector3 p=new Vector3(4.02f,1.207f,-6.0f);float w=1.18f,l=.73f;
  Box("Cutting mat / worn rubber edge",p-Vector3.up*.004f,new Vector3(w,.008f,l),edge);
  var o=MeshObject("Cutting mat / ruled and scored face",root,new List<Vector3>{new Vector3(-w/2,0,-l/2),new Vector3(-w/2,0,l/2),new Vector3(w/2,0,l/2),new Vector3(w/2,0,-l/2)},new List<int>{0,1,2,0,2,3},new List<Vector2>{Vector2.zero,new Vector2(0,l),new Vector2(w,l),new Vector2(w,0)},mat);o.transform.position=p;
  var blotter=GameObject.Find("Desk blotter");if(blotter){var leather=WorkMaterial("Pressed leather desk blotter",new Color(.095f,.070f,.048f),0);blotter.GetComponent<Renderer>().sharedMaterial=leather;}
 }
 void Screen(){
  var screen=GameObject.Find("Critique screen");if(!screen)return;var r=screen.GetComponent<Renderer>();
  r.sharedMaterial=Clone(r.sharedMaterial,new Color(.55f,.47f,.34f));r.sharedMaterial.mainTextureScale=new Vector2(1.8f,1.8f);
  // Upright frame and low feet explain the screen's weight without widening collision.
  foreach(float z in new[]{-2.35f,1.15f}){
   Box("Screen / scuffed oak stile",new Vector3(1.7f,1.65f,z),new Vector3(.23f,3.3f,.075f),wood);
   Box("Screen / steel low foot",new Vector3(1.7f,.075f,z),new Vector3(.64f,.09f,.12f),edge);
   foreach(float x in new[]{1.45f,1.95f}){var wheel=DesignPrototype.Shape("Screen / rubber castor",root,PrimitiveType.Cylinder,new Vector3(x,.055f,z),new Vector3(.095f,.025f,.095f),edge);wheel.transform.rotation=Quaternion.Euler(0,0,90);}
  }
  foreach(float y in new[]{.14f,3.27f})Box("Screen / worn oak rail",new Vector3(1.7f,y,-.6f),new Vector3(.23f,.075f,3.58f),wood);
  // Sparse exposed splinters catch light along the lower edge.
  var endgrain=Clone(wood,new Color(.53f,.39f,.24f));
  foreach(float y in new[]{.23f,1.07f,2.91f}){
   var v=new List<Vector3>{new Vector3(1.820f,y,-2.37f),new Vector3(1.820f,y+.14f,-2.365f),new Vector3(1.824f,y+.09f,-2.343f),new Vector3(1.820f,y+.035f,-2.35f)};
   MeshObject("Screen / jagged exposed grain",root,v,new List<int>{0,1,2,0,2,3},new List<Vector2>{Vector2.zero,Vector2.up,Vector2.one,Vector2.right},endgrain);
  }
 }
 void Ceiling(){
  // Fixed scars occur where the heavy creature grips beams. Lath stays recessed
  // behind a broken plaster lip; no random full-room grunge overlay is used.
  var rng=new System.Random(70110);
  foreach(var p in new[]{new Vector3(-.8f,5.57f,8.9f),new Vector3(6.05f,5.57f,.7f),new Vector3(5.8f,5.57f,-8.4f),new Vector3(-6.0f,5.57f,-8.3f)}){
   int n=32;var outer=new Vector3[n];var inner=new Vector3[n];var fracture=new Vector3[n];
   for(int i=0;i<n;i++){float a=i*Mathf.PI*2/n,rr=.72f+(float)rng.NextDouble()*.45f;outer[i]=p+new Vector3(Mathf.Cos(a)*.57f*rr,0,Mathf.Sin(a)*.37f*rr);inner[i]=p+(outer[i]-p)*(.74f+(float)rng.NextDouble()*.20f)+Vector3.up*.022f;fracture[i]=Vector3.Lerp(outer[i],inner[i],.68f)+Vector3.down*(.002f+(float)rng.NextDouble()*.012f);}
   var v=new List<Vector3>{p+Vector3.up*.023f};var uv=new List<Vector2>{Vector2.zero};var tri=new List<int>();
   for(int i=0;i<n;i++){v.Add(inner[i]);uv.Add(new Vector2(inner[i].x,inner[i].z));}
   for(int i=0;i<n;i++)tri.AddRange(new[]{0,i+1,(i+1)%n+1});
   MeshObject("Ceiling / exposed lath recess",root,v,tri,uv,wood);
   v=new List<Vector3>();uv=new List<Vector2>();tri=new List<int>();
   for(int i=0;i<n;i++){int j=(i+1)%n,k=v.Count;v.AddRange(new[]{fracture[i],inner[i],fracture[j],inner[j]});foreach(var q in new[]{fracture[i],inner[i],fracture[j],inner[j]})uv.Add(new Vector2(q.x,q.z));tri.AddRange(new[]{k,k+2,k+1,k+2,k+3,k+1});}
   MeshObject("Ceiling / broken mineral plaster lip",root,v,tri,uv,rawPlaster);CeilingScars++;
   v=new List<Vector3>();uv=new List<Vector2>();tri=new List<int>();
   for(int i=0;i<n;i++){int j=(i+1)%n,k=v.Count;v.AddRange(new[]{outer[i],fracture[i],outer[j],fracture[j]});foreach(var q in new[]{outer[i],fracture[i],outer[j],fracture[j]})uv.Add(new Vector2(q.x,q.z));tri.AddRange(new[]{k,k+2,k+1,k+2,k+3,k+1});}
   MeshObject("Ceiling / fractured paint edge",root,v,tri,uv,plaster);
   for(int j=-1;j<=1;j++)Box("Ceiling / revealed narrow lath",p+new Vector3(0,.014f,j*.13f),new Vector3(.66f,.012f,.048f),wood);
  }
 }
 void CreateDust(){
  var o=new GameObject("Professor / falling plaster dust");o.transform.SetParent(root,false);dust=o.AddComponent<ParticleSystem>();dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  dust.useAutoRandomSeed=false;dust.randomSeed=10110;
  var main=dust.main;main.playOnAwake=false;main.loop=false;main.maxParticles=120;main.simulationSpace=ParticleSystemSimulationSpace.World;main.startLifetime=new ParticleSystem.MinMaxCurve(1.4f,2.3f);main.startSpeed=0;main.startSize=new ParticleSystem.MinMaxCurve(.013f,.040f);main.startColor=new Color(.63f,.60f,.51f,.45f);main.gravityModifier=.10f;
  var emission=dust.emission;emission.enabled=false;var shape=dust.shape;shape.enabled=false;
  var color=dust.colorOverLifetime;color.enabled=true;var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},new[]{new GradientAlphaKey(0,0),new GradientAlphaKey(1,.12f),new GradientAlphaKey(.65f,.6f),new GradientAlphaKey(0,1)});color.color=gradient;
  var size=dust.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,.6f),new Keyframe(1,1.2f)));
  var renderer=o.GetComponent<ParticleSystemRenderer>();var material=new Material(Resources.Load<Shader>("DesignDust"));owned.Add(material);renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;renderer.maxParticleSize=.025f;
 }
 // Called on the same beat as the actual ceiling-grip sound. It never reports
 // noise back to AI and never emits during office work, a pause or capture.
 public void CeilingStep(Vector3 body,bool chasing){
  if(!dust||game.phase!=DesignPrototype.Phase.Playing)return;
  var mode=game.teacher.mode;if(mode==DesignSpider.Mode.OfficeWork||mode==DesignSpider.Mode.OfficeListen)return;
  if(++scuffIndex%3!=0)return;
  float side=(scuffIndex%2==0?-1:1);Vector3 p=body+game.teacher.transform.right*side*.8f+Vector3.up*.65f;
  p.x=Mathf.Clamp(p.x,-8.5f,8.5f);p.z=Mathf.Clamp(p.z,-10.5f,10.5f);
  // Ceiling lintels are solid: keep particles on the current side of a partition.
  if(Physics.CheckSphere(p,.08f,DesignPrototype.SolidMask))return;
  for(int i=0;i<(chasing?14:8);i++){float a=(i*2.399963f+scuffIndex);var e=new ParticleSystem.EmitParams{position=p+new Vector3(Mathf.Cos(a)*.12f,0,Mathf.Sin(a)*.12f),velocity=new Vector3(Mathf.Cos(a)*.12f,-.12f,Mathf.Sin(a)*.12f)};dust.Emit(e,1);}
  dust.Play();DustBursts++;
 }
 void LateUpdate(){
  if(!dust)return;
  if(game.phase==DesignPrototype.Phase.Paused){if(!paused){dust.Pause();paused=true;}return;}
  if(game.phase!=DesignPrototype.Phase.Playing){dust.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);paused=false;return;}
  if(paused){dust.Play();paused=false;}
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
}
