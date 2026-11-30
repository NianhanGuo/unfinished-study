using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StudySkeleton : MonoBehaviour {
    public Transform torso, skull, leftArm, rightArm;
    public AudioClip wheelClip; StudyGame game;AudioSource wheels;
    List<Vector3> path;int next;float repath, motion; public bool frozen;
    public void Init(StudyGame g){game=g;wheels=gameObject.AddComponent<AudioSource>();wheels.clip=wheelClip;wheels.loop=true;wheels.spatialBlend=1;wheels.minDistance=.6f;wheels.maxDistance=13;wheels.rolloffMode=AudioRolloffMode.Linear;wheels.volume=0;wheels.Play();}
    public void Silence(){if(wheels)wheels.volume=0;}
    void Update(){
        if(!game || game.phase!=StudyGame.Phase.Playing){Silence();return;}
        if(GetComponent<StudySubject>().index==1&&!game.hasDrawn){Silence();return;}
        Vector3 point=torso.position+Vector3.up*.25f;
        Vector3 contact=game.body.transform.position-transform.position;contact.y=0;
        if(contact.magnitude<.72f){game.Finish(false);return;}
        frozen=game.Illuminated(point);wheels.volume=frozen?0:.13f;
        if(frozen)return;
        if(!game.hasDrawn&&game.elapsed<15){Silence();return;}
        motion+=Time.deltaTime;
        Vector3 destination=game.body.transform.position;Vector3 d=destination-transform.position;d.y=0;
        float dist=d.magnitude;
        if(dist<.83f){game.Finish(false);return;}
        repath-=Time.deltaTime;
        if(repath<=0){path=StudyNavigation.Path(transform.position,destination);next=0;repath=.65f;}
        if(path!=null && next<path.Count){Vector3 step=path[next]-transform.position;step.y=0;
            if(step.magnitude<.15f)next++;
            else transform.position+=step.normalized*(.46f+Mathf.Min(game.elapsed/500,.12f))*Time.deltaTime;
        }
        if(d.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),Time.deltaTime*1.9f);
        float reach=Mathf.InverseLerp(7,1,dist);
        torso.localRotation=Quaternion.Euler(8+reach*22+Mathf.Sin(motion*.8f)*2,0,Mathf.Sin(motion*.55f)*3);
        leftArm.localRotation=Quaternion.Euler(-reach*66-12,0,-8);
        rightArm.localRotation=Quaternion.Euler(-reach*78-6,0,9);
        skull.localRotation=Quaternion.Euler(-reach*18,Mathf.Sin(motion*.33f)*9,7+Mathf.Sin(motion*.5f)*5);
    }
}

