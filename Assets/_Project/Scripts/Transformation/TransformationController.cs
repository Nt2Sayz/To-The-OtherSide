using UnityEngine;using UnityEngine.InputSystem;
namespace ToTheOtherSide
{
    public class TransformationController : MonoBehaviour
    {
        public PlayerColorController colors;
        public PlayerController movement;
        public CharacterVisualController visual;
        public HUDController hud;
        public float birdDuration = 5, birdCooldown = 8, wolfDuration = 5, wolfCooldown = 8;
        float activeLeft, birdReady, wolfReady;
        public PlayerForm form = PlayerForm.LostBoy;
        public bool CanWolf => form == PlayerForm.Werewolf;

        void OnEnable()
        {
            if (colors) colors.Changed += OnPlayerColorChanged;
        }
        void OnDisable()
        {
            if (colors) colors.Changed -= OnPlayerColorChanged;
        }
        void OnPlayerColorChanged(PlayerColorState _)
        {
            if (form != PlayerForm.LostBoy) EndForm();
        }
        void Update()
        {
            if (birdReady > 0) birdReady -= Time.deltaTime;
            if (wolfReady > 0) wolfReady -= Time.deltaTime;
            if (activeLeft > 0 && (activeLeft -= Time.deltaTime) <= 0) EndForm();
            if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) TransformNow();
            if (hud)
            {
                hud.SetSkill(birdReady, wolfReady, birdCooldown, wolfCooldown, birdDuration, wolfDuration, activeLeft, form);
                hud.SetBirdGlidePrompt(form == PlayerForm.Bird && movement && movement.CanToggleGlide, transform);
            }
        }
        public void TransformNow()
        {
            if (form != PlayerForm.LostBoy || !colors || !movement) return;
            if (colors.state == PlayerColorState.Blue && birdReady <= 0) Begin(PlayerForm.Bird, birdDuration);
            else if (colors.state == PlayerColorState.Green && wolfReady <= 0) Begin(PlayerForm.Werewolf, wolfDuration);
        }
        void Begin(PlayerForm next, float duration)
        {
            form = next;
            activeLeft = duration;
            if (visual) visual.Show(next);
            movement.SetFlight(next == PlayerForm.Bird);
            if (hud) hud.Refresh();
        }
        public void EndForm()
        {
            if (form == PlayerForm.LostBoy) return;
            if (form == PlayerForm.Bird) birdReady = birdCooldown;
            if (form == PlayerForm.Werewolf) wolfReady = wolfCooldown;
            form = PlayerForm.LostBoy;
            activeLeft = 0;
            if (movement) movement.SetFlight(false);
            if (visual) visual.Show(form);
            if (hud) hud.Refresh();
        }
        public void ResetAll()
        {
            form = PlayerForm.LostBoy;
            activeLeft = birdReady = wolfReady = 0;
            if (movement) movement.SetFlight(false);
            if (visual) visual.Show(form);
        }
    }
}
