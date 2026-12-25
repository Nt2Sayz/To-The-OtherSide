using UnityEngine;
namespace ToTheOtherSide
{
    public class BackgroundColorController : MonoBehaviour
    {
        public Camera target;
        public Color normal = new(.055f, .055f, .07f);
        public Color blue = new(.015f, .12f, .22f);
        public Color green = new(.015f, .16f, .09f);
        public float transition = .4f;
        Color from, to;
        float t = 1f;

        void Awake() { if (!target) target = Camera.main; }
        Color ColorFor(PlayerColorState state) => state == PlayerColorState.Blue ? blue : state == PlayerColorState.Green ? green : normal;
        public void SetImmediate(PlayerColorState state)
        {
            if (!target) target = Camera.main;
            if (!target) return;
            from = to = ColorFor(state);
            target.backgroundColor = to;
            t = 1f;
        }
        public void Set(PlayerColorState state)
        {
            if (!target) target = Camera.main;
            if (!target) return;
            from = target.backgroundColor;
            to = ColorFor(state);
            t = 0f;
        }
        void Update()
        {
            if (!target || t >= 1f) return;
            t = Mathf.Min(1f, t + Time.deltaTime / Mathf.Max(.01f, transition));
            target.backgroundColor = Color.Lerp(from, to, t);
        }
    }
}
