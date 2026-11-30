using System.Collections.Generic;
using UnityEngine;

// Permanent visual dressing. No colliders, damage, pathfinding or detection changes.
public sealed class StudyHorrorDressing:MonoBehaviour {
 readonly List<Material> owned=new List<Material>();
 readonly Dictionary<string,Material> stained=new Dictionary<string,Material>();
 readonly List<Mesh> fittedMeshes=new List<Mesh>();
 Transform marks;Mesh quad;public int BloodMarks {get;private set;}
 public bool BloodCollisionFree=>marks&&marks.GetComponentsInChildren<Collider>().Length==0;
 Material Stained(Material original,int pattern,int seed=0){
  string id=original.GetInstanceID()+"/"+pattern+"/"+seed;if(stained.TryGetValue(id,out var found))return found;
  var m=new Material(original);m.shader=Resources.Load<Shader>("StainedSurface");m.name=original.name;
  m.SetFloat("_Pattern",pattern);m.SetFloat("_Seed",seed);m.SetFloat("_UseNormal",original.GetTexture("_BumpMap")?1:0);m.SetFloat("_UseSurface",original.GetTexture("_MetallicGlossMap")?1:0);
  owned.Add(m);stained[id]=m;return m;
 }
 void Root(){marks=new GameObject("Blood / environmental traces").transform;marks.SetParent(transform,false);quad=new Mesh{name="Blood decal quad"};quad.vertices=new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(-.5f,.5f,0),new Vector3(.5f,.5f,0)};quad.uv=new[]{Vector2.zero,Vector2.right,Vector2.up,Vector2.one};quad.triangles=new[]{0,2,1,1,2,3};quad.RecalculateNormals();quad.RecalculateTangents();}
 public void Drawing(StudyGame game){
  Root();var head=Resources.Load<GameObject>("Horror/Skull");
  foreach(var skeleton in game.skeletons){
   if(head){foreach(Transform child in skeleton.skull){child.gameObject.SetActive(false);Destroy(child.gameObject);}Instantiate(head,skeleton.skull,false);}
   int index=0;foreach(var r in skeleton.GetComponentsInChildren<MeshRenderer>()){
    if(r.transform.IsChildOf(skeleton.skull)||!r.sharedMaterial||r.sharedMaterial.name!="Aged ivory")continue;
    r.sharedMaterial=Stained(r.sharedMaterial,2,index++%5);
   }
  }
  Floor(new Vector3(-.15f,.009f,-.6f),new Vector2(.9f,.75f),12,1);
  Floor(new Vector3(.45f,.009f,-1.18f),new Vector2(.28f,.44f),47,0);
  Floor(new Vector3(2.8f,.009f,5.6f),new Vector2(.8f,.5f),28,1);
  Floor(new Vector3(2.52f,.009f,4.92f),new Vector2(.2f,.27f),63,0);
  Floor(new Vector3(-5.9f,.009f,-3.6f),new Vector2(.74f,.3f),84,1);
  Mark(new Vector3(-7.17f,1.15f,-4.2f),Quaternion.Euler(0,90,-12),new Vector2(.46f,.82f),4,1);
  // Small stains on real table surfaces, clear of the observation targets and labels.
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))if(r.name=="Heavy table top"||r.name=="Bench top"){
   var b=r.bounds;Floor(new Vector3(b.center.x+b.extents.x*.55f,b.max.y+.006f,b.center.z-b.extents.z*.5f),new Vector2(.38f,.21f),31,1);
  }
 }
 public void Design(DesignPrototype game){
  Root();foreach(var r in game.teacher.head.GetComponentsInChildren<MeshRenderer>()){
   string n=r.sharedMaterial.name;if(n=="Skin"||n=="SkinDetail"||n=="Lips")r.sharedMaterial=Stained(r.sharedMaterial,1);
  }
  Floor(new Vector3(-5.5f,.009f,2.2f),new Vector2(.75f,.32f),14,1);
  Floor(new Vector3(-5.7f,.009f,3.55f),new Vector2(.25f,.37f),62,0);
  Floor(new Vector3(-4.8f,.009f,5.4f),new Vector2(.5f,.25f),71,1);
  Floor(new Vector3(.8f,.009f,7.2f),new Vector2(.9f,.6f),49,0);
  Floor(new Vector3(.4f,.009f,6.45f),new Vector2(.24f,.31f),21,0);
  Floor(new Vector3(3.2f,.009f,-5.3f),new Vector2(.55f,.22f),33,1);
  Floor(new Vector3(-5.6f,1.079f,-7.38f),new Vector2(.33f,.21f),45,1);
  Floor(new Vector3(.8f,1.204f,8.1f),new Vector2(.51f,.28f),17,1);
  Mark(new Vector3(-4.34f,1.45f,2.855f),Quaternion.identity,new Vector2(.27f,.75f),9,1);
  Mark(new Vector3(1.3f,4.75f,10.865f),Quaternion.identity,new Vector2(.62f,.9f),19,1);
 }
 void Floor(Vector3 p,Vector2 size,int seed,float stretch)=>Mark(p,Quaternion.Euler(90,seed*31%180,0),size,seed,stretch);
 public void Mark(Vector3 p,Quaternion rotation,Vector2 size,int seed,float stretch){
  var o=new GameObject("Blood / stain "+seed,typeof(MeshFilter),typeof(MeshRenderer));o.transform.SetParent(marks,false);o.transform.position=p;o.transform.rotation=rotation;o.transform.localScale=new Vector3(size.x,size.y,1);
  o.GetComponent<MeshFilter>().sharedMesh=quad;
  if(Vector3.Dot(rotation*Vector3.forward,Vector3.down)>.99f){
   var relief=GetComponent<StudySurfaceRelief>();
   if(relief){
    const int n=28;var v=new Vector3[(n+1)*(n+1)];var uv=new Vector2[v.Length];var tris=new int[n*n*6];int k=0;
    for(int z=0;z<=n;z++)for(int x=0;x<=n;x++){
     int a=z*(n+1)+x;float u=x/(float)n,t=z/(float)n;var world=o.transform.TransformPoint(new Vector3(u-.5f,t-.5f,0));
     world.y=relief.SurfaceHeight(world)+.0012f;v[a]=o.transform.InverseTransformPoint(world);uv[a]=new Vector2(u,t);
     if(x<n&&z<n){tris[k++]=a;tris[k++]=a+n+1;tris[k++]=a+1;tris[k++]=a+1;tris[k++]=a+n+1;tris[k++]=a+n+2;}
    }
    var mesh=new Mesh{name="Blood fitted to physical relief"};mesh.vertices=v;mesh.uv=uv;mesh.triangles=tris;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();fittedMeshes.Add(mesh);o.GetComponent<MeshFilter>().sharedMesh=mesh;
   }
  }
  var m=new Material(Resources.Load<Shader>("BloodDecal"));m.SetFloat("_Seed",seed);m.SetFloat("_Stretch",stretch);m.SetFloat("_Cutoff",.15f);owned.Add(m);
  var r=o.GetComponent<MeshRenderer>();r.sharedMaterial=m;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;BloodMarks++;
 }
 void OnDestroy(){foreach(var m in owned)if(m)Destroy(m);if(quad)Destroy(quad);foreach(var mesh in fittedMeshes)if(mesh)Destroy(mesh);}
}
