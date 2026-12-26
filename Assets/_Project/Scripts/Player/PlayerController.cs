using UnityEngine;
using UnityEngine.InputSystem;

namespace ToTheOtherSide
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float jumpForce = 10f;
        public float dashSpeed = 15f;
        public float dashDuration = .2f;
        public float dashCooldown = 1f;
        [Header("Ground Check")]
        public Transform groundCheck;
        public LayerMask groundMask = ~0;
        public float groundRadius = .13f;
        [Header("Bird")]
        [Min(1)] public int birdJumpsPerFlight = 2;
        public float birdJumpForce = 8f;
        public float birdNormalGravity = 3f;
        public float birdRiseGravity = 1.5f;
        public float birdGlideGravity = .28f;
        public float birdMaxFallSpeed = 1.8f;

        [HideInInspector] public bool flying;
        public Rigidbody2D body;
        float dashLeft, dashWait;
        int facing = 1, birdJumpsRemaining;
        bool birdWasAirborne, glideUsedThisFlight;
        public bool Gliding { get; private set; }
        public bool CanToggleGlide => flying && !Grounded() && (!glideUsedThisFlight || Gliding);

        void Awake() { body = GetComponent<Rigidbody2D>(); }

        void Update()
        {
            if (Time.timeScale == 0) return;
            var keyboard = Keyboard.current;
            if (keyboard == null || !body) return;

            float x = (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
                    - (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
            if (x != 0) facing = x > 0 ? 1 : -1;
            bool grounded = Grounded();

            if (dashWait > 0) dashWait -= Time.deltaTime;
            if (keyboard.leftShiftKey.wasPressedThisFrame && dashWait <= 0)
            { dashLeft = dashDuration; dashWait = dashCooldown; }

            if (flying)
            {
                if (grounded && birdWasAirborne)
                {
                    birdJumpsRemaining = birdJumpsPerFlight;
                    birdWasAirborne = false;
                    glideUsedThisFlight = false;
                    Gliding = false;
                }
                else if (!grounded) birdWasAirborne = true;
                if (!grounded && keyboard.eKey.wasPressedThisFrame)
                {
                    if (Gliding) Gliding = false;
                    else if (!glideUsedThisFlight) { Gliding = true; glideUsedThisFlight = true; }
                }
            }

            if (dashLeft > 0)
            {
                dashLeft -= Time.deltaTime;
                body.linearVelocity = new Vector2(facing * dashSpeed, body.linearVelocity.y);
            }
            else
            {
                body.linearVelocity = new Vector2(x * moveSpeed, body.linearVelocity.y);
                if (flying)
                {
                    body.gravityScale = Gliding ? birdGlideGravity : (body.linearVelocity.y > 0 ? birdRiseGravity : birdNormalGravity);
                    if (keyboard.spaceKey.wasPressedThisFrame && birdJumpsRemaining > 0)
                    {
                        body.linearVelocity = new Vector2(body.linearVelocity.x, birdJumpForce);
                        birdJumpsRemaining--;
                    }
                    if (Gliding && body.linearVelocity.y < -birdMaxFallSpeed)
                        body.linearVelocity = new Vector2(body.linearVelocity.x, -birdMaxFallSpeed);
                }
                else
                {
                    body.gravityScale = 3f;
                    if (grounded && keyboard.spaceKey.wasPressedThisFrame)
                        body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
                }
            }
        }

        public bool Grounded()
        {
            if (!groundCheck) return false;
            foreach (var hit in Physics2D.OverlapCircleAll(groundCheck.position, groundRadius, groundMask))
                if (hit && hit.attachedRigidbody != body) return true;
            return false;
        }

        public void SetFlight(bool value)
        {
            if (flying == value) return;
            flying = value;
            birdJumpsRemaining = value ? birdJumpsPerFlight : 0;
            birdWasAirborne = value && !Grounded();
            glideUsedThisFlight = false;
            Gliding = false;
            if (body) body.gravityScale = value ? birdNormalGravity : 3f;
        }
        public int Facing => facing;
        public int BirdJumpsRemaining => birdJumpsRemaining;
    }
}
