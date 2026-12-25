using UnityEngine;
namespace ToTheOtherSide { public class GuidingStar:MonoBehaviour{public Transform[] points;public float speed=2;int i;void Update(){if(points==null||points.Length==0)return;transform.position=Vector3.MoveTowards(transform.position,points[i].position,speed*Time.deltaTime);if(Vector3.Distance(transform.position,points[i].position)<.1f)i=(i+1)%points.Length;}} }
