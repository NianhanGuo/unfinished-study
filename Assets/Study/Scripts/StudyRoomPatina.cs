using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Authored wear roles, deterministically varied per object. Decorative geometry never
// participates in sight, movement, pickup rays or navigation.
public sealed class StudyRoomPatina:MonoBehaviour {
 readonly List<Object> owned=new List<Object>();
 Transform root;StudySurfaceRelief relief;StudyHorrorDressing blood;Material frame,raw,repair,dark;
 public int Tables {get;private set;} public int Windows {get;private set;} public int BrokenPanes {get;private set;}
 public int Repairs {get;private set;} public int AddedBlood {get;private set;}
 public Transform DecorationRoot=>root;
 public readonly List<string> Profiles=new List<string>();
 Material Material(string shader,string name,Color color){var m=new Material(Resources.Load<Shader>(shader)){name=name,color=color};owned.Add(m);return m;}
 public void Build(bool design){
  root=new GameObject("Room patina / individual histories").transform;root.SetParent(transform,false);
  relief=GetComponent<StudySurfaceRelief>();blood=GetComponent<StudyHorrorDressing>();int before=blood.BloodMarks;
  frame=Material("ChippedFinish","Oxidized window iron",new Color(.26f,.33f,.29f));frame.SetFloat("_Seed",design?31:17);
  raw=new Material(Resources.Load<Material>("Workshop/Wood")){name="Exposed pale splinter grain",color=new Color(.73f,.57f,.36f)};owned.Add(raw);raw.SetFloat("_Glossiness",.08f);
  repair=new Material(raw){name="Old replacement timber",color=new Color(.47f,.36f,.22f)};owned.Add(repair);
  dark=new Material(Shader.Find("Standard")){name="Unlit exterior recess",color=new Color(.008f,.013f,.017f)};dark.SetFloat("_Glossiness",0);owned.Add(dark);
  var surfaces=new List<MeshRenderer>();var windows=new List<MeshRenderer>();
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   if(r.gameObject.scene!=gameObject.scene)continue;
   if(r.name=="Worktop / compressed dents and chipped edges")surfaces.Add(r);
   if(r.name==(design?"Night window":"Night glass"))windows.Add(r);
   if(r.name=="Window mullion"||r.name=="Window transom"||r.name=="Window crossbar")r.enabled=false;
  }
  surfaces.Sort((a,b)=>SortKey(a).CompareTo(SortKey(b)));windows.Sort((a,b)=>SortKey(a).CompareTo(SortKey(b)));
  for(int i=0;i<surfaces.Count;i++)Worktop(surfaces[i],i,design);
  for(int i=0;i<windows.Count;i++)Window(windows[i],i,design);
  // A visible dragged trail joins the critique area to the office doorway; the
  // drawing room's trail ends beside the anatomy stand, not at the collectible.
  Vector3 start=design?new Vector3(-1,.02f,6.4f):new Vector3(2.5f,.02f,5.8f);
  Vector3 direction=design?new Vector3(-.82f,0,-.57f):new Vector3(.35f,0,-.94f);
  for(int i=0;i<4;i++)Stain(start+direction*i*.72f,new Vector2(.38f-i*.045f,.95f),210+i,Quaternion.LookRotation(Vector3.down,direction),0);
  AddedBlood=blood.BloodMarks-before;
 }
 static float SortKey(Renderer r)=>r.bounds.center.z*30+r.bounds.center.x;
 GameObject Mesh(string name,Transform parent,List<Vector3> v,List<int> t,List<Vector2> uv,Material material){
  var mesh=new Mesh{name=name};mesh.SetVertices(v);mesh.SetTriangles(t,0);mesh.SetUVs(0,uv);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();owned.Add(mesh);
  var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=material;return go;
 }
 GameObject Box(string name,Transform parent,Vector3 p,Vector3 s,Material m){return DesignPrototype.Shape(name,parent,PrimitiveType.Cube,p,s,m);}
 void Stain(Vector3 position,Vector2 size,int seed,Quaternion rotation,float stretch=1){blood.Mark(position,rotation,size,seed,stretch);}
 void Worktop(MeshRenderer r,int i,bool design){
  Tables++;Bounds b=r.bounds;string role=design?(b.center.z>4?"Critique / pooled ink and blood":b.center.x>1?"Drafting / faded blue paint":"Making / chipped sage enamel"):(b.center.x<-4?"Paint bench / burnt pigment":"Still life / old ivory and water stains");
  Profiles.Add(role+" #"+i);var m=r.sharedMaterial;
  Color tint=design?(b.center.z>4?new Color(.12f,.105f,.075f):b.center.x>1?new Color(.16f,.27f,.31f):new Color(.27f,.34f,.23f)):(b.center.x<-4?new Color(.23f,.29f,.22f):new Color(.57f,.50f,.36f));
  m.SetColor("_PaintTint",tint);m.SetFloat("_WearSeed",7+i*17+(design?101:0));
  bool hero=design&&Vector2.Distance(new Vector2(b.center.x,b.center.z),new Vector2(-2,-4))<.5f;
  m.SetFloat("_HeroWear",hero?1:0);m.SetVector("_WorkSize",new Vector4(b.size.x,b.size.z,0,0));
  if(hero){m.SetColor("_PaintTint",new Color(.19f,.245f,.18f));WorktableJoinery(b);}
  // A split front lip with a crooked splice is visibly different on every desk.
  float side=(i%2==0?-.58f:.54f),x=b.center.x+b.extents.x*side,z=b.min.z+.015f;
  var splice=new GameObject(role).transform;splice.SetParent(root,false);splice.position=new Vector3(x,b.max.y-.055f,z);splice.rotation=Quaternion.Euler(0,0,i%2==0?-3.8f:2.4f);
  Plank(splice,new Vector3(0,0,-.014f),.48f+(i%3)*.14f,.095f,.025f,repair,i);Repairs++;
  for(int bolt=0;bolt<2;bolt++){
   var nail=DesignPrototype.Shape("Oxidized splice screw",splice,PrimitiveType.Cylinder,new Vector3((bolt==0?-1:1)*(.17f+(i%3)*.065f),0,-.031f),new Vector3(.025f,.006f,.025f),frame);nail.transform.localRotation=Quaternion.Euler(90,0,0);
  }
  // Broken protruding fibres catch sidelight; use a few large fibres, not random noise.
  for(int s=0;s<3;s++){
   var q=Box("Worktop / exposed splinter",root,new Vector3(x+.1f+s*.06f,b.max.y-.04f-s*.007f,z-.015f),new Vector3(.13f+s*.025f,.014f,.022f),raw);q.transform.rotation=Quaternion.Euler(0,-12+s*7,-5-s*4);
  }
  Vector3 at=new Vector3(b.center.x+b.extents.x*(i%2==0?.47f:-.5f),b.max.y,b.center.z-b.extents.z*.60f);
  Stain(at,new Vector2(Mathf.Min(1.35f,b.size.x*.66f),Mathf.Min(.64f,b.size.z*.38f)),91+i*7,Quaternion.Euler(90,11+i*23,0),.3f);
  // A separate front-edge run explains gravity and makes stains visible while walking.
  // Keep the vertical residue inside the real wooden lip; a tall decal would float
  // below the tabletop in the open knee space.
  Vector3 lip=new Vector3(at.x,b.max.y-.081f,b.min.z-.004f);
  Stain(lip,new Vector2(.72f,.032f),151+i,Quaternion.identity,.1f);
  Stain(new Vector3(lip.x+.16f,.02f,lip.z-.15f),new Vector2(.34f,.53f),171+i,Quaternion.Euler(90,13*i,0),.3f);
 }
 void WorktableJoinery(Bounds b){
  // Real edge hardware and load-bearing aprons give the hero desk a readable
  // construction. All detail stays inside the existing tabletop/leg envelope.
  foreach(float side in new[]{-1f,1f}){
   Box("Making desk / recessed timber apron",root,new Vector3(b.center.x,b.max.y-.14f,b.center.z+side*(b.extents.z-.12f)),new Vector3(b.size.x-.28f,.12f,.065f),repair);
   Box("Making desk / end grain apron",root,new Vector3(b.center.x+side*(b.extents.x-.12f),b.max.y-.14f,b.center.z),new Vector3(.065f,.12f,b.size.z-.28f),repair);
   foreach(float end in new[]{-1f,1f}){
    Vector3 p=new Vector3(b.center.x+end*(b.extents.x-.18f),b.max.y-.045f,b.center.z+side*(b.extents.z+.007f));
    Box("Making desk / recessed corner strap",root,p,new Vector3(.12f,.072f,.008f),frame);
    foreach(float dx in new[]{-.038f,.038f}){
     var pin=DesignPrototype.Shape("Making desk / slotted bolt",root,PrimitiveType.Cylinder,p+new Vector3(dx,0,side*.006f),new Vector3(.014f,.003f,.014f),dark);
     pin.transform.rotation=Quaternion.Euler(90,0,0);
    }
   }
  }
 }
 void Plank(Transform parent,Vector3 p,float width,float height,float depth,Material material,int seed){
  var ring=new[]{new Vector2(-.5f,-.5f),new Vector2(-.51f,.30f),new Vector2(-.42f,.51f),new Vector2(.12f,.45f),new Vector2(.47f,.50f),new Vector2(.50f,.15f),new Vector2(.41f,-.05f),new Vector2(.51f,-.26f),new Vector2(.44f,-.51f),new Vector2(-.12f,-.45f)};
  var v=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>();int n=ring.Length;
  for(int f=0;f<2;f++)foreach(var q in ring){v.Add(p+new Vector3(q.x*width,q.y*height,(f==0?-.5f:.5f)*depth));uv.Add(new Vector2(q.x*width+seed*.17f,q.y*height));}
  for(int k=1;k<n-1;k++){tri.AddRange(new[]{0,k,k+1,n,n+k+1,n+k});}
  for(int k=0;k<n;k++){int j=(k+1)%n;tri.AddRange(new[]{k,j,n+j,k,n+j,n+k});}
  Mesh("Splintered repair timber",parent,v,tri,uv,material);
 }
 void Window(MeshRenderer original,int index,bool design){
  Windows++;original.enabled=false;Bounds b=original.bounds;
  Vector3 normal=design?Vector3.left:Vector3.back;
  float width=design?b.size.z:b.size.x,height=b.size.y;
  var w=new GameObject("Window history "+index+" / "+(index%3==0?"impact and patch":index%3==1?"water damage":"fractured glass")).transform;
  w.SetParent(root,false);w.position=b.center+normal*(design?.032f:.04f);w.rotation=Quaternion.LookRotation(-normal,Vector3.up);
  Box("Dark reveal behind damaged panes",w,new Vector3(0,0,.026f),new Vector3(width,height,.012f),dark);
  int cols=design?2:3,rows=design?2:3;float pw=width/cols,ph=height/rows;var intact=new List<Vector3>();
  for(int y=0;y<rows;y++)for(int x=0;x<cols;x++){
   int seed=23+index*31+y*7+x*3;bool broken=(x==(index%cols)&&y==(index%rows))||index==2&&x==cols-1&&y==0;
   var glass=Material("RoomGlass","Pane / unique condensation "+seed,new Color(.16f,.23f,.24f));
   glass.SetFloat("_Seed",seed);glass.SetFloat("_Damage",broken?1:(x+y+index)%3==0?.85f:.26f);
   glass.SetFloat("_Grime",.42f+index*.1f);
   Pane(w,new Vector3(-width*.5f+(x+.5f)*pw,-height*.5f+(y+.5f)*ph,0),pw-.045f,ph-.045f,broken,seed,glass);
   if(broken)BrokenPanes++;else intact.Add(new Vector3(-width*.5f+(x+.5f)*pw,-height*.5f+(y+.5f)*ph,0));
  }
  var iron=new Material(frame){name="Window "+index+" / flaked frame"};owned.Add(iron);iron.SetFloat("_Seed",17+index*31+(design?103:0));iron.color=Color.Lerp(new Color(.16f,.22f,.21f),new Color(.40f,.39f,.29f),index/3f);
  for(int x=0;x<=cols;x++)Box("Window / corroded upright",w,new Vector3(-width/2+x*pw,0,-.03f),new Vector3(x==0||x==cols?.085f:.045f,height+.12f,.07f),iron);
  for(int y=0;y<=rows;y++)Box("Window / chipped cross rail",w,new Vector3(0,-height/2+y*ph,-.03f),new Vector3(width+.10f,y==0||y==rows?.085f:.045f,.075f),iron);
  // Distinct repair silhouettes: one diagonal board, another half-width patch.
  if(index%3!=1){
   var patch=new GameObject("Window / improvised nailed repair").transform;patch.SetParent(w,false);patch.localPosition=new Vector3(index%3==0?-.12f:.30f,-height*.22f,-.10f);patch.localRotation=Quaternion.Euler(0,0,index%3==0?-17:11);
   float len=width*(index%3==0?.92f:.62f);Plank(patch,Vector3.zero,len,.18f+.035f*index,.035f,repair,40+index);Repairs++;
   foreach(float s in new[]{-.39f,.39f}){var pin=DesignPrototype.Shape("Repair / rusted nail",patch,PrimitiveType.Cylinder,new Vector3(len*s,.01f,-.022f),new Vector3(.03f,.007f,.03f),frame);pin.transform.localRotation=Quaternion.Euler(90,0,0);}
  }
  // Four jagged shards resting on the sill, placed well inside the room boundary.
  for(int s=0;s<4;s++){
   float x=-width*.32f+width*.19f*s;var v=new List<Vector3>{new Vector3(x,-height/2-.025f,-.07f),new Vector3(x+.08f+s*.02f,-height/2-.024f,-.20f),new Vector3(x+.18f,-height/2-.019f,-.105f)};
   Mesh("Window / fallen glass shard",w,v,new List<int>{0,2,1},new List<Vector2>{Vector2.zero,Vector2.one,Vector2.right},iron);
  }
  // Condensation smears and bloody finger-length runs are localized near the latch.
  if(index!=1){
   Vector3 local=intact[intact.Count-1]+new Vector3(0,0,-.006f);
   Stain(w.TransformPoint(local),new Vector2(Mathf.Min(.58f,pw*.72f),Mathf.Min(.65f,ph*.64f)),240+index,w.rotation,.1f);
   for(int f=0;f<3;f++)Stain(w.TransformPoint(local+new Vector3(-.10f+f*.08f,-ph*.20f-f*.025f,-.001f)),new Vector2(.045f,ph*.24f),260+index*3+f,w.rotation,0);
  }
  // Swollen sill and a visibly peeling bottom corner differ between windows.
  Plank(w,new Vector3(-width*.30f,-height*.5f-.035f,-.11f),width*.30f,.10f,.06f,raw,81+index);
 }
 void Pane(Transform parent,Vector3 center,float width,float height,bool broken,int seed,Material material){
  var v=new List<Vector3>();var uv=new List<Vector2>();var t=new List<int>();
  if(!broken){
   foreach(var p in new[]{new Vector2(-.5f,-.5f),new Vector2(-.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,-.5f)}){v.Add(center+new Vector3(p.x*width,p.y*height,0));uv.Add(p+Vector2.one*.5f);}t.AddRange(new[]{0,1,2,0,2,3});
  }else{
   const int n=48;var rng=new System.Random(seed);Vector2 c=new Vector2(width*(seed%2==0?.19f:-.20f),height*(seed%3==0?-.18f:.13f));
   var fracture=new Vector2[8];for(int k=0;k<fracture.Length;k++){float a=k*Mathf.PI/4,rr=Mathf.Min(width,height)*((k%2==0?.33f:.20f)+(float)rng.NextDouble()*.10f);fracture[k]=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*rr;}
   for(int i=0;i<n;i++){
    float a=i*Mathf.PI*2/n;Vector2 d=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
    float edgeX=(d.x>=0?width*.5f-c.x:-width*.5f-c.x)/(Mathf.Abs(d.x)<.0001f?.0001f:d.x);
    float edgeY=(d.y>=0?height*.5f-c.y:-height*.5f-c.y)/(Mathf.Abs(d.y)<.0001f?.0001f:d.y);
    float outer=Mathf.Min(Mathf.Abs(edgeX),Mathf.Abs(edgeY));
    float sector=i/6f;int k=(int)sector;
    Vector2 inner=Vector2.Lerp(fracture[k],fracture[(k+1)%8],sector-k);
    foreach(var q in new[]{c+d*outer,c+inner}){v.Add(center+new Vector3(q.x,q.y,0));uv.Add(new Vector2(q.x/width+.5f,q.y/height+.5f));}
    int next=(i+1)%n;t.AddRange(new[]{i*2,next*2,i*2+1,next*2,next*2+1,i*2+1});
   }
  }
  Mesh(broken?"Glass / jagged missing section":"Glass / rain and mineral deposits",parent,v,t,uv,material);
 }
 void OnDestroy(){foreach(var o in owned)if(o)Destroy(o);}
}
