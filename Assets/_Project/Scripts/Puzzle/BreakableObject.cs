using UnityEngine;
namespace ToTheOtherSide { public class BreakableObject:MonoBehaviour {public bool broken;public void Break(){broken=true;gameObject.SetActive(false);}} }
