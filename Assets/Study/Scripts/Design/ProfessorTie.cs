using UnityEngine;
// Small secondary motion follows acceleration; it does not drive the enemy's hit box.
public sealed class ProfessorTie:MonoBehaviour {
 const int Rows=18;Mesh mesh;Vector3[] v;Vector2[] uv;Vector3 lag,velocity;
 public void Initialize(){mesh=new Mesh{name="Woven hanging tie"};mesh.MarkDynamic();v=new Vector3[(Rows+1)*4];uv=new Vector2[v.Length];var tri=new int[Rows*12];int q=0;
  for(int i=0;i<Rows;i++){int a=i*4;foreach(var id in new[]{a,a+4,a+1,a+1,a+4,a+5,a+2,a+3,a+6,a+3,a+7,a+6})tri[q++]=id;}mesh.vertices=v;mesh.uv=uv;mesh.triangles=tri;gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;gameObject.AddComponent<MeshRenderer>().sharedMaterial=Resources.Load<Material>("ProfessorRefined/Tie");}
 public void Pose(Transform body,Vector3 movement,float dt){
  dt=Mathf.Min(dt,.05f);Vector3 target=-movement*.035f;velocity+=(target-lag)*35*dt;velocity*=Mathf.Exp(-dt*8);lag=Vector3.ClampMagnitude(lag+velocity*dt,.18f);
  Vector3 start=body.TransformPoint(new Vector3(0,-.34f,.72f));
  for(int j=0;j<=Rows;j++){float t=j/(float)Rows;Vector3 center=start+Vector3.down*t*.59f+body.forward*Mathf.Sin(t*Mathf.PI)*.035f+lag*t*t;float width=(.035f+.025f*Mathf.Sin(t*Mathf.PI))*Mathf.Min(1,(1-t)*8);
   for(int back=0;back<2;back++)for(int side=0;side<2;side++){int i=j*4+back*2+side;v[i]=transform.InverseTransformPoint(center+body.right*(side==0?-width:width)+body.forward*(back==0?-.0012f:.0012f));uv[i]=new Vector2(side,t);}}
  mesh.vertices=v;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();
 }
 void OnDestroy(){if(mesh)Destroy(mesh);}
}
