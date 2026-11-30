using UnityEngine;

// Explicitly composed by each controller only during play; never accumulates
// offsets onto yesterday's camera pose or takes control of cutscenes/menus.
public sealed class StudyCameraMotion {
 float breath,step,blend,effort,height;bool initialized;
 Vector3 offset,angles;
 public Vector3 Offset=>offset;
 public Vector3 Angles=>angles;
 public void Reset(float eyeHeight){height=eyeHeight;breath=step=blend=effort=0;offset=angles=Vector3.zero;initialized=true;}
 public void Tick(Camera eye,float eyeHeight,Quaternion look,Vector3 localVelocity,bool grounded,bool sprint,bool crouch,float steadiness,float dt){
  if(!initialized)Reset(eyeHeight);
  if(dt<=0)return;
  dt=Mathf.Min(dt,.1f);
  localVelocity.y=0;float speed=localVelocity.magnitude;
  if(speed>12){speed=0;localVelocity=Vector3.zero;} // Ignore teleports.
  float moving=grounded?Mathf.InverseLerp(.04f,.65f,speed):0;
  float ease=1-Mathf.Exp(-10*dt);
  blend=Mathf.Lerp(blend,moving,ease);
  effort=Mathf.MoveTowards(effort,sprint&&moving>.1f?1:0,dt*(sprint?1.4f:.22f));
  breath=(breath+dt*Mathf.Lerp(1.45f,2.8f,effort))%(Mathf.PI*2);
  float stride=crouch?1.05f:sprint?1.9f:1.5f;
  if(grounded)step=(step+speed*dt/stride*Mathf.PI)%(Mathf.PI*2);
  float strength=Mathf.Lerp(1,.22f,Mathf.Clamp01(steadiness));
  float bob=(crouch?.012f:sprint?.052f:.027f)*blend*strength;
  float breathing=(crouch?.0035f:.006f)*(1+effort*.65f)*strength;
  float side=Mathf.Sin(step),vertical=-Mathf.Cos(step*2);
  var target=new Vector3(side*bob*.55f+Mathf.Sin(breath*.5f)*breathing*.25f,
   vertical*bob+Mathf.Sin(breath)*breathing,-Mathf.Sin(step*2)*bob*.18f);
  var tilt=new Vector3(Mathf.Sin(step*2)*bob*8+Mathf.Sin(breath)*.12f*strength,0,
   -side*bob*17-Mathf.Clamp(localVelocity.x/3.4f,-1,1)*.35f*blend*strength);
  offset=Vector3.Lerp(offset,target,ease);angles=Vector3.Lerp(angles,tilt,ease);
  height=Mathf.Lerp(height,eyeHeight,1-Mathf.Exp(-14*dt));
  eye.transform.localPosition=Vector3.up*height+offset;
  eye.transform.localRotation=look*Quaternion.Euler(angles);
 }
}
