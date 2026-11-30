using System.Collections.Generic;
using UnityEngine;

// A capture-only, camera-local portrait made from the actual attacker's meshes.
// Gameplay has already ended; this never moves the live enemy or changes detection.
[DefaultExecutionOrder(200)]
public sealed class StudyJumpscare : MonoBehaviour {
 public enum Kind { Skeleton, Professor }
 public const float ImpactAt=.09f, Duration=1.65f;
 const int PortraitLayer=31;
 public bool Active {get;private set;}
 public bool Triggered {get;private set;}
 public int SoundStarts {get;private set;}
 public float Age {get;private set;}
 public Kind Style {get;private set;}
 public bool AudioReady=>skeletonClip&&professorClip;
 public int PortraitMeshes {get;private set;}
 public Camera PortraitCamera=>portraitCamera;
 public AudioSource ImpactSource=>hit;
 Camera eye,portraitCamera;AudioSource hit;AudioClip skeletonClip,professorClip;
 Transform stage,face;Light key,rim,bounce;Texture2D vignette;
 ProfessorNeck stretchedNeck;
 int savedMask;bool automation,audioPaused;readonly List<Transform> jawParts=new List<Transform>();
 readonly List<Vector3> jawPositions=new List<Vector3>();
 readonly List<Quaternion> jawRotations=new List<Quaternion>();
 readonly Dictionary<Material,Material> portraitMaterials=new Dictionary<Material,Material>();
 public float JawAngle {get;private set;}
 public float FaceDistance=>face?face.localPosition.z:0;
 readonly Dictionary<Light,int> sceneLightMasks=new Dictionary<Light,int>();
 public void Initialize(Camera camera,bool automated=false){
  eye=camera;automation=automated;savedMask=eye.cullingMask;
  skeletonClip=Resources.Load<AudioClip>("Jumpscare/SkeletonHit");professorClip=Resources.Load<AudioClip>("Jumpscare/ProfessorHit");
  if(!AudioReady)Debug.LogError("Capture stingers are missing.",this);
  if(skeletonClip)skeletonClip.LoadAudioData();if(professorClip)professorClip.LoadAudioData();
  hit=gameObject.AddComponent<AudioSource>();hit.playOnAwake=false;hit.spatialBlend=0;hit.loop=false;hit.volume=.85f;hit.priority=0;hit.dopplerLevel=0;hit.reverbZoneMix=0;
  vignette=new Texture2D(128,128,TextureFormat.RGBA32,false);vignette.wrapMode=TextureWrapMode.Clamp;
  for(int y=0;y<128;y++)for(int x=0;x<128;x++){float r=new Vector2((x-63.5f)/63.5f,(y-63.5f)/63.5f).magnitude;vignette.SetPixel(x,y,new Color(.005f,.008f,.01f,Mathf.Clamp01((r-.35f)*.9f)));}vignette.Apply();
 }
 public void Begin(Transform attacker,Kind kind,bool automated=false){
  if(Triggered||!attacker||!eye)return;Triggered=true;Active=true;Style=kind;automation=automated;Age=0;
  var root=new GameObject("Capture / isolated portrait");stage=root.transform;stage.SetParent(eye.transform,false);
  // Separate culling prevents tabletops, drawing boards and walls covering the scare.
  eye.cullingMask=savedMask&~(1<<PortraitLayer);
  foreach(var light in FindObjectsByType<Light>(FindObjectsSortMode.None)){sceneLightMasks[light]=light.cullingMask;light.cullingMask&=~(1<<PortraitLayer);}
  var cam=new GameObject("Capture camera");cam.transform.SetParent(stage,false);portraitCamera=cam.AddComponent<Camera>();
  portraitCamera.clearFlags=CameraClearFlags.SolidColor;portraitCamera.backgroundColor=new Color(.002f,.003f,.004f);portraitCamera.cullingMask=1<<PortraitLayer;
  portraitCamera.depth=eye.depth+10;portraitCamera.rect=eye.rect;portraitCamera.nearClipPlane=.015f;portraitCamera.farClipPlane=6;portraitCamera.fieldOfView=58;portraitCamera.allowHDR=true;
  face=new GameObject("Capturing face").transform;face.SetParent(stage,false);
  var centered=new GameObject("Centered anatomy").transform;centered.SetParent(face,false);
  Bounds bounds=new Bounds();bool hasBounds=false;
  foreach(var filter in attacker.GetComponentsInChildren<MeshFilter>(true)){
   var renderer=filter.GetComponent<MeshRenderer>();if(!filter.sharedMesh||!renderer||!renderer.enabled||!filter.gameObject.activeInHierarchy)continue;
   string part=filter.name;for(var p=filter.transform.parent;p&&p!=attacker;p=p.parent)part=p.name+"/"+part;
   var o=new GameObject(part,typeof(MeshFilter),typeof(MeshRenderer));o.layer=PortraitLayer;o.transform.SetParent(centered,false);
   Matrix4x4 m=attacker.worldToLocalMatrix*filter.transform.localToWorldMatrix;
   o.transform.localPosition=m.GetColumn(3);o.transform.localRotation=m.rotation;o.transform.localScale=m.lossyScale;
   o.GetComponent<MeshFilter>().sharedMesh=filter.sharedMesh;var copy=o.GetComponent<MeshRenderer>();var materials=renderer.sharedMaterials;
   if(kind==Kind.Skeleton)for(int i=0;i<materials.Length;i++)if(materials[i]&&materials[i].HasProperty("_CaptureDamage")){
    if(!portraitMaterials.TryGetValue(materials[i],out var damaged)){damaged=new Material(materials[i]);damaged.SetFloat("_CaptureDamage",1);portraitMaterials[materials[i]]=damaged;}materials[i]=damaged;
   }
   copy.sharedMaterials=materials;
   copy.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;copy.receiveShadows=true;
   Bounds b=filter.sharedMesh.bounds;
   for(int i=0;i<8;i++){Vector3 corner=b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1));Vector3 p=m.MultiplyPoint3x4(corner);if(!hasBounds){bounds=new Bounds(p,Vector3.zero);hasBounds=true;}else bounds.Encapsulate(p);}
   if(kind==Kind.Skeleton&&(part.ToLowerInvariant().Contains("jaw")||part.Contains("LowerTeeth")||part.ToLowerInvariant().Contains("mandible")||(part.Contains("incisor")&&o.transform.localPosition.y<-.11f))){jawParts.Add(o.transform);jawPositions.Add(o.transform.localPosition);jawRotations.Add(o.transform.localRotation);}
   PortraitMeshes++;
  }
  float size=.80f/Mathf.Max(.05f,bounds.size.y);centered.localPosition=-bounds.center*size;centered.localScale=Vector3.one*size;
  if(kind==Kind.Professor){var n=new GameObject("Capture / stretched neck");n.layer=PortraitLayer;n.transform.SetParent(stage,false);stretchedNeck=n.AddComponent<ProfessorNeck>();stretchedNeck.Initialize(Resources.Load<Material>("Professor/SkinDetail"));}
  key=PortraitLight("Cold frontal strike",new Vector3(-.58f,kind==Kind.Skeleton?.65f:-.26f,.28f),new Color(.65f,.79f,1),.95f);
  rim=PortraitLight("Warm edge",new Vector3(.62f,.45f,1.12f),new Color(1,.35f,.17f),.48f);
  if(kind==Kind.Skeleton){
   key.transform.localPosition=new Vector3(-.56f,.39f,.32f);key.color=new Color(.85f,.89f,1);
   rim.transform.localPosition=new Vector3(.55f,.25f,1.15f);rim.color=new Color(.21f,.51f,.70f);rim.intensity=1.0f;
   bounce=PortraitLight("Jaw / reflected blood light",new Vector3(.15f,-.5f,.18f),new Color(.70f,.12f,.075f),.5f);
  }
  hit.clip=kind==Kind.Skeleton?skeletonClip:professorClip;
  Pose();
 }
 Light PortraitLight(string name,Vector3 position,Color color,float intensity){
  var o=new GameObject(name);o.transform.SetParent(stage,false);o.transform.localPosition=position;var l=o.AddComponent<Light>();l.type=LightType.Point;l.range=3;l.color=color;l.intensity=intensity;l.cullingMask=1<<PortraitLayer;l.renderMode=LightRenderMode.ForcePixel;l.shadows=LightShadows.Soft;l.shadowBias=.008f;l.shadowNormalBias=.015f;return l;
 }
 public void Tick(float dt){
  if(!Active)return;Age+=Mathf.Max(0,dt);
  if(Age>=ImpactAt&&SoundStarts==0){SoundStarts++;if(hit.clip)hit.Play();}
  Pose();
  if(Age>=Duration){Active=false;portraitCamera.enabled=false;stage.gameObject.SetActive(false);hit.Stop();RestoreScene();}
 }
 void Pose(){
  if(!face)return;bool striking=Age>=ImpactAt;face.gameObject.SetActive(striking);key.enabled=rim.enabled=striking;
  if(stretchedNeck)stretchedNeck.gameObject.SetActive(striking);if(bounce)bounce.enabled=striking;
  float rush=Mathf.Clamp01((Age-ImpactAt)/.14f);rush=1-Mathf.Pow(1-rush,3);
  float sustain=Mathf.Clamp01((Age-.30f)/.85f),shake=striking?Mathf.Exp(-Mathf.Max(0,Age-.20f)*4):0;
  float x=Mathf.Sin(Age*87)*.017f*shake,y=Mathf.Sin(Age*61)*.012f*shake;
  float roll=Style==Kind.Professor?Mathf.Lerp(168,188,sustain):Mathf.Lerp(-16,10,sustain);
  face.localPosition=new Vector3(x,y+(Style==Kind.Professor?Mathf.Lerp(.9f,.03f,rush):-.02f),Mathf.Lerp(2.15f,Style==Kind.Professor?.98f:.90f,rush)+Mathf.Sin(Age*21)*.012f*shake);
  face.localRotation=Quaternion.Euler(Style==Kind.Professor?-5:4,180+Mathf.Sin(Age*27)*2.5f*shake,roll);
  if(stretchedNeck)stretchedNeck.Pose(stage.TransformPoint(new Vector3(.18f,1.75f,2.2f)),stage.TransformPoint(new Vector3(.35f,1,1.4f)),stage.TransformPoint(new Vector3(0,.5f,.8f)),face,false);
  portraitCamera.fieldOfView=Mathf.Lerp(66,55,rush);
  key.intensity=.95f+.28f*Mathf.Exp(-Mathf.Max(0,Age-ImpactAt)*12);
  if(Style==Kind.Skeleton){
   // Two committed movements: initial invasion, a hanging jaw snap, then the final bite.
   float snap=Mathf.SmoothStep(0,1,Mathf.Clamp01((Age-.25f)/.09f));
   float bite=Mathf.SmoothStep(0,1,Mathf.Clamp01((Age-.57f)/.105f));
   float recoil=Mathf.SmoothStep(0,1,Mathf.Clamp01((Age-.76f)/.12f));
   float twist=Mathf.Lerp(-24,26,snap)-recoil*15;
   face.localPosition=new Vector3(Mathf.Lerp(-.17f,.06f,rush)+x*.5f-bite*.08f,Mathf.Lerp(.2f,.035f,rush)+y*.6f+bite*.12f,Mathf.Lerp(2.15f,.94f,rush)-bite*.20f+recoil*.035f);
   face.localRotation=Quaternion.Euler(Mathf.Lerp(-8,9,bite),180+Mathf.Lerp(15,-12,snap)+recoil*8,twist+Mathf.Sin(Age*65)*shake*1.4f);
   portraitCamera.fieldOfView=Mathf.Lerp(69,61,rush)+bite*3;
   JawAngle=Mathf.Lerp(5,49,snap)-bite*25+Mathf.Sin(Age*52)*shake*2;
   var hinge=new Vector3(0,-.082f,-.014f);var jawRotation=Quaternion.Euler(JawAngle,0,-5*snap);
   for(int i=0;i<jawParts.Count;i++){jawParts[i].localPosition=hinge+jawRotation*(jawPositions[i]-hinge)+Vector3.down*(.008f*snap);jawParts[i].localRotation=jawRotation*jawRotations[i];}
   key.intensity=1.45f+.30f*Mathf.Exp(-Mathf.Max(0,Age-ImpactAt)*14)+.20f*bite;
   if(bounce)bounce.intensity=.25f+.12f*snap;
  }
 }
 void LateUpdate(){
  if(!Active)return;
  if(!automation&&!Application.isFocused){if(!audioPaused){hit.Pause();audioPaused=true;}return;}
  if(audioPaused){hit.UnPause();audioPaused=false;}Tick(Time.unscaledDeltaTime);
 }
 void OnGUI(){
  if(!Active)return;var old=GUI.matrix;var color=GUI.color;int depth=GUI.depth;GUI.matrix=Matrix4x4.identity;GUI.depth=-100;
  GUI.color=Color.white;GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),vignette);
  float fade=Age<ImpactAt?1:Mathf.Clamp01((Age-1.05f)/.50f);
  GUI.color=new Color(.002f,.003f,.004f,fade);GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture);
  GUI.color=color;GUI.matrix=old;GUI.depth=depth;
 }
 void RestoreScene(){if(eye)eye.cullingMask=savedMask;foreach(var pair in sceneLightMasks)if(pair.Key)pair.Key.cullingMask=pair.Value;sceneLightMasks.Clear();}
 void OnDestroy(){RestoreScene();if(stage)Destroy(stage.gameObject);if(vignette)Destroy(vignette);foreach(var m in portraitMaterials.Values)if(m)Destroy(m);}
}
