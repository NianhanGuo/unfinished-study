using System;
using UnityEngine;

[Serializable] public class CharcoalStroke { public float[] xy;public float width,ink; }
[Serializable] public class CharcoalPage { public CharcoalStroke[] strokes; }
[Serializable] public class CharcoalBook { public CharcoalPage[] pages; }
public class StudyDrawing : MonoBehaviour {
 public Renderer paper;public Transform pencilRig; public Texture2D[] backgrounds, finished;
 public Texture2D[] Pages{get;private set;}
 public Vector2 PenUV{get;private set;}public bool TipDown{get;private set;}
 public int StrokeCount(int p){return book.pages[p].strokes.Length;}
 CharcoalBook book;Color32[][] pixels;float[] rendered;int width=768,height=1024,current=-1;Material material;
 public void Initialize(){
  width=backgrounds[0].width;height=backgrounds[0].height;
  book=JsonUtility.FromJson<CharcoalBook>(Resources.Load<TextAsset>("strokeBook").text);
  Pages=new Texture2D[3];pixels=new Color32[3][];rendered=new float[3];
  for(int i=0;i<3;i++){pixels[i]=backgrounds[i].GetPixels32();Pages[i]=new Texture2D(width,height,TextureFormat.RGBA32,false);Pages[i].SetPixels32(pixels[i]);Pages[i].Apply();}
  material=paper.material;Select(0);
 }
 public void Select(int p){if(current==p)return;current=p;material.mainTexture=Pages[p];}
 public string Stage(float progress){return progress<.16f?"GESTURE":progress<.62f?"CONTOUR":"SHADOW & DETAIL";}
 public void RenderProgress(int p,float progress,bool marking){
  Select(p);float target=Mathf.Clamp01(progress)*StrokeCount(p);float prev=rendered[p];
  if(target>prev){
   for(int i=Mathf.FloorToInt(prev);i<=Mathf.Min(Mathf.FloorToInt(target),StrokeCount(p)-1);i++){
    var st=book.pages[p].strokes[i];float a=Mathf.Clamp01(prev-i),b=Mathf.Clamp01(target-i);DrawSection(p,st,a,b);
   }
   rendered[p]=target;Pages[p].SetPixels32(pixels[p]);Pages[p].Apply(false);
  }
  int index=Mathf.Min(Mathf.FloorToInt(target),StrokeCount(p)-1);float fraction=target-Mathf.Floor(target);
  PenUV=Point(book.pages[p].strokes[index],Mathf.Clamp01(fraction/.84f));TipDown=marking && fraction<.84f;
  if(pencilRig){
   Vector3 pos=new Vector3((PenUV.x-.5f)*.426f,.019f,(.5f-PenUV.y)*.562f);
   float lift=marking?(fraction>.84f?Mathf.Sin((fraction-.84f)/.16f*Mathf.PI)*.014f:0):.035f;
   pos.y+=lift;pencilRig.localPosition=Vector3.Lerp(pencilRig.localPosition,pos,Time.deltaTime*32);
   pencilRig.localRotation=Quaternion.Euler(0,Mathf.Sin(Time.time*1.7f)*3,Mathf.Sin(Time.time*2)*1.2f);
  }
 }
 Vector2 Point(CharcoalStroke st,float t){int count=st.xy.Length/2;float n=Mathf.Clamp01(t)*(count-1);int i=Mathf.Min((int)n,count-2);return Vector2.Lerp(new Vector2(st.xy[i*2],st.xy[i*2+1]),new Vector2(st.xy[i*2+2],st.xy[i*2+3]),n-i);}
 void DrawSection(int p,CharcoalStroke st,float from,float to){
  from=Mathf.Clamp01(from/.84f);to=Mathf.Clamp01(to/.84f);if(to<=from)return;
  Vector2 last=Point(st,from);int steps=Mathf.Max(1,Mathf.CeilToInt((to-from)*st.xy.Length*9));
  for(int j=1;j<=steps;j++){Vector2 next=Point(st,Mathf.Lerp(from,to,j/(float)steps));Segment(p,last,next,st.width,st.ink);last=next;}
 }
 void Segment(int p,Vector2 a,Vector2 b,float radius,float opacity){
  a=new Vector2(a.x*width,(1-a.y)*height);b=new Vector2(b.x*width,(1-b.y)*height);int count=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(a,b)*1.3f));
  for(int i=0;i<=count;i++){
   Vector2 point=Vector2.Lerp(a,b,i/(float)count);int x0=Mathf.RoundToInt(point.x),y0=Mathf.RoundToInt(point.y);int r=Mathf.CeilToInt(radius);
   for(int dy=-r;dy<=r;dy++)for(int dx=-r;dx<=r;dx++){
    int x=x0+dx,y=y0+dy;if(x<0||y<0||x>=width||y>=height)continue;
    float dist=Mathf.Sqrt(dx*dx+dy*dy);if(dist>radius)continue;
    float grain=.48f+.52f*Mathf.Abs(Mathf.Sin(x*12.92f+y*78.23f));float strength=opacity*.3f*(1-dist/(radius+.5f))*grain;
    int n=y*width+x;Color32 c=pixels[p][n];c.r=(byte)Mathf.Lerp(c.r,29,strength);c.g=(byte)Mathf.Lerp(c.g,27,strength);c.b=(byte)Mathf.Lerp(c.b,24,strength);pixels[p][n]=c;
   }
  }
 }
 public void Ruin(int p){Segment(p,new Vector2(.28f,.79f),new Vector2(.82f,.2f),5,.9f);Segment(p,new Vector2(.3f,.82f),new Vector2(.84f,.21f),2,.8f);Pages[p].SetPixels32(pixels[p]);Pages[p].Apply();}
}
