using UnityEngine;
namespace ToTheOtherSide
{
    public class HUDController : MonoBehaviour
    {
        public PlayerColorController colors;
        public TransformationController transformSystem;
        public Transform wheelAnchor;
        public float wheelSize = 260f;
        public float wheelOpenDuration = .18f;
        public float wheelCloseDuration = .13f;
        public float selectionTransitionDuration = .34f;
        public float selectionHighlightDuration = .14f;
        public float selectionExpand = .2f;
        public float selectedBrightness = 1.2f;
        public float unselectedBrightness = .48f;
        public float selectedSeparation = 17f;
        [HideInInspector] public bool wheelVisible, complete, hasSelection;
        [HideInInspector] public PlayerColorState selection;
        float birdCooldown, wolfCooldown, birdCooldownTotal = 8f, wolfCooldownTotal = 8f, birdTransformDuration = 5f, wolfTransformDuration = 5f, transformDuration, wheelProgress;
        PlayerForm form;
        Texture2D blueSector, greenSector, blueHalfDisc, greenHalfDisc, barBackground, promptDisc;
        float blueHighlight, greenHighlight, transitionProgress = 1f;
        bool transitionActive;
        bool interactionAvailable, dragAvailable, birdGlideAvailable;
        Transform dragAnchor;
        Vector2 transitionCenter;
        PlayerColorState transitionColor;

        void Awake()
        {
            blueSector = MakeRingHalf(new Color(.03f, .55f, 1f, .94f), true);
            greenSector = MakeRingHalf(new Color(.04f, .82f, .35f, .94f), false);
            blueHalfDisc = MakeHalfDisc(new Color(.03f, .55f, 1f, 1f), true);
            greenHalfDisc = MakeHalfDisc(new Color(.04f, .82f, .35f, 1f), false);
            barBackground = MakeSolid(new Color(.025f, .035f, .05f, .9f));
            promptDisc = MakeDisc(new Color(.045f, .055f, .075f, .96f));
        }
        void Update()
        {
            float duration = wheelVisible ? wheelOpenDuration : wheelCloseDuration;
            wheelProgress = Mathf.MoveTowards(wheelProgress, wheelVisible ? 1f : 0f, Time.unscaledDeltaTime / Mathf.Max(.01f, duration));
            float selectStep = Time.unscaledDeltaTime / Mathf.Max(.01f, selectionHighlightDuration);
            blueHighlight = Mathf.MoveTowards(blueHighlight, wheelVisible && hasSelection && selection == PlayerColorState.Blue ? 1f : 0f, selectStep);
            greenHighlight = Mathf.MoveTowards(greenHighlight, wheelVisible && hasSelection && selection == PlayerColorState.Green ? 1f : 0f, selectStep);
            if (!wheelVisible && wheelProgress <= 0f) hasSelection = false;
            if (transitionActive)
            {
                transitionProgress = Mathf.Min(1f, transitionProgress + Time.unscaledDeltaTime / Mathf.Max(.05f, selectionTransitionDuration));
                if (transitionProgress >= 1f) transitionActive = false;
            }
        }
        public void Refresh() { }
        public void SetSkill(float bird, float wolf, float birdTotal, float wolfTotal, float birdDuration, float wolfDuration, float duration, PlayerForm currentForm)
        { birdCooldown = bird; wolfCooldown = wolf; birdCooldownTotal = birdTotal; wolfCooldownTotal = wolfTotal; birdTransformDuration = birdDuration; wolfTransformDuration = wolfDuration; transformDuration = duration; form = currentForm; }
        public void SetInteractionPrompt(bool available, Transform player)
        { interactionAvailable = available; if (player) wheelAnchor = player; }
        public void SetDragPrompt(bool available, Transform target)
        { dragAvailable = available; dragAnchor = target; }
        public void SetBirdGlidePrompt(bool available, Transform player)
        { birdGlideAvailable = available; if (player) wheelAnchor = player; }
        public void PlaySelectionTransition(PlayerColorState state)
        {
            transitionColor = state;
            transitionProgress = 0f;
            transitionActive = true;
            transitionCenter = GetWheelCenter();
        }

