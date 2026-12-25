using UnityEngine;

namespace ToTheOtherSide
{
    /// <summary>Wires the four named greybox blocks in an existing scene at Play time.</summary>
    public static class SceneBlockAutoSetup
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void ConfigureNamedBlocks()
        {
            var colorController = Object.FindObjectOfType<PlayerColorController>();
            if (!colorController) return;
            ConfigurePlayerInteraction();
            ConfigureColorBlock("Blue Box", PlayerColorState.Blue);
            ConfigureColorBlock("Green Box", PlayerColorState.Green);
            ConfigureDraggable("Box");
            ConfigureBreakable("Destroy Box");
        }

        static void ConfigurePlayerInteraction()
        {
            var player = Object.FindObjectOfType<PlayerController>();
            if (!player) return;
            var interaction = player.GetComponent<InteractionSystem>();
            if (!interaction) interaction = player.gameObject.AddComponent<InteractionSystem>();
            interaction.form = player.GetComponent<TransformationController>();
            interaction.hud = Object.FindObjectOfType<HUDController>();
        }

        static GameObject Find(string name)
        {
            var exact = GameObject.Find(name);
            if (exact) return exact;
            foreach (var candidate in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (!candidate.scene.IsValid() || !candidate.scene.isLoaded) continue;
                string candidateName = candidate.name.Trim();
                if (candidateName.Equals(name, System.StringComparison.OrdinalIgnoreCase) ||
                    candidateName.StartsWith(name + " (", System.StringComparison.OrdinalIgnoreCase))
                    return candidate;
            }
            return null;
        }
        static Collider2D EnsureCollider(GameObject target)
        {
            var collider = target.GetComponent<Collider2D>();
            if (!collider) collider = target.AddComponent<BoxCollider2D>();
            return collider;
        }
        static void ConfigureColorBlock(string objectName, PlayerColorState required)
        {
            var target = Find(objectName);
            if (!target) return;
            EnsureCollider(target);
            var visibility = target.GetComponent<ColorVisibilityObject>();
            if (!visibility) visibility = target.AddComponent<ColorVisibilityObject>();
            visibility.player = Object.FindObjectOfType<PlayerColorController>();
            visibility.requiredColor = required;
            visibility.visibleWhenColorMatches = false;
            visibility.visibleInEveryColor = false;
            visibility.colliders = target.GetComponents<Collider2D>();
            visibility.Apply();
        }
        static void ConfigureDraggable(string objectName)
        {
            var target = Find(objectName);
            if (!target) return;
            EnsureCollider(target);
            var draggable = target.GetComponent<DraggableBox2D>();
            if (!draggable) draggable = target.AddComponent<DraggableBox2D>();
            draggable.player = Object.FindObjectOfType<PlayerController>();
            draggable.hud = Object.FindObjectOfType<HUDController>();
        }
        static void ConfigureBreakable(string objectName)
        {
            var target = Find(objectName);
            if (!target) return;
            EnsureCollider(target);
            if (!target.GetComponent<BreakableObject>()) target.AddComponent<BreakableObject>();
        }
    }
}
