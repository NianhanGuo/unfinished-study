using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StudyGame : MonoBehaviour {
    public Camera eye; public CharacterController body; public Light headlamp;
    public Transform board, deathHand; public Renderer paper; public StudySubject[] subjects;
    public StudySkeleton[] skeletons; public Light[] ceilingLights; public Font serif;
    public AudioClip pencilClip, humClip; public Texture2D[] sketches;
    public Texture2D paperTexture;
    public enum Phase { Title, Playing, Paused, Lost, Won }
    public Phase phase = Phase.Title;
    public float memory, observation; public int selected = -1; public bool drawing;
    public float elapsed; float yaw, pitch, lower, endTime, footTime, pulse;
    Transform charcoal; Vector3 charcoalStart;
    AudioSource pencil, room; Texture2D white; GUIStyle small, titleStyle, label, italic;
    public static StudyGame Instance;
    [NonSerialized] public bool automation, automatedDraw;
    public void AimAt(Vector3 point){var d=point-eye.transform.position;yaw=Quaternion.LookRotation(d).eulerAngles.y;pitch=-Mathf.Asin(d.normalized.y)*Mathf.Rad2Deg;}
    public void StartStudy(){Begin();}

    readonly Color cream = new Color(.82f,.79f,.68f);
    void Awake(){ Instance=this; }
    void Start(){
        charcoal=board.Find("Charcoal pencil");if(charcoal)charcoalStart=charcoal.localPosition;
        white=Texture2D.whiteTexture; yaw=body.transform.eulerAngles.y;
        pencil=gameObject.AddComponent<AudioSource>(); pencil.clip=pencilClip; pencil.loop=true; pencil.volume=0; pencil.Play();
        room=gameObject.AddComponent<AudioSource>(); room.clip=humClip; room.loop=true; room.volume=.18f; room.Play();
        Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
        foreach(var s in skeletons) s.Init(this);
        StudyNavigation.Build();
        #if UNITY_EDITOR
        if(System.IO.File.Exists("StudyQA.request")){System.IO.File.Delete("StudyQA.request");gameObject.AddComponent<StudyQA>();}
        #endif
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-studyCapture")>=0) StartCoroutine(CaptureTour());
    }
    System.Collections.IEnumerator CaptureTour(){
        automation=true;Application.runInBackground=true;
        string folder=System.IO.Path.GetFullPath(Application.dataPath+"/../../../Previews");System.IO.Directory.CreateDirectory(folder);
        yield return new WaitForSeconds(2);ScreenCapture.CaptureScreenshot(folder+"/Mac-title.png");
        yield return new WaitForSeconds(1);Begin();AimAt(subjects[0].focus.position);
        foreach(var s in skeletons)s.enabled=false;
        yield return new WaitForSeconds(2);ScreenCapture.CaptureScreenshot(folder+"/Mac-playing.png");
        automatedDraw=true;subjects[0].progress=.6f;
        yield return new WaitForSeconds(2);ScreenCapture.CaptureScreenshot(folder+"/Mac-drawing.png");
        yield return new WaitForSeconds(1);automatedDraw=false;
        foreach(var s in subjects)s.progress=1;
        yield return new WaitForSeconds(2);ScreenCapture.CaptureScreenshot(folder+"/Mac-victory.png");
        yield return new WaitForSeconds(1);Application.Quit();
    }
    void OnApplicationFocus(bool focused){if(!automation && !focused && phase==Phase.Playing) Pause();}
    void Begin(){phase=Phase.Playing; Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;}
    void Pause(){phase=Phase.Paused; drawing=false;pencil.volume=0;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
    public void Finish(bool success){
        if(phase!=Phase.Playing)return;
        phase=success?Phase.Won:Phase.Lost;endTime=Time.time;drawing=false;pencil.volume=0;
        Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
        foreach(var s in skeletons) s.Silence();
        if(success){foreach(var l in ceilingLights)l.intensity=1.8f; headlamp.intensity=.5f;RenderSettings.ambientLight=new Color(.27f,.29f,.25f);RenderSettings.fogDensity=.012f;}
        room.volume=success?.09f:0;
    }
    public bool Illuminated(Vector3 p){
        Vector3 delta=p-headlamp.transform.position;
        return delta.magnitude<headlamp.range && Vector3.Angle(headlamp.transform.forward,delta)<headlamp.spotAngle*.44f && !Physics.Linecast(headlamp.transform.position,p,1<<8);
    }
    public int GetObserved(){
        int found=-1;float angle=13;
        for(int i=0;i<subjects.Length;i++){
            Vector3 d=subjects[i].focus.position-eye.transform.position;float a=Vector3.Angle(eye.transform.forward,d);
            if(d.magnitude<10 && a<angle && Illuminated(subjects[i].focus.position)){angle=a; found=i;}
        }return found;
    }
    void Update(){
        if(phase==Phase.Title){eye.transform.localRotation=Quaternion.Euler(2+Mathf.Sin(Time.time*.15f)*1.2f,Mathf.Sin(Time.time*.12f)*3,0);return;}
        if(Input.GetKeyDown(KeyCode.Escape)){if(phase==Phase.Playing)Pause();else if(phase==Phase.Paused)Begin();}
        if(phase==Phase.Lost && deathHand){deathHand.gameObject.SetActive(true);deathHand.localPosition=Vector3.Lerp(new Vector3(.65f,-.42f,.6f),new Vector3(.13f,-.2f,.42f),Mathf.Clamp01((Time.time-endTime)/.55f));}
        if(phase!=Phase.Playing)return;
        elapsed+=Time.deltaTime;
        if(!automation)yaw+=Input.GetAxis("Mouse X")*2.0f;
        if(!automation && !drawing)pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*1.7f,-65,65);
        bool wants=automation?automatedDraw:(Input.GetKey(KeyCode.Space)||Input.GetMouseButton(0));
        drawing=wants && selected>=0 && subjects[selected].progress<1;
        lower=Mathf.MoveTowards(lower,drawing?1:0,Time.deltaTime*3.2f);
        body.transform.rotation=Quaternion.Euler(0,yaw,0);
        eye.transform.localRotation=Quaternion.Euler(Mathf.Lerp(pitch,52,Mathf.SmoothStep(0,1,lower)),0,Mathf.Sin(elapsed*1.2f)*.13f);
        board.localPosition=Vector3.Lerp(new Vector3(.13f,-.58f,.5f),new Vector3(0,-.05f,.64f),lower);
        board.localRotation=Quaternion.Euler(Mathf.Lerp(-35,-67,lower),0,Mathf.Lerp(-8,0,lower));
        Vector3 input=automation?Vector3.zero:new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")).normalized;
        float speed=drawing?.65f:2.35f;
        body.Move((body.transform.TransformDirection(input)*speed+Vector3.down*4)*Time.deltaTime);
        if(!drawing && lower<.15f){
            int seen=GetObserved();
            if(seen>=0 && subjects[seen].progress<1){
                if(selected!=seen){selected=seen;observation=0;memory=0;}
                observation+=Time.deltaTime;
                if(observation>=1.2f) memory=5;
            }else observation=0;
        }
        bool marking=drawing && lower>.8f && memory>0;
        if(marking){memory=Mathf.Max(0,memory-Time.deltaTime);subjects[selected].progress=Mathf.Min(1,subjects[selected].progress+Time.deltaTime/28f);}
        if(charcoal)charcoal.localPosition=charcoalStart+(marking?new Vector3(Mathf.Sin(elapsed*19)*.028f,0,Mathf.Sin(elapsed*11)*.018f):Vector3.zero);
        pencil.volume=Mathf.MoveTowards(pencil.volume,marking?.24f:0,Time.deltaTime*2);
        if(selected>=0){paper.material.SetTexture("_MainTex",sketches[selected]);paper.material.SetFloat("_Progress",subjects[selected].progress);}
        bool done=true;foreach(var s in subjects)if(s.progress<1)done=false;
        if(done)Finish(true);
        pulse+=Time.deltaTime;
        headlamp.intensity=4.6f+Mathf.Sin(pulse*17)*.025f;
        if(input.sqrMagnitude>.1f){footTime+=Time.deltaTime*speed;eye.transform.localPosition=new Vector3(0,1.58f+Mathf.Sin(footTime*5)*.012f,0);}
    }
    void Styles(){if(small!=null)return;
        small=new GUIStyle(GUI.skin.label){fontSize=13};small.normal.textColor=cream;
        label=new GUIStyle(small){fontSize=18};
        titleStyle=new GUIStyle(label){font=serif,fontSize=66};
        italic=new GUIStyle(label){font=serif,fontStyle=FontStyle.Italic,fontSize=23};
    }
    void Fill(Rect r,Color c){GUI.color=c;GUI.DrawTexture(r,white);GUI.color=Color.white;}
    void Text(float x,float y,float w,float h,string t,GUIStyle st){GUI.Label(new Rect(x,y,w,h),t,st);}
    bool Button(float x,float y,float w,string t){
        Rect r=new Rect(x,y,w,44); bool hover=r.Contains(Event.current.mousePosition);
        Fill(r,new Color(.7f,.69f,.57f,hover?.22f:.08f));Fill(new Rect(x,y+43,w,1),new Color(.7f,.69f,.57f,.5f));
        Text(x+17,y+10,w-25,30,t,label);return GUI.Button(r,"",GUIStyle.none);
    }
    void OnGUI(){Styles();GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,new Vector3(Screen.width/1440f,Screen.height/900f,1));
        if(phase==Phase.Title){
            Fill(new Rect(0,0,1440,900),new Color(.015f,.025f,.025f,.38f));
            Text(85,75,750,25,"N O C T U R N E   /   A   S T U D Y   I N   A T T E N T I O N",small);
            Text(80,200,850,95,"Unfinished Study",titleStyle);
            Text(86,305,650,55,"The room moves when you look away.",italic);
            Text(88,430,700,90,"Three studies before morning.\nHold them in the light. Remember. Lower your eyes. Draw.",label);
            if(Button(88,567,280,"ENTER THE STUDIO    →"))Begin();
            Text(88,650,700,100,"W A S D    move          MOUSE    look\nHOLD SPACE / CLICK    draw          RELEASE    look up\nESC    pause          Headlamp follows your gaze.",small);
            Text(88,835,900,30,"FIGURE DRAWING     /     AFTER HOURS                                      01 — 03",small);
        }else if(phase==Phase.Playing){
            Text(42,32,500,30,"U N F I N I S H E D   S T U D Y",small);
            for(int i=0;i<subjects.Length;i++){
                float y=73+i*28;Text(42,y,250,25,(subjects[i].progress>=1?"✓  ":"0"+(i+1)+"  ")+subjects[i].title,small);
                Fill(new Rect(230,y+9,100,2),new Color(.7f,.7f,.6f,.2f));Fill(new Rect(230,y+9,100*subjects[i].progress,2),cream);
            }
            if(!drawing){Fill(new Rect(718,448,4,4),new Color(.85f,.83f,.71f,.55f));
                int seen=GetObserved();if(seen>=0){
                    Text(745,435,440,30,subjects[seen].title,label);
                    Text(745,464,440,28,subjects[seen].progress>=1?"Study complete. It still follows.":observation<1.2f?"Observe the form…":"Remembered. Hold SPACE to draw.",small);
                    if(subjects[seen].progress<1)Fill(new Rect(745,494,Mathf.Clamp01(observation/1.2f)*160,2),cream);
                }
            }
            string hint=drawing?(memory>0?"Keep drawing. Listen to the wheels.":"The image fades. Release to look up."):selected<0?"Find a subject. Hold your light on it.":"Hold SPACE to draw from memory.";
            Text(480,846,800,30,hint,small);
        }else if(phase==Phase.Paused){
            Fill(new Rect(0,0,1440,900),new Color(.01f,.02f,.02f,.8f));Text(85,250,1000,100,"Hold your breath.",titleStyle);
            if(Button(90,440,290,"RETURN TO THE ROOM"))Begin();
            if(Button(90,505,290,"START AGAIN"))SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }else{
            float t=Time.time-endTime;
            if(phase==Phase.Lost)Fill(new Rect(0,0,1440,900),new Color(0,0,0,Mathf.Clamp01((t-.25f)/.6f)));
            else Fill(new Rect(0,0,1440,900),new Color(.04f,.05f,.04f,.26f));
            if(t>1.1f){
                Text(85,250,1150,100,phase==Phase.Won?"Nothing left to draw.":"An unfinished study.",titleStyle);
                Text(90,375,1100,60,phase==Phase.Won?"In the light, they were only bones.":"You heard the wheels stop.",italic);
                if(Button(90,520,300,"ENTER AGAIN    →"))SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                if(Button(90,580,300,"LEAVE THE STUDIO"))Application.Quit();
            }
        }
    }
}