        void OnGUI()
        {
            float birdFill = form == PlayerForm.Bird ? (birdTransformDuration <= 0 ? 0 : transformDuration / birdTransformDuration) : (birdCooldownTotal <= 0 ? 1 : 1 - Mathf.Clamp01(birdCooldown / birdCooldownTotal));
            float wolfFill = form == PlayerForm.Werewolf ? (wolfTransformDuration <= 0 ? 0 : transformDuration / wolfTransformDuration) : (wolfCooldownTotal <= 0 ? 1 : 1 - Mathf.Clamp01(wolfCooldown / wolfCooldownTotal));
            DrawCooldownBar(new Rect(18, Screen.height - 43, 176, 12), birdFill, new Color(.04f, .68f, 1f));
            DrawCooldownBar(new Rect(18, Screen.height - 24, 176, 12), wolfFill, new Color(.08f, .86f, .34f));
            if (interactionAvailable) DrawInteractionButton();
            if (dragAvailable) DrawDragButton();
            if (birdGlideAvailable) DrawBirdGlideButton();
            if (wheelProgress > 0.001f) DrawColorWheel();
            if (transitionActive) DrawSelectionTransition();
            if (complete)
            {
                GUI.Box(new Rect(Screen.width / 2 - 180, Screen.height / 2 - 80, 360, 160), "YOU REACHED THE OTHER SIDE");
                if (GUI.Button(new Rect(Screen.width / 2 - 70, Screen.height / 2 + 20, 140, 32), "Continue exploring")) complete = false;
            }
        }

