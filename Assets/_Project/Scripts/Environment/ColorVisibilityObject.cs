using UnityEngine;
namespace ToTheOtherSide
{
    [AddComponentMenu("To the Other Side/Color Visibility Object")]
    public class ColorVisibilityObject : MonoBehaviour
    {
        public PlayerColorController player;
        public PlayerColorState requiredColor = PlayerColorState.Green;
        public bool visibleWhenColorMatches = true;
        public bool visibleInEveryColor;
        [Tooltip("Optional visual changed by color when visibleInEveryColor is enabled.")]
        public SpriteRenderer variantRenderer;
        public Sprite normalSprite, blueSprite, greenSprite;
        public Color normalTint = Color.white, blueTint = new Color(.05f,.65f,1), greenTint = new Color(.1f,.85f,.32f);
        public Collider2D[] colliders;
        public Behaviour[] colorBoundInteractions;
        void Awake() { if (!player) player = FindObjectOfType<PlayerColorController>(); if (colliders == null || colliders.Length == 0) colliders = GetComponents<Collider2D>(); if (colorBoundInteractions == null) colorBoundInteractions = System.Array.Empty<Behaviour>(); Apply(); }
        void OnEnable() { if (player) player.Changed += OnColorChanged; Apply(); }
        void OnDisable() { if (player) player.Changed -= OnColorChanged; }
        void OnColorChanged(PlayerColorState _) { Apply(); }
        public void Apply()
        {
            bool colorMatches = player && player.state == requiredColor;
            bool matches = visibleInEveryColor || (player && (visibleWhenColorMatches ? colorMatches : !colorMatches));
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = matches;
                if (matches && visibleInEveryColor)
                {
                    Color tint = player && player.state == PlayerColorState.Blue ? blueTint : player && player.state == PlayerColorState.Green ? greenTint : normalTint;
                    if (r is SpriteRenderer sr) sr.color = tint;
                    else if (r.sharedMaterial) r.material.color = tint;
                }
            }
            foreach (var c in colliders) if (c) c.enabled = matches;
            foreach (var b in colorBoundInteractions) if (b) b.enabled = matches;
            if (visibleInEveryColor && variantRenderer)
            {
                Sprite s = player && player.state == PlayerColorState.Blue ? blueSprite : player && player.state == PlayerColorState.Green ? greenSprite : normalSprite;
                if (s) variantRenderer.sprite = s;
            }
        }
    }
}
