using UnityEngine;
using System.Collections.Generic;

// Eight continuous garment/skin surfaces, each with a hooked gripping hand.
public sealed class ProfessorLimbs:MonoBehaviour {
 const int Rings=56,Sides=28;readonly Mesh[] meshes=new Mesh[8];readonly Transform[] roots=new Transform[8],feet=new Transform[8];
 readonly Vector3[] vertices=new Vector3[(Rings+1)*(Sides+1)];readonly Vector2[] uv=new Vector2[(Rings+1)*(Sides+1)];readonly Color[] colors=new Color[(Rings+1)*(Sides+1)];readonly List<Vector3> normals=new List<Vector3>();
 public void Initialize(Transform parent){
  var material=Resources.Load<Material>("ProfessorRefined/Appendage");var foot=Resources.Load<GameObject>("ProfessorRefined/Foot");int[] indices=new int[Rings*Sides*6];int k=0;
  for(int r=0;r<Rings;r++)for(int s=0;s<Sides;s++){int a=r*(Sides+1)+s,b=a+Sides+1;indices[k++]=a;indices[k++]=b;indices[k++]=a+1;indices[k++]=a+1;indices[k++]=b;indices[k++]=b+1;}
  for(int i=0;i<8;i++){
   var o=new GameObject("Continuous articulated sleeve "+i);o.transform.SetParent(parent,false);roots[i]=o.transform;var m=new Mesh{name="Professor limb "+i};m.MarkDynamic();m.vertices=vertices;m.uv=uv;m.triangles=indices;meshes[i]=m;o.AddComponent<MeshFilter>().sharedMesh=m;o.AddComponent<MeshRenderer>().sharedMaterial=material;
   feet[i]=Instantiate(foot,parent,false).transform;feet[i].name="Ceiling grip "+i;
  }
 }
 static Vector3 Position(Vector3 a,Vector3 b,Vector3 c,float t){
  // A short rounded elbow preserves a sharp, spider-like change of direction.
  if(t<.42f)return Vector3.Lerp(a,b,t/.5f);
  if(t>.58f)return Vector3.Lerp(b,c,(t-.5f)/.5f);
  Vector3 x=Vector3.Lerp(a,b,.84f),z=Vector3.Lerp(b,c,.16f);float u=(t-.42f)/.16f;return (1-u)*(1-u)*x+2*(1-u)*u*b+u*u*z;
 }
 static float Bell(float x,float c,float w)=>Mathf.Exp(-Mathf.Pow((x-c)/w,2));
 public void Pose(int i,Vector3 shoulder,Vector3 elbow,Vector3 contact,Quaternion footRotation,float lift){
  Vector3 wrist=contact+Vector3.down*.09f;Vector3 axis=Vector3.ProjectOnPlane(Vector3.forward,(elbow-shoulder).normalized).normalized;if(axis.sqrMagnitude<.01f)axis=Vector3.right;
  float distance=Vector3.Distance(shoulder,elbow)+Vector3.Distance(elbow,wrist);
  float bend=Vector3.Angle(elbow-shoulder,wrist-elbow)/180f;
  for(int r=0;r<=Rings;r++){
   float t=r/(float)Rings;Vector3 p=Position(shoulder,elbow,wrist,t),tangent=(Position(shoulder,elbow,wrist,Mathf.Min(1,t+.004f))-Position(shoulder,elbow,wrist,Mathf.Max(0,t-.004f))).normalized;
   axis=Vector3.ProjectOnPlane(axis,tangent).normalized;Vector3 binormal=Vector3.Cross(axis,tangent).normalized;
   // A shoulder cap, taper, bony elbow, forearm belly and turned cuff give
   // each sleeve an anatomical silhouette even without its texture.
   float radius=Mathf.Lerp(.118f,.043f,t)+.039f*Bell(t,.055f,.10f)+.018f*Bell(t,.20f,.16f)
    +.036f*Bell(t,.50f,.040f)+.023f*Bell(t,.67f,.11f)+.017f*Bell(t,.885f,.026f);
   Vector3 inside=Vector3.ProjectOnPlane((wrist-elbow).normalized-(elbow-shoulder).normalized,tangent).normalized;
   for(int s=0;s<=Sides;s++){
    float a=s*Mathf.PI*2/Sides;Vector3 radial=axis*Mathf.Cos(a)+binormal*Mathf.Sin(a);
    float inner=Mathf.Clamp01(Vector3.Dot(radial,inside)),outer=Mathf.Clamp01(-Vector3.Dot(radial,inside));
    float fold=(.007f+.014f*inner*bend)*Mathf.Sin(t*113+a*.8f)*Bell(t,.43f,.09f)
      +.008f*Mathf.Sin(t*137+Mathf.Sin(a*3)*.8f)*Bell(t,.83f,.07f)
      +.006f*Mathf.Cos(a*5+t*9)*Bell(t,.16f,.17f);
    fold+=.012f*outer*Bell(t,.50f,.055f)-.010f*inner*Bell(t,.50f,.035f);
    float seam=.0035f*Mathf.Pow(Mathf.Max(0,Mathf.Cos(a+.8f)),28)*(1-Mathf.SmoothStep(.89f,.92f,t));
    float tendon=.0045f*(Bell(Mathf.DeltaAngle(a*Mathf.Rad2Deg,40)*Mathf.Deg2Rad,0,.22f)+Bell(Mathf.DeltaAngle(a*Mathf.Rad2Deg,115)*Mathf.Deg2Rad,0,.18f))*Mathf.SmoothStep(.90f,.98f,t);
    int id=r*(Sides+1)+s;float ellipse=1+.10f*Mathf.Cos(a*2)*Bell(t,.66f,.22f);
    vertices[id]=roots[i].InverseTransformPoint(p+radial*(radius*ellipse+fold+seam+tendon));uv[id]=new Vector2(s/(float)Sides,t*distance/.65f);
    float cuffEdge=.912f+.005f*Mathf.Sin(a*7+i)+.003f*Mathf.Sin(a*13);
    float exposed=Mathf.SmoothStep(0,1,Mathf.InverseLerp(cuffEdge,cuffEdge+.009f,t));
    float creaseShade=1-.18f*inner*Bell(t,.48f,.045f);
    colors[id]=new Color(creaseShade,Bell(t,.885f,.025f),seam/.0035f,exposed);
   }
  }
  var mesh=meshes[i];mesh.vertices=vertices;mesh.uv=uv;mesh.colors=colors;mesh.RecalculateNormals();mesh.GetNormals(normals);for(int r=0;r<=Rings;r++){int a=r*(Sides+1),b=a+Sides;normals[a]=normals[b]=(normals[a]+normals[b]).normalized;}mesh.SetNormals(normals);mesh.RecalculateTangents();mesh.RecalculateBounds();
  feet[i].position=contact;feet[i].rotation=footRotation*Quaternion.Euler(lift*22,180,0);
 }
 void OnDestroy(){foreach(var m in meshes)if(m)Destroy(m);}
}
