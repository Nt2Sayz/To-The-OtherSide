using UnityEngine;
namespace ToTheOtherSide{public class CameraFollow:MonoBehaviour{public Transform target;public float smooth=5;void LateUpdate(){if(target){Vector3 p=transform.position;p.x=Mathf.Lerp(p.x,target.position.x,smooth*Time.deltaTime);transform.position=p;}}}}
