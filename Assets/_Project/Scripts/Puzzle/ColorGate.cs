using UnityEngine;
namespace ToTheOtherSide { public class ColorGate:MonoBehaviour {public PlayerColorState required=PlayerColorState.Blue;public PlayerColorController player;public Collider2D gate;public SpriteRenderer visual;void Update(){bool ok=player&&player.state==required;if(gate)gate.enabled=!ok;if(visual)visual.color=ok?Color.green:Color.red;}} }
