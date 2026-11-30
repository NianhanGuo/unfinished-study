using System.Collections.Generic;
using UnityEngine;

// Original graphite studies. Pressure, paper grain and correction strokes are
// deterministic: opening a notebook must never redraw or shimmer its marks.
public static class StudySymbols {
 static readonly Dictionary<string,Texture2D> cache=new Dictionary<string,Texture2D>();
 static int Hash(string value){unchecked{int h=17;foreach(char c in value)h=h*31+c;return h&0x7fffffff;}}
 sealed class Pencil {
  readonly int w,h,seed;readonly bool light,compact;readonly Color[] pixels;int stroke;
  public Pencil(int width,int height,int key,bool pale,bool small=false){w=width;h=height;seed=key;light=pale;compact=small;pixels=new Color[w*h];for(int i=0;i<pixels.Length;i++)pixels[i]=new Color(pale?1:.095f,pale?1:.073f,pale?1:.05f,0);}
  float Noise(int x,int y,int k){unchecked{uint q=(uint)(x*374761393+y*668265263+k*1274126177);q=(q^(q>>13))*1274126177;return (q&65535)/65535f;}}
  void Segment(Vector2 a,Vector2 b,float radius,float opacity,int key){
   var v=b-a;float square=v.sqrMagnitude;if(square<.0001f)return;
   int left=Mathf.Max(0,Mathf.FloorToInt(Mathf.Min(a.x,b.x)-radius-1)),right=Mathf.Min(w-1,Mathf.CeilToInt(Mathf.Max(a.x,b.x)+radius+1));
   int bottom=Mathf.Max(0,Mathf.FloorToInt(Mathf.Min(a.y,b.y)-radius-1)),top=Mathf.Min(h-1,Mathf.CeilToInt(Mathf.Max(a.y,b.y)+radius+1));
   for(int y=bottom;y<=top;y++)for(int x=left;x<=right;x++){
    Vector2 p=new Vector2(x+.5f,y+.5f);float t=Mathf.Clamp01(Vector2.Dot(p-a,v)/square);
    float grain=.61f+.39f*Noise(x,y,seed);float coverage=Mathf.Clamp01(radius+.65f-Vector2.Distance(p,a+v*t));
    float alpha=coverage*opacity*grain;if(alpha<.003f)continue;
    int n=y*w+x;var c=pixels[n];c.a=1-(1-c.a)*(1-alpha);pixels[n]=c;
   }
  }
  void Path(float weight,float opacity,bool correction,params float[] points){
   int key=seed+stroke++*137;float phase=Noise(key,11,seed)*6.283185f;
   for(int i=0;i<points.Length-2;i+=2){
    Vector2 a=new Vector2(points[i]*w,(1-points[i+1])*h),b=new Vector2(points[i+2]*w,(1-points[i+3])*h);
    var d=b-a;float length=d.magnitude;if(length<.001f)continue;var normal=new Vector2(-d.y,d.x)/length;
    int parts=Mathf.Max(2,Mathf.CeilToInt(length/6));Vector2 previous=a;
    for(int j=1;j<=parts;j++){
     float t=j/(float)parts;float drift=Mathf.Sin(t*Mathf.PI)*(Mathf.Sin(t*5.3f+phase)*.9f+Mathf.Sin(t*15+phase)*.28f);
     Vector2 next=Vector2.Lerp(a,b,t)+normal*drift*(compact?.42f:1);
     float pressure=.79f+.21f*Mathf.Sin(t*Mathf.PI+phase*.35f);float radius=(compact?3.1f:2.05f)*weight*pressure;
     Segment(previous,next,radius,opacity,key);previous=next;
    }
    if(correction&&!compact&&i%4==0){
     Vector2 offset=normal*(1.7f+Noise(i,key,seed));
     Segment(Vector2.Lerp(a,b,.06f)+offset,Vector2.Lerp(a,b,.82f)+offset,.70f*weight,.20f,key+3);
    }
   }
  }
  public void P(params float[] p){Path(1,.86f,true,p);}
  public void D(params float[] p){Path(compact?.65f:.56f,compact?.66f:.51f,false,p);}
  public void Oval(float x,float y,float rx,float ry){var p=new float[50];for(int i=0;i<=24;i++){float a=i*Mathf.PI/12;p[i*2]=x+Mathf.Cos(a)*rx;p[i*2+1]=y+Mathf.Sin(a)*ry;}P(p);}
  public void Shade(params float[] polygon){
   if(compact)return;
   float min=2,max=-2;for(int i=0;i<polygon.Length;i+=2){float s=polygon[i]+polygon[i+1];min=Mathf.Min(min,s);max=Mathf.Max(max,s);}
   for(float level=min+.025f;level<max;level+=.033f){
    var hits=new List<Vector2>();
    for(int i=0;i<polygon.Length;i+=2){int j=(i+2)%polygon.Length;Vector2 a=new Vector2(polygon[i],polygon[i+1]),b=new Vector2(polygon[j],polygon[j+1]);float da=a.x+a.y,db=b.x+b.y;if((level>=da&&level<db)||(level>=db&&level<da)){float t=(level-da)/(db-da);hits.Add(Vector2.Lerp(a,b,t));}}
    if(hits.Count>=2)D(hits[0].x,hits[0].y,hits[1].x,hits[1].y);
   }
  }
  public Texture2D Finish(string name,bool mipmap=true){var t=new Texture2D(w,h,TextureFormat.RGBA32,mipmap){name=name,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};t.SetPixels(pixels);t.Apply();return t;}
 }
 public static Texture2D Icon(string id,bool light=false,bool compact=false){
  compact|=light;string key=id+(light?"-light":"-ink")+(compact?"-small":"-study");if(cache.TryGetValue(key,out var old)&&old)return old;
  var p=new Pencil(256,256,Hash(id),light,compact);
  switch(id){
   case "glue":
    p.Shade(.57f,.36f,.71f,.33f,.72f,.79f,.59f,.86f);
    p.P(.29f,.38f,.30f,.80f,.37f,.86f,.59f,.86f,.72f,.79f,.71f,.33f,.59f,.26f,.42f,.28f,.29f,.38f);
    p.P(.42f,.28f,.43f,.18f,.57f,.16f,.59f,.26f);p.P(.46f,.17f,.47f,.08f,.52f,.045f,.55f,.16f);
    p.D(.31f,.38f,.58f,.40f,.71f,.33f);p.D(.59f,.40f,.59f,.84f);
    p.P(.36f,.49f,.53f,.50f,.54f,.69f,.36f,.68f,.36f,.49f);p.D(.38f,.54f,.50f,.55f);p.D(.39f,.62f,.48f,.62f);
    p.D(.26f,.88f,.64f,.91f,.76f,.85f);break;
   case "clamp":
    p.Shade(.25f,.22f,.36f,.17f,.32f,.65f,.57f,.68f,.55f,.76f,.24f,.71f);
    p.P(.75f,.15f,.44f,.12f,.28f,.19f,.22f,.36f,.23f,.66f,.31f,.76f,.70f,.77f);
    p.P(.74f,.24f,.46f,.22f,.36f,.29f,.33f,.56f,.38f,.64f,.69f,.65f);
    p.P(.75f,.15f,.74f,.29f,.64f,.29f);p.P(.69f,.48f,.66f,.89f);p.P(.74f,.49f,.71f,.89f);
    p.P(.58f,.46f,.78f,.48f,.77f,.53f,.57f,.51f,.58f,.46f);p.P(.52f,.89f,.84f,.92f);p.D(.57f,.92f,.82f,.95f);
    for(int j=0;j<7;j++){float y=.57f+j*.039f;p.D(.65f,y,.75f,y-.018f);}break;
   case "board":case "cut panel":
    p.Shade(.20f,.76f,.68f,.84f,.84f,.72f,.83f,.78f,.69f,.90f,.19f,.82f);
    p.P(.21f,.17f,.72f,.22f,.84f,.72f,.68f,.84f,.20f,.76f,.21f,.17f);
    p.P(.20f,.76f,.19f,.82f,.69f,.90f,.83f,.78f,.84f,.72f);p.D(.68f,.84f,.69f,.90f);
    p.D(.26f,.22f,.67f,.26f);p.D(.28f,.68f,.39f,.70f);p.D(.53f,.74f,.65f,.76f);
    if(id=="cut panel"){p.P(.39f,.79f,.38f,.42f,.58f,.44f,.62f,.83f);p.Shade(.55f,.45f,.58f,.44f,.62f,.83f,.58f,.82f);}break;
   case "cutter":
    p.Shade(.13f,.64f,.71f,.77f,.90f,.64f,.89f,.71f,.71f,.84f,.13f,.71f);
    p.P(.12f,.45f,.66f,.48f,.90f,.64f,.71f,.77f,.13f,.64f,.12f,.45f);
    p.P(.13f,.64f,.13f,.71f,.71f,.84f,.89f,.71f,.90f,.64f);p.D(.71f,.77f,.71f,.84f);
    for(int j=0;j<4;j++){float x=.22f+j*.11f;p.D(x,.48f,x+.17f,.70f);p.D(.15f,.50f+j*.035f,.70f,.61f+j*.035f);}
    p.P(.23f,.51f,.69f,.15f,.77f,.18f,.31f,.57f,.23f,.51f);p.P(.69f,.15f,.80f,.08f,.88f,.11f,.77f,.18f);
    p.Oval(.24f,.52f,.032f,.024f);break;
   case "printer":
    p.Shade(.73f,.39f,.88f,.33f,.87f,.69f,.73f,.79f);
    p.P(.16f,.42f,.73f,.45f,.88f,.33f,.35f,.28f,.16f,.42f,.17f,.76f,.73f,.79f,.87f,.69f,.88f,.33f);
    p.P(.73f,.45f,.73f,.79f);p.P(.30f,.34f,.30f,.13f,.66f,.16f,.67f,.38f);p.D(.35f,.21f,.60f,.23f);p.D(.35f,.27f,.57f,.29f);
    p.P(.29f,.67f,.62f,.68f,.61f,.89f,.27f,.87f,.29f,.67f);p.D(.33f,.74f,.56f,.75f);p.D(.32f,.81f,.51f,.82f);
    p.Oval(.65f,.53f,.022f,.019f);p.D(.20f,.61f,.67f,.63f);break;
   case "sketch A":case "sketch B":case "label":
    p.Shade(.74f,.23f,.79f,.21f,.82f,.86f,.28f,.90f,.28f,.86f,.76f,.82f);
    p.P(.24f,.13f,.63f,.10f,.75f,.22f,.78f,.82f,.26f,.87f,.24f,.13f);p.P(.63f,.10f,.62f,.24f,.75f,.22f);
    if(id=="label"){for(int i=0;i<4;i++){float y=.36f+i*.10f;p.D(.34f,y,.64f-(i%2)*.06f,y-.018f);}p.D(.34f,.77f,.42f,.76f,.46f,.78f,.56f,.73f);}
    else if(id=="sketch A"){
     p.P(.34f,.64f,.34f,.42f,.52f,.31f,.66f,.42f,.66f,.65f,.51f,.72f,.34f,.64f);p.D(.34f,.42f,.51f,.51f,.66f,.42f);p.D(.51f,.51f,.51f,.72f);p.Shade(.51f,.51f,.66f,.42f,.66f,.65f,.51f,.72f);
    }else{
     p.P(.34f,.70f,.35f,.39f,.65f,.37f,.68f,.68f,.34f,.70f);p.P(.43f,.69f,.43f,.51f,.48f,.46f,.53f,.46f,.58f,.51f,.59f,.69f);p.D(.32f,.76f,.69f,.73f);
    }break;
   case "base":
    p.Shade(.12f,.70f,.68f,.85f,.89f,.67f,.88f,.73f,.69f,.91f,.12f,.76f);
    p.P(.12f,.70f,.34f,.54f,.89f,.67f,.68f,.85f,.12f,.70f,.12f,.76f,.69f,.91f,.88f,.73f,.89f,.67f);p.D(.68f,.85f,.69f,.91f);
    p.P(.32f,.58f,.32f,.25f,.53f,.15f,.72f,.24f,.72f,.59f,.53f,.70f,.32f,.58f);p.P(.32f,.25f,.53f,.35f,.72f,.24f);p.P(.53f,.35f,.53f,.70f);p.Shade(.53f,.35f,.72f,.24f,.72f,.59f,.53f,.70f);break;
   case "facade":
    p.P(.22f,.81f,.21f,.19f,.47f,.13f,.42f,.32f,.54f,.43f,.45f,.57f,.55f,.76f,.22f,.81f);
    p.P(.58f,.15f,.75f,.12f,.79f,.75f,.64f,.78f,.57f,.58f,.65f,.43f,.54f,.31f,.58f,.15f);
    p.D(.29f,.28f,.38f,.26f,.38f,.42f,.29f,.44f,.29f,.28f);p.D(.64f,.25f,.70f,.24f,.71f,.40f,.66f,.40f);
    p.Shade(.25f,.65f,.47f,.62f,.52f,.76f,.25f,.79f);p.D(.17f,.86f,.78f,.82f,.84f,.85f);break;
   case "display":
    p.Shade(.14f,.76f,.80f,.82f,.88f,.73f,.87f,.79f,.81f,.88f,.13f,.81f);
    p.P(.13f,.22f,.81f,.18f,.88f,.73f,.80f,.82f,.14f,.76f,.13f,.22f);p.P(.14f,.76f,.13f,.81f,.81f,.88f,.87f,.79f);
    p.P(.22f,.31f,.43f,.29f,.45f,.57f,.24f,.59f,.22f,.31f);p.P(.53f,.29f,.74f,.28f,.77f,.58f,.55f,.59f,.53f,.29f);
    p.D(.27f,.51f,.28f,.41f,.34f,.36f,.40f,.41f,.40f,.51f,.27f,.51f);p.D(.59f,.52f,.60f,.38f,.69f,.37f,.71f,.52f);p.D(.25f,.67f,.73f,.67f);break;
   case "eye":
    p.P(.10f,.52f,.22f,.38f,.38f,.30f,.57f,.30f,.76f,.39f,.90f,.51f,.75f,.63f,.56f,.70f,.37f,.69f,.20f,.62f,.10f,.52f);
    p.Oval(.50f,.50f,.15f,.18f);p.Oval(.50f,.50f,.055f,.085f);p.D(.15f,.32f,.36f,.22f,.61f,.22f,.79f,.31f);break;
   case "pencil":
    p.P(.22f,.76f,.66f,.13f,.81f,.24f,.35f,.87f,.22f,.76f);p.P(.22f,.76f,.15f,.95f,.35f,.87f);p.D(.29f,.81f,.74f,.19f);p.D(.19f,.87f,.25f,.91f);p.P(.64f,.17f,.78f,.28f);p.Shade(.29f,.81f,.74f,.19f,.81f,.24f,.35f,.87f);break;
   case "book":
    p.P(.12f,.20f,.32f,.16f,.50f,.23f,.68f,.16f,.87f,.20f,.87f,.78f,.68f,.74f,.50f,.82f,.32f,.75f,.12f,.79f,.12f,.20f);p.P(.50f,.23f,.50f,.82f);
    p.D(.09f,.25f,.08f,.84f,.33f,.80f,.50f,.87f,.69f,.79f,.91f,.83f,.90f,.24f);
    for(int i=0;i<3;i++){float y=.35f+i*.13f;p.D(.20f,y,.32f,y-.02f,.41f,y+.02f);p.D(.59f,y+.01f,.70f,y-.02f,.80f,y);}break;
   case "location":p.Oval(.5f,.5f,.16f,.17f);p.Oval(.49f,.5f,.10f,.11f);p.Oval(.51f,.51f,.055f,.06f);break;
   default:p.P(.2f,.2f,.8f,.19f,.81f,.8f,.19f,.81f,.2f,.2f);break;
  }
  return cache[key]=p.Finish("Graphite / "+key);
 }
 // Tabletop cards use opaque materials, so bake the drawing onto paper rather
 // than letting a transparent UI texture turn its empty area into black ink.
 public static Texture2D PaperIcon(string id){
  string key="paper-"+id;if(cache.TryGetValue(key,out var saved)&&saved)return saved;
  var sketch=Icon(id);var pixels=sketch.GetPixels();for(int i=0;i<pixels.Length;i++){
   float grain=((i*31+i/256*17)%29)/2900f;var paper=new Color(.83f-grain,.79f-grain,.68f-grain,1);var c=Color.Lerp(paper,pixels[i],pixels[i].a);c.a=1;pixels[i]=c;
  }
  var tex=new Texture2D(sketch.width,sketch.height,TextureFormat.RGB24,true){name="Paper / "+id,filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};tex.SetPixels(pixels);tex.Apply();return cache[key]=tex;
 }
 // A cached, textured stroke keeps map walls, arrows and pencil ticks in the
 // same medium as the object drawings. Textures are generated once per segment.
 public static void Stroke(Vector2 a,Vector2 b,Color color,float width=2){
  float length=Vector2.Distance(a,b);if(length<.1f)return;
  int span=Mathf.Clamp(Mathf.CeilToInt(length*2),24,1024);int seed=Hash(a.x.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+":"+a.y.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+":"+b.x.ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+":"+b.y.ToString("F1",System.Globalization.CultureInfo.InvariantCulture));
  string key="line-"+span+"-"+seed;
  if(!cache.TryGetValue(key,out var tex)||!tex){var p=new Pencil(span,32,seed,true);p.P(.005f,.49f,.23f,.53f,.54f,.47f,.78f,.51f,.995f,.48f);p.D(.03f,.63f,.40f,.59f,.78f,.64f);tex=p.Finish("Graphite stroke",false);cache[key]=tex;}
  var matrix=GUI.matrix;var tint=GUI.color;GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(a.x,a.y,0),Quaternion.Euler(0,0,Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg),Vector3.one);GUI.color=color;GUI.DrawTexture(new Rect(0,-width*3,length,width*6),tex);GUI.color=tint;GUI.matrix=matrix;
 }
 public static Texture2D DrawingNote(){
  const string key="drawing-note";if(cache.TryGetValue(key,out var saved)&&saved)return saved;
  const int w=512,h=512;var pixels=new Color[w*h];for(int i=0;i<pixels.Length;i++)pixels[i]=new Color(.79f,.75f,.65f);
  string[] ids={"eye","pencil","display"};
  for(int j=0;j<3;j++){var icon=Icon(ids[j]);for(int y=0;y<128;y++)for(int x=0;x<128;x++){var ink=icon.GetPixelBilinear((x+.5f)/128,(y+.5f)/128);int k=(330-j*140+y)*w+192+x;pixels[k]=Color.Lerp(pixels[k],ink,ink.a);}}
  var t=new Texture2D(w,h,TextureFormat.RGB24,false){name="Observation to drawing / graphite note",hideFlags=HideFlags.HideAndDontSave};t.SetPixels(pixels);t.Apply();cache[key]=t;return t;
 }
}
