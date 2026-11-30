using UnityEngine;
using System.Collections.Generic;

// A single anatomical surface: transport frames prevent twisting, skin folds compress
// on the inside of a bend and the paired neck tendons tighten as the reach extends.
public sealed class ProfessorNeck:MonoBehaviour {
 const int Rings=96,Sides=40;Mesh mesh;Material skinMaterial;Vector3[] vertices,centers,tangents;Vector2[] uv;Color[] colors;readonly List<Vector3> normals=new List<Vector3>();
 public Vector3 HeadSocket=>centers==null?Vector3.zero:centers[Rings];
 public static readonly Vector3 SocketLocal=new Vector3(0,-.145f,-.035f);
 MeshRenderer surfaceRenderer;MaterialPropertyBlock properties;public float SurfaceLength{get;private set;}public int VertexCount=>vertices==null?0:vertices.Length;
 public void Initialize(Material material){
  mesh=new Mesh{name="Professor / continuous throat and cervical tendons"};mesh.MarkDynamic();vertices=new Vector3[(Rings+1)*(Sides+1)];uv=new Vector2[vertices.Length];centers=new Vector3[Rings+1];tangents=new Vector3[Rings+1];int[] tri=new int[Rings*Sides*6];int k=0;
  for(int r=0;r<Rings;r++)for(int s=0;s<Sides;s++){int a=r*(Sides+1)+s,b=a+Sides+1;tri[k++]=a;tri[k++]=b;tri[k++]=a+1;tri[k++]=a+1;tri[k++]=b;tri[k++]=b+1;}
  colors=new Color[vertices.Length];mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=tri;gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;surfaceRenderer=gameObject.AddComponent<MeshRenderer>();
  skinMaterial=new Material(material);var shader=Shader.Find("Study/ProfessorNeckSkin");if(shader)skinMaterial.shader=shader;
  var face=Resources.Load<Material>("Professor/Skin");if(face){skinMaterial.SetTexture("_HeadMap",face.mainTexture);skinMaterial.SetColor("_HeadColor",face.color);}surfaceRenderer.sharedMaterial=skinMaterial;properties=new MaterialPropertyBlock();
 }
 static float Bell(float v,float c,float w)=>Mathf.Exp(-Mathf.Pow((v-c)/w,2));
 static Vector3 Curve(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){float u=1-t;return u*u*u*a+3*u*u*t*b+3*u*t*t*c+t*t*t*d;}
 static Vector3 Sample(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t,bool around){
  if(!around)return Curve(a,b,c,d,t);
  // A finite-radius U-turn gives stretched flesh room to bend. Interpolating
  // directly through the low point made the tube collapse into a pointed cuff.
  float radius=Mathf.Clamp(Vector3.Distance(c,d)*.33f,.20f,.38f);
  Vector3 lateral=Vector3.ProjectOnPlane(d-b,Vector3.up).normalized;
  if(lateral.sqrMagnitude<.01f)lateral=Vector3.forward;
  Vector3 center=c+Vector3.up*radius;
  Vector3 entry=center-lateral*radius,exit=center+lateral*radius;
  if(t<.55f)return Curve(a,b,entry+Vector3.up*radius,entry,t/.55f);
  if(t<.80f){float angle=(t-.55f)/.25f*Mathf.PI;return center-lateral*Mathf.Cos(angle)*radius-Vector3.up*Mathf.Sin(angle)*radius;}
  return Vector3.Lerp(exit,d,(t-.80f)/.20f);
 }
 public void Pose(Vector3 start,Vector3 bend,Vector3 reach,Transform head,bool underTable){
  // The final cross-section is embedded inside the actual head, above the jaw
  // base. Approach along the cervical axis even while the head looks sideways.
  Vector3 end=head.TransformPoint(SocketLocal);
  Vector3 b=underTable?bend:start+Vector3.down*.55f+head.forward*.22f;
  Vector3 c=underTable?reach:end-head.up*.44f;
  SurfaceLength=0;
  Vector3 join=Sample(start,b,c,end,.76f,underTable),joinTangent=(Sample(start,b,c,end,.762f,underTable)-Sample(start,b,c,end,.758f,underTable)).normalized;
  float joinLength=Vector3.Distance(join,end);
  for(int r=0;r<=Rings;r++){float t=r/(float)Rings;centers[r]=t<=.76f?Sample(start,b,c,end,t,underTable):Curve(join,join+joinTangent*joinLength*.32f,end-head.up*joinLength*.36f,end,(t-.76f)/.24f);}
  // A few light smoothing passes remove sampling kinks without moving
  // either attachment; the last four samples preserve the head approach.
  for(int pass=0;pass<5;pass++)for(int r=2;r<Rings-4;r++){var mean=(centers[r-1]+centers[r+1])*.5f;centers[r]=Vector3.Lerp(centers[r],mean,.35f);}
  for(int r=1;r<=Rings;r++)SurfaceLength+=Vector3.Distance(centers[r],centers[r-1]);
  for(int r=0;r<=Rings;r++)tangents[r]=r==Rings?head.up:(centers[Mathf.Min(Rings,r+1)]-centers[Mathf.Max(0,r-1)]).normalized;
  float tension=Mathf.Clamp01((SurfaceLength-1.5f)/3),arc=0;Vector3 axis=Vector3.ProjectOnPlane(head.right,tangents[0]).normalized;
  if(axis.sqrMagnitude<.1f)axis=Vector3.ProjectOnPlane(Vector3.forward,tangents[0]).normalized;
  for(int r=0;r<=Rings;r++){
   float t=r/(float)Rings;Vector3 tangent=tangents[r];axis=Vector3.ProjectOnPlane(axis,tangent).normalized;if(axis.sqrMagnitude<.01f)axis=Vector3.ProjectOnPlane(head.right,tangent).normalized;
   if(t>.80f){var terminal=Vector3.ProjectOnPlane(head.right,tangent).normalized;if(Vector3.Dot(axis,terminal)<0)terminal=-terminal;axis=Vector3.Slerp(axis,terminal,Mathf.SmoothStep(0,1,(t-.80f)/.20f)).normalized;}Vector3 binormal=Vector3.Cross(axis,tangent).normalized;
   Vector3 bendVector=tangents[Mathf.Min(Rings,r+1)]-tangents[Mathf.Max(0,r-1)];float curvature=Mathf.Clamp01(bendVector.magnitude*14);Vector3 inside=bendVector.normalized;
   float span=Vector3.Distance(centers[Mathf.Min(Rings,r+1)],centers[Mathf.Max(0,r-1)]);
   float bendRadius=span/Mathf.Max(.0001f,bendVector.magnitude);
   Vector3 forward=Vector3.ProjectOnPlane(head.forward,tangent).normalized;float frontAngle=Mathf.Atan2(Vector3.Dot(forward,binormal),Vector3.Dot(forward,axis));
   if(r>0)arc+=Vector3.Distance(centers[r],centers[r-1]);
   float radius=Mathf.Lerp(.20f,.085f,Mathf.SmoothStep(0,1,t))*(1-Mathf.Sin(t*Mathf.PI)*tension*.24f);
   // The neck emerges from a shoulder girdle and widens below the jaw. Both
   // additions fade before the embedded terminal ring, preserving its seal.
   radius+=.026f*Bell(t,.09f,.12f)+.014f*Bell(t,.82f,.12f);
   for(int s=0;s<=Sides;s++){
    float a=s*Mathf.PI*2/Sides;Vector3 radial=axis*Mathf.Cos(a)+binormal*Mathf.Sin(a);float front=Mathf.DeltaAngle(a*Mathf.Rad2Deg,frontAngle*Mathf.Rad2Deg)*Mathf.Deg2Rad;
    float tendonAngle=Mathf.Lerp(1.13f,.44f,Mathf.SmoothStep(0,1,t));
    float tendons=(Bell(front,tendonAngle,.21f)+Bell(front,-tendonAngle,.21f))*.027f*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*Mathf.PI)),.7f)*(1+tension*.40f);
    float throat=.025f*Bell(front,0,.42f)*Bell(t,.79f,.085f);
    float back=Mathf.Pow(Mathf.Clamp01(-Vector3.Dot(radial,forward)),8);float vertebra=.013f*back*Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*47)),5)*Mathf.Sin(t*Mathf.PI);
    float compression=Mathf.Max(0,Vector3.Dot(radial,inside))*curvature;
    float wrinkles=0;
    // Broad overlapping skin drapes alternate raised lips and shallow valleys.
    // They disappear gradually as the throat stretches; never corrugated rings.
    for(int fold=0;fold<7;fold++){
     float center=.20f+fold*.094f+.014f*Mathf.Sin(a*2.0f+fold*.71f)+.009f*Mathf.Sin(a*3.0f-fold);
     float faceWeight=.35f+.65f*Bell(front,0,1.9f);
     float depth=(.006f+.011f*compression)*faceWeight*(1-tension*.82f);
     wrinkles+=depth*(Bell(t,center,.018f)-.57f*Bell(t,center+.024f,.014f));
    }
    wrinkles+=.020f*Bell(front,0,.7f)*Bell(t,.86f,.07f)*(1-tension*.7f);
    float vein=.0024f*Mathf.Pow(Mathf.Max(0,Mathf.Cos(a*5+.7f*Mathf.Sin(t*14))),24)*Mathf.Sin(t*Mathf.PI);
    wrinkles+=vein+.0011f*Mathf.Sin(a*13+t*191)*Mathf.Sin(a*7-t*97)*Mathf.Sin(t*Mathf.PI);
    // Tight under-desk bends compress the cross-section before the skin can
    // fold through its opposite side. The socket itself keeps its exact seal.
    float crossSection=radius+tendons+throat+vertebra+wrinkles;
    if(r>0&&r<Rings-2)crossSection=Mathf.Min(crossSection,Mathf.Max(.048f,bendRadius*.78f));
    // Elliptical throat instead of a circular hose; taper the deformation at the
    // socket so the final ring remains entirely inside the imported head.
    float ellipse=1+.075f*Mathf.Cos(2*front)*Mathf.Sin(t*Mathf.PI);
    int i=r*(Sides+1)+s;vertices[i]=transform.InverseTransformPoint(centers[r]+radial*crossSection*ellipse);uv[i]=new Vector2(s/(float)Sides,arc/.85f);colors[i]=new Color(1,1,1,t);
   }
  }
  mesh.vertices=vertices;mesh.uv=uv;mesh.colors=colors;mesh.RecalculateNormals();mesh.GetNormals(normals);
  for(int r=0;r<=Rings;r++){int first=r*(Sides+1),last=first+Sides;normals[first]=normals[last]=(normals[first]+normals[last]).normalized;}mesh.SetNormals(normals);mesh.RecalculateTangents();mesh.RecalculateBounds();
  properties.SetMatrix("_HeadWorldToLocal",head.worldToLocalMatrix);properties.SetFloat("_Glossiness",Mathf.Lerp(.19f,.25f,tension));surfaceRenderer.SetPropertyBlock(properties);
 }
 void OnDestroy(){if(mesh)Destroy(mesh);if(skinMaterial)Destroy(skinMaterial);}
}
