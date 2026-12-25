using UnityEngine;
namespace ToTheOtherSide { public class BirdGate:MonoBehaviour {public Collider2D gate;public TransformationController player;public PlayerColorController colors;void Update(){if(gate&&player)gate.enabled=player.form!=PlayerForm.Bird||!colors||colors.state!=PlayerColorState.Blue;}} }
