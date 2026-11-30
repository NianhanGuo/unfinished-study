using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Render-only relief: navigation, observation rays and existing collision stay stable.
public sealed class StudySurfaceRelief:MonoBehaviour {
 readonly List<Object> owned=new List<Object>();
 readonly List<HeightPatch> patches=new List<HeightPatch>();
 Material desk,planks;
 sealed class HeightPatch {
  public Transform frame;public float x,z,w,l;public int nx,nz;public float[] heights;
  public bool Sample(Vector3 world,out float y){
   var p=frame.InverseTransformPoint(world);float u=(p.x-x)/w,v=(p.z-z)/l;y=world.y;
   if(u<0||u>1||v<0||v>1)return false;
   float fx=u*nx,fz=v*nz;int ix=Mathf.Min(nx-1,(int)fx),iz=Mathf.Min(nz-1,(int)fz);float a=fx-ix,b=fz-iz;int k=iz*(nx+1)+ix;
   // Interpolate the same diagonal as the rendered triangles, not a flat decal plane.
   float h=a+b<=1?heights[k]+a*(heights[k+1]-heights[k])+b*(heights[k+nx+1]-heights[k]):heights[k+nx+2]+(1-a)*(heights[k+nx+1]-heights[k+nx+2])+(1-b)*(heights[k+1]-heights[k+nx+2]);
   y=frame.TransformPoint(new Vector3(p.x,h,p.z)).y;return true;
  }
 }
 public int SurfaceCount=>patches.Count;
 public float SurfaceHeight(Vector3 p){
  float best=p.y,delta=.085f;
  foreach(var patch in patches)if(patch.Sample(p,out float y)&&Mathf.Abs(y-p.y)<delta){delta=Mathf.Abs(y-p.y);best=y;}
  return best;
 }
 public void Build(){
  desk=Material("Desk",false);planks=Material("Plank",true);
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) {
   if(r.gameObject.scene!=gameObject.scene)continue;
   if(r.name=="Floor collision"||r.name=="Floor")Floor(r);
   if(r.name=="Bench top"||r.name=="Heavy table top"||r.name=="Worktable_Wood"||r.name=="Cabinet_Wood")Tabletop(r);
  }
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   if(r.gameObject.scene!=gameObject.scene)continue;
   if(r.name=="Overdue drawing sheets")r.transform.position+=Vector3.up*.008f;
   if(r.name=="Floor tape / model position"||r.name=="Discarded study")FitThinProp(r);
  }
 }
 void FitThinProp(MeshRenderer r){
  var filter=r.GetComponent<MeshFilter>();if(!filter||!filter.sharedMesh)return;
  var mesh=Instantiate(filter.sharedMesh);owned.Add(mesh);var v=mesh.vertices;float baseline=r.bounds.min.y;
  for(int i=0;i<v.Length;i++){var p=r.transform.TransformPoint(v[i]);float thickness=p.y-baseline;var probe=new Vector3(p.x,baseline,p.z);p.y=SurfaceHeight(probe)+.0015f+thickness;v[i]=r.transform.InverseTransformPoint(p);}
  mesh.vertices=v;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();filter.sharedMesh=mesh;
 }
 static float Bell(float x,float center,float width){float d=(x-center)/width;return Mathf.Exp(-d*d);}
 void Tabletop(MeshRenderer source){
  var filter=source.GetComponent<MeshFilter>();if(!filter||!filter.sharedMesh)return;
  var baseMesh=Instantiate(filter.sharedMesh);owned.Add(baseMesh);var b=baseMesh.bounds;var scale=source.transform.lossyScale;
  float sx=Mathf.Abs(scale.x),sy=Mathf.Abs(scale.y),sz=Mathf.Abs(scale.z),w=b.size.x*sx,l=b.size.z*sz;
  if(w<.25f||l<.25f)return;
  // Stable world-position seed: different damage on every work surface, unchanged on retry.
  float seed=Mathf.Abs(source.transform.position.x*3.17f+source.transform.position.z*7.31f)+1;
  float shift=Mathf.Repeat(seed*.137f,1),shift2=Mathf.Repeat(seed*.319f,1);
  var surface=new Material(desk){name=source.name+" / individual wear "+seed.ToString("F2")};owned.Add(surface);
  surface.SetFloat("_WearSeed",seed);surface.SetFloat("_Patina",1);
  surface.SetColor("_Color",Color.Lerp(new Color(.69f,.76f,.72f),new Color(1.13f,1.01f,.85f),shift));
  surface.SetColor("_PaintTint",Color.Lerp(new Color(.12f,.22f,.20f),new Color(.44f,.40f,.29f),shift2));
  source.sharedMaterial=surface;
  var bv=baseMesh.vertices;var bn=baseMesh.normals;var buv=baseMesh.uv;
  if(buv.Length!=bv.Length)buv=new Vector2[bv.Length];
  for(int i=0;i<bv.Length;i++){
   // Recess only the upper skin; deep dents must not reveal the old flat tabletop.
   if(bv[i].y>b.max.y-.025f/sy)bv[i].y=Mathf.Min(bv[i].y,b.max.y-.074f/sy);
   if(source.name=="Bench top"||source.name=="Heavy table top"){
    var p=Vector3.Scale(bv[i],scale);var n=bn[i];buv[i]=Mathf.Abs(n.y)>.5f?new Vector2(p.x/2,p.z/1.2f):Mathf.Abs(n.x)>.5f?new Vector2(p.z/2,p.y/1.2f):new Vector2(p.x/2,p.y/1.2f);
   }
  }
  baseMesh.vertices=bv;baseMesh.uv=buv;baseMesh.RecalculateBounds();baseMesh.RecalculateTangents();filter.sharedMesh=baseMesh;
  const int nx=112,nz=80;var v=new List<Vector3>();var uv=new List<Vector2>();var triangles=new List<int>();
  var patch=new HeightPatch{frame=source.transform,x=b.min.x,z=b.min.z,w=b.size.x,l=b.size.z,nx=nx,nz=nz,heights=new float[(nx+1)*(nz+1)]};
  for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){
   float u=x/(float)nx,t=z/(float)nz,px=u*w,pz=t*l;
   float h=.002f+.0045f*Mathf.Sin(px*3.7f+pz+seed)*Mathf.Sin(pz*4.1f+seed*.3f);
   // Broad compressed marks, two long grain-aligned tool cuts, and plank joints.
   h-=.023f*Bell(u,.18f+shift*.30f,.065f)*Bell(t,.52f+shift2*.24f,.11f)+.016f*Bell(u,.58f+shift2*.25f,.06f)*Bell(t,.18f+shift*.2f,.10f);
   h-=.017f*Bell(pz,l*(.28f+shift*.28f)+.012f*Mathf.Sin(px*10+seed),.019f)*Bell(u,.48f,.25f);
   h-=.011f*Bell(pz,l*(.66f+shift2*.16f)+.016f*Mathf.Sin(px*7+seed),.017f)*Bell(u,.69f,.20f);
   float joint=Mathf.Abs(Mathf.Repeat(pz+.08f,.27f)-.135f);h-=.0055f*Bell(joint,0,.009f);
   float edge=Mathf.Min(Mathf.Min(px,w-px),Mathf.Min(pz,l-pz));
   h-=.005f*(1-Mathf.SmoothStep(0,.023f,edge));
   // Large broken lips are readable from standing height, rather than just a normal map.
   h-=.057f*Bell(u,.17f+shift*.54f,.065f)*Bell(t,0,.065f)+.046f*Bell(u,.22f+shift2*.50f,.08f)*Bell(t,1,.075f);
   h+=.0007f*Mathf.Sin(px*75+pz*8)*Mathf.Sin(pz*110);
   int a=v.Count;float height=b.max.y+h/sy;patch.heights[a]=height;
   v.Add(new Vector3(b.min.x+u*b.size.x,height,b.min.z+t*b.size.z));uv.Add(new Vector2((px-w*.5f)/2,(pz-l*.5f)/1.2f));
   if(x<nx&&z<nz)triangles.AddRange(new[]{a,a+nx+1,a+1,a+1,a+nx+1,a+nx+2});
  }
  // Separate side strips retain crisp chipped edges and close the top-to-base seam.
  var rim=new List<int>();for(int x=0;x<=nx;x++)rim.Add(x);for(int z=1;z<=nz;z++)rim.Add(z*(nx+1)+nx);for(int x=nx-1;x>=0;x--)rim.Add(nz*(nx+1)+x);for(int z=nz-1;z>0;z--)rim.Add(z*(nx+1));
  for(int i=0;i<rim.Count;i++){
   Vector3 a=v[rim[i]],c=v[rim[(i+1)%rim.Count]];int k=v.Count;v.Add(a);v.Add(c);v.Add(new Vector3(a.x,b.max.y-.075f/sy,a.z));v.Add(new Vector3(c.x,b.max.y-.075f/sy,c.z));
   uv.Add(uv[rim[i]]);uv.Add(uv[rim[(i+1)%rim.Count]]);uv.Add(uv[rim[i]]+Vector2.up*.03f);uv.Add(uv[rim[(i+1)%rim.Count]]+Vector2.up*.03f);
   triangles.AddRange(new[]{k,k+1,k+2,k+1,k+3,k+2});
  }
  MakeMesh("Worktop / compressed dents and chipped edges",source.transform,v,uv,triangles,surface);patches.Add(patch);
 }
 Material Material(string prefix,bool vertexTint){
  var m=new Material(Resources.Load<Shader>("SurfaceRelief")){name=prefix+" / worn physical surface"};owned.Add(m);
  m.mainTexture=Resources.Load<Texture2D>("SurfaceRelief/"+prefix+"_Color");m.SetTexture("_NormalTex",Resources.Load<Texture2D>("SurfaceRelief/"+prefix+"_Normal"));m.SetTexture("_Surface",Resources.Load<Texture2D>("SurfaceRelief/"+prefix+"_Surface"));
  m.SetFloat("_VertexTint",vertexTint?1:0);m.SetFloat("_Relief",vertexTint?.009f:.014f);m.SetFloat("_NormalStrength",vertexTint?1.1f:1.25f);return m;
 }
 void MakeMesh(string name,Transform parent,List<Vector3> v,List<Vector2> uv,List<int> tris,Material material,List<Color> colors=null){
  var mesh=new Mesh{name=name,indexFormat=IndexFormat.UInt32};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);if(colors!=null)mesh.SetColors(colors);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();owned.Add(mesh);
  var o=new GameObject(name);o.transform.SetParent(parent,false);o.AddComponent<MeshFilter>().sharedMesh=mesh;o.AddComponent<MeshRenderer>().sharedMaterial=material;
 }
 void Floor(MeshRenderer original){
  Bounds bounds=original.bounds;float x0=bounds.min.x,x1=bounds.max.x,z0=bounds.min.z,z1=bounds.max.z,level=bounds.max.y;
  var root=new GameObject("Floor relief frame").transform;root.SetParent(transform,false);root.position=Vector3.zero;root.rotation=Quaternion.identity;root.localScale=Vector3.one;
  var v=new List<Vector3>();var uv=new List<Vector2>();var colors=new List<Color>();var tris=new List<int>();
  var rng=new System.Random(572);const float width=.30f,length=2.8f,gap=.006f;const int nx=8,nz=24;
  int rows=Mathf.CeilToInt((x1-x0)/width);
  for(int row=0;row<rows;row++) {
   float left=x0+row*width,right=Mathf.Min(x1,left+width)-gap;
   for(float z=z0-length+(row%3)*length/3;z<z1;z+=length) {
    float back=Mathf.Max(z0,z),front=Mathf.Min(z1,z+length)-gap;if(front-back<.01f)continue;
    float w=right-left,l=front-back;int start=v.Count;
    float elevation=.010f+(float)rng.NextDouble()*.007f,warp=((float)rng.NextDouble()-.5f)*.012f;
    float offset=(float)rng.NextDouble(),tint=.83f+(float)rng.NextDouble()*.28f;
    var patch=new HeightPatch{frame=root,x=left,z=back,w=w,l=l,nx=nx,nz=nz,heights=new float[(nx+1)*(nz+1)]};
    for(int iz=0;iz<=nz;iz++)for(int ix=0;ix<=nx;ix++) {
     float u=ix/(float)nx,t=iz/(float)nz;float edge=Mathf.Min(Mathf.Min(u,1-u)*w,Mathf.Min(t,1-t)*l);
     float h=elevation+Mathf.Sin(t*Mathf.PI)*Mathf.Sin(u*Mathf.PI)*warp+.0025f*Mathf.Sin(t*9+offset*8)*Mathf.Sin(u*4);
     h-=.0055f*(1-Mathf.SmoothStep(0,.018f,edge));
     h-=.006f*Bell(u,.28f+offset*.3f,.14f)*Bell(t,0,.065f);
     float height=level+Mathf.Max(.001f,h);patch.heights[iz*(nx+1)+ix]=height;
     v.Add(new Vector3(left+u*w,height,back+t*l));uv.Add(new Vector2((back+t*l-z)/length,u+offset));colors.Add(new Color(tint,tint*.995f,tint*.98f,1));
     if(ix<nx&&iz<nz){int a=start+iz*(nx+1)+ix;tris.AddRange(new[]{a,a+nx+1,a+1,a+1,a+nx+1,a+nx+2});}
    }
    patches.Add(patch);
   }
  }
  MakeMesh("Floor / bowed and chipped individual boards",root,v,uv,tris,planks,colors);
  var underlay=new Material(Shader.Find("Standard")){name="Dark board joints",color=new Color(.038f,.028f,.021f)};underlay.SetFloat("_Glossiness",.08f);owned.Add(underlay);original.sharedMaterial=underlay;
 }
 void OnDestroy(){foreach(var item in owned)if(item)Destroy(item);}
}
