using UnityEngine;
namespace ToTheOtherSide { public class LevelExit:MonoBehaviour {public HUDController hud;void OnTriggerEnter2D(Collider2D c){if(c.GetComponent<PlayerController>()&&hud)hud.complete=true;}} }
