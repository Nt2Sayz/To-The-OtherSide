using UnityEngine;
namespace ToTheOtherSide { public class Checkpoint:MonoBehaviour {public CheckpointManager manager;bool active;void OnTriggerEnter2D(Collider2D c){if(active)return;if(c.GetComponent<PlayerController>()){active=true;if(manager)manager.Set(transform);var r=GetComponent<SpriteRenderer>();if(r)r.color=Color.yellow;}}} }
