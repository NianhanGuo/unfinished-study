using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Heavy linen has a soft silhouette, a thin folded edge and a matte woven response.
// It deliberately does not share the plaster/label material used elsewhere in the studio.
public sealed class StudyFabricRelief:MonoBehaviour {
 readonly List<Object> owned=new List<Object>();public int ClothCount{get;private set;}
 public void Build(){
  foreach(var r in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)){
   if(r.gameObject.scene!=gameObject.scene)continue;
   if(r.name=="Heavy draped linen"){
    bool easel=r.transform.parent.name=="Covered canvas";
    if(!easel){r.enabled=false;continue;}
    Drape(r,easel?new Vector3(0,2.455f,-.09f):new Vector3(.4f,1.115f,-.69f),easel?1.22f:1.55f,easel?1.65f:.9f,easel);
   }else if(r.name=="Linen on table")TableLinen(r);
  }
 }
 Material Linen(float width,float length){
  var m=new Material(Resources.Load<Shader>("WovenLinen")){name="Heavy linen / dry woven fibres"};m.SetVector("_SheetSize",new Vector4(width,length,0,0));owned.Add(m);return m;
 }
 static float Fold(float u,float t){
  float phase=u*27+1.6f*Mathf.Sin(u*8)+t*(.55f+u*.6f);
  float broad=.020f*Mathf.Pow(1+Mathf.Sin(phase),2)+.009f*(1+Mathf.Sin(u*59+.7f*Mathf.Sin(t*4)));
  float drag=.015f*Mathf.Sin(u*38-t*22)*Mathf.Exp(-t*5)*Mathf.Pow(Mathf.Abs(u-.5f)*2,2);
  return .008f+broad*(.36f+.64f*Mathf.SmoothStep(0,1,t))+drag;
 }
 void Drape(MeshRenderer r,Vector3 support,float width,float length,bool easel){
  const int nx=100,nz=94;var verts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
  for(int j=0;j<=nz;j++)for(int i=0;i<=nx;i++){
   float u=i/(float)nx;float t=(j-14f)/(nz-14);Vector3 p;
   if(j<7){float s=j/7f;p=support+new Vector3((u-.5f)*width,-(1-s)*(easel?.22f:.008f),(easel?.20f:.11f));}
   else if(j<14){float s=(j-7)/7f;p=support+new Vector3((u-.5f)*width,.005f*Mathf.Sin(s*Mathf.PI),(1-s)*(easel?.20f:.11f));}
   else {
    float hem=.045f*Mathf.Sin(u*11+.3f)+.018f*Mathf.Sin(u*26+2);
    p=support+new Vector3((u-.5f)*width+.014f*Mathf.Sin(t*6+u*9)*t,-t*length+hem*Mathf.Pow(t,5),-Fold(u,t)-.045f*t*t);
   }
   verts.Add(p);uv.Add(new Vector2(u*width,j/(float)nz*(length+.24f)));
   int a=j*(nx+1)+i;if(i<nx&&j<nz)tris.AddRange(new[]{a,a+1,a+nx+1,a+1,a+nx+2,a+nx+1});
  }
  Replace(r,verts,uv,tris,nx,nz,Linen(width,length+.24f),true);
 }
 void TableLinen(MeshRenderer original){
  const int nx=100,nz=110;float width=1.55f,length=1.33f;
  var verts=new List<Vector3>();var uv=new List<Vector2>();var tris=new List<int>();
  // One connected sheet turns over the front edge; no intersecting top and hanging patches.
  var obj=new GameObject("Linen / continuous tablecloth");obj.transform.SetParent(original.transform.parent,false);var r=obj.AddComponent<MeshRenderer>();obj.AddComponent<MeshFilter>();original.enabled=false;
  for(int j=0;j<=nz;j++)for(int i=0;i<=nx;i++){
   float u=i/(float)nx;Vector3 p;
   if(j<=64){
    float t=j/64f,edge=Mathf.Min(Mathf.Min(u,1-u),Mathf.Min(t,1-t));
    float wrinkles=.005f*Mathf.Sin(u*25+t*8)+.003f*Mathf.Sin(u*48-t*19);
    float compressed=Mathf.Exp(-((u-.5f)*(u-.5f)*35+(t-.5f)*(t-.5f)*15));
    float h=(.006f+wrinkles*(1-compressed*.9f)+.010f*Mathf.Exp(-edge*35)*Mathf.Sin(u*32+t*25))*(1-Mathf.Pow(t,12));
    p=new Vector3(.4f+(u-.5f)*width,1.115f+h,.665f-t*1.355f-Fold(u,0)*Mathf.Pow(t,16));
   }else{
    float t=(j-64f)/46;float hem=.045f*Mathf.Sin(u*11+.3f)+.018f*Mathf.Sin(u*26+2);
    p=new Vector3(.4f+(u-.5f)*width+.014f*Mathf.Sin(t*6+u*9)*t,1.115f-t*.9f+hem*Mathf.Pow(t,5),-.69f-Fold(u,t)-.045f*t*t);
   }
   verts.Add(p);uv.Add(new Vector2(u*width,j<=64?j/64f*length:length+(j-64f)/46*.9f));int a=j*(nx+1)+i;
   if(i<nx&&j<nz)tris.AddRange(new[]{a,a+1,a+nx+1,a+1,a+nx+2,a+nx+1});
  }
  Replace(r,verts,uv,tris,nx,nz,Linen(width,length+.9f),true);
 }
 void Replace(MeshRenderer r,List<Vector3> v,List<Vector2> uv,List<int> tris,int nx,int nz,Material mat,bool thickness){
  var mesh=new Mesh{name="Linen / gathered folds and turned hem",indexFormat=IndexFormat.UInt32};mesh.SetVertices(v);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();
  if(thickness){
   int count=v.Count,tc=tris.Count;var normals=mesh.normals;
   for(int i=0;i<count;i++){v.Add(v[i]-normals[i]*.0025f);uv.Add(uv[i]);}
   for(int i=0;i<tc;i+=3)tris.AddRange(new[]{tris[i]+count,tris[i+2]+count,tris[i+1]+count});
   var rim=new List<int>();for(int x=0;x<=nx;x++)rim.Add(x);for(int z=1;z<=nz;z++)rim.Add(z*(nx+1)+nx);for(int x=nx-1;x>=0;x--)rim.Add(nz*(nx+1)+x);for(int z=nz-1;z>0;z--)rim.Add(z*(nx+1));
   for(int i=0;i<rim.Count;i++){int a=rim[i],b=rim[(i+1)%rim.Count];tris.AddRange(new[]{a,a+count,b,b,a+count,b+count});}
  }
  mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();owned.Add(mesh);r.GetComponent<MeshFilter>().sharedMesh=mesh;r.sharedMaterial=mat;ClothCount++;
 }
 void OnDestroy(){foreach(var item in owned)if(item)Destroy(item);}
}
