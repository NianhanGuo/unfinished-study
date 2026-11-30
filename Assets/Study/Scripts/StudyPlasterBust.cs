using UnityEngine;
// Swap only the decorative sculpture. Observation anchors and table collision stay independent.
public sealed class StudyPlasterBust:MonoBehaviour {
 public Transform Portrait {get;private set;}
 public void Build(StudyGame game){
  var anchor=game.subjects[2].transform.Find("Plaster bust");var asset=Resources.Load<GameObject>("PlasterBust/Portrait");
  if(!anchor||!asset){Debug.LogError("Classical plaster cast asset is missing");return;}
  foreach(Transform child in anchor)child.gameObject.SetActive(false);
  var o=Instantiate(asset,anchor,false);Portrait=o.transform;Portrait.localPosition=new Vector3(0,-.005f,0);Portrait.localRotation=Quaternion.Euler(0,180,0);
 }
}