        void DrawCooldownBar(Rect rect, float amount, Color fillColor)
        {
            GUI.color = Color.white;
            GUI.DrawTexture(rect, barBackground, ScaleMode.StretchToFill, true);
            amount = Mathf.Clamp01(amount);
            if (amount > 0f)
            {
                GUI.color = fillColor;
                GUI.DrawTexture(new Rect(rect.x + 2, rect.y + 2, Mathf.Max(0, (rect.width - 4) * amount), rect.height - 4), Texture2D.whiteTexture);
            }
            GUI.color = new Color(fillColor.r, fillColor.g, fillColor.b, .6f);
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 1), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - 1, rect.width, 1), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.x, rect.y, 1, rect.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(rect.xMax - 1, rect.y, 1, rect.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        void DrawInteractionButton()
        {
            if (!wheelAnchor || !Camera.main) return;
            Vector3 world = wheelAnchor.position + Vector3.up * 1.2f;
            Vector3 p = Camera.main.WorldToScreenPoint(world);
            if (p.z <= 0) return;
            Rect button = new Rect(p.x - 15, Screen.height - p.y - 15, 30, 30);
            GUI.DrawTexture(button, promptDisc, ScaleMode.StretchToFill, true);
            GUIStyle keyStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 17, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            GUI.Label(button, "E", keyStyle);
        }

        void DrawDragButton()
        {
            if (!dragAnchor || !Camera.main) return;
            Vector3 p = Camera.main.WorldToScreenPoint(dragAnchor.position + Vector3.up * .9f);
            if (p.z <= 0) return;
            Rect button = new Rect(p.x - 15, Screen.height - p.y - 15, 30, 30);
            GUI.DrawTexture(button, promptDisc, ScaleMode.StretchToFill, true);
            GUIStyle dragStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = new Color(.9f,.95f,1f) } };
            GUI.Label(button, "E", dragStyle);
        }

        void DrawBirdGlideButton()
        {
            if (!wheelAnchor || !Camera.main) return;
            Vector3 p = Camera.main.WorldToScreenPoint(wheelAnchor.position + Vector3.up * 1.65f);
            if (p.z <= 0) return;
            Rect button = new Rect(p.x - 15, Screen.height - p.y - 15, 30, 30);
            GUI.DrawTexture(button, promptDisc, ScaleMode.StretchToFill, true);
            GUIStyle keyStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 17, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
            GUI.Label(button, "E", keyStyle);
        }

        void DrawColorWheel()
        {
            Vector2 center = GetWheelCenter();
            float eased = wheelProgress * wheelProgress * (3f - 2f * wheelProgress);
            float diameter = wheelSize * eased;
            float radius = diameter * .5f;
            DrawSector(blueSector, center, radius, -1, blueHighlight, hasSelection);
            DrawSector(greenSector, center, radius, 1, greenHighlight, hasSelection);
        }

        Vector2 GetWheelCenter()
        {
            Vector2 center = new Vector2(Screen.width * .5f, Screen.height * .5f);
            if (wheelAnchor && Camera.main)
            {
                Vector3 p = Camera.main.WorldToScreenPoint(wheelAnchor.position);
                if (p.z > 0) center = new Vector2(p.x, Screen.height - p.y);
            }
            return center;
        }

        void DrawSector(Texture2D texture, Vector2 center, float radius, int side, float highlight, bool anySelected)
        {
            float scale = 1f + selectionExpand * highlight;
            float separation = selectedSeparation * highlight;
            Vector2 offset = new Vector2(side * separation, 0);
            float brightness = Mathf.Lerp(anySelected ? unselectedBrightness : 1f, selectedBrightness, highlight);
            GUI.color = new Color(brightness, brightness, brightness, 1f);
            float size = radius * 2 * scale;
            GUI.DrawTexture(new Rect(center.x - radius * scale + offset.x, center.y - radius * scale, size, size), texture, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
        }

        void DrawSelectionTransition()
        {
            float t = Mathf.Clamp01(transitionProgress);
            float eased = t * t * (3f - 2f * t);
            float startRadius = wheelSize * .5f;
            float endRadius = Mathf.Sqrt(Screen.width * Screen.width + Screen.height * Screen.height) * .78f;
            float radius = Mathf.Lerp(startRadius, endRadius, eased);
            float alpha = 1f - Mathf.SmoothStep(.55f, 1f, t);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            Texture2D half = transitionColor == PlayerColorState.Blue ? blueHalfDisc : greenHalfDisc;
            GUI.DrawTexture(new Rect(transitionCenter.x - radius, transitionCenter.y - radius, radius * 2f, radius * 2f), half, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
        }

        static Texture2D MakeRingHalf(Color color, bool left)
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = left ? "Color Wheel Blue Half" : "Color Wheel Green Half", hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float nx = (x + .5f - size * .5f) / (size * .5f), ny = (y + .5f - size * .5f) / (size * .5f);
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                bool half = left ? nx < -.025f : nx > .025f;
                if (half && r >= .79f && r <= .98f) pixels[y * size + x] = color;
            }
            texture.SetPixels(pixels); texture.Apply(); return texture;
        }
        static Texture2D MakeHalfDisc(Color color, bool left)
        {
            const int size = 128;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = left ? "Blue Selection Wipe" : "Green Selection Wipe", hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float dx = (x + .5f - size * .5f) / (size * .5f), dy = (y + .5f - size * .5f) / (size * .5f);
                float r = Mathf.Sqrt(dx * dx + dy * dy); bool half = left ? dx < 0 : dx > 0;
                if (half && r < 1.02f) { Color c = color; c.a *= 1f - Mathf.SmoothStep(.94f, 1.02f, r); pixels[y * size + x] = c; }
            }
            texture.SetPixels(pixels); texture.Apply(); return texture;
        }
        static Texture2D MakeSolid(Color color)
        { var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; texture.SetPixel(0, 0, color); texture.Apply(); return texture; }
        static Texture2D MakeDisc(Color color)
        {
            const int size = 64; var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Bilinear };
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) { float dx = (x + .5f - size * .5f) / (size * .5f), dy = (y + .5f - size * .5f) / (size * .5f); if (dx * dx + dy * dy <= 1) pixels[y * size + x] = color; }
            texture.SetPixels(pixels); texture.Apply(); return texture;
        }
        void OnDestroy() { if (blueSector) Destroy(blueSector); if (greenSector) Destroy(greenSector); if (blueHalfDisc) Destroy(blueHalfDisc); if (greenHalfDisc) Destroy(greenHalfDisc); if (barBackground) Destroy(barBackground); if (promptDisc) Destroy(promptDisc); }
    }
}
