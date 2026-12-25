using UnityEngine;
namespace ToTheOtherSide { public class FallRespawn:MonoBehaviour {public CheckpointManager manager;void OnTriggerEnter2D(Collider2D c){if(c.GetComponent<PlayerController>()&&manager)manager.Respawn();}} }
