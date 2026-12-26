using UnityEngine;
using UnityEngine.InputSystem;

namespace ToTheOtherSide
{
    [AddComponentMenu("To the Other Side/Push Pull Box 2D")]
    public class DraggableBox2D : MonoBehaviour
    {
        public PlayerController player;
        public HUDController hud;
        [Min(.1f)] public float interactionDistance = 2.4f;
        [Min(.1f)] public float playerBoxGap = .08f;
        Rigidbody2D body;
        Collider2D hitbox;
        Collider2D playerHitbox;
        bool holding;
        float sideFromPlayer;
        float lockedY;

        void Awake()
        {
            if (!player) player = FindObjectOfType<PlayerController>();
            if (!hud) hud = FindObjectOfType<HUDController>();
            body = GetComponent<Rigidbody2D>();
            if (!body) body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.useFullKinematicContacts = true;
            body.freezeRotation = true;
            hitbox = GetComponent<Collider2D>();
            if (!hitbox) hitbox = gameObject.AddComponent<BoxCollider2D>();
            if (player) playerHitbox = player.GetComponent<Collider2D>();
            lockedY = body.position.y;
        }

        void Update()
        {
            if (!player || !body) return;
            bool beside = IsBesidePlayer();
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.eKey.wasPressedThisFrame && !player.flying)
            {
                if (holding) holding = false;
                else if (beside) BeginHold();
            }
            if (holding && !beside && Mathf.Abs(player.transform.position.x - body.position.x) > interactionDistance * 1.8f)
                holding = false;
            if (hud) hud.SetDragPrompt(beside || holding, transform);
        }

        void FixedUpdate()
        {
            if (!holding || !player || !body) return;
            float playerHalfWidth = playerHitbox ? playerHitbox.bounds.extents.x : .3f;
            float boxHalfWidth = hitbox ? hitbox.bounds.extents.x : .5f;
            float targetX = player.transform.position.x + sideFromPlayer * (playerHalfWidth + boxHalfWidth + playerBoxGap);
            body.MovePosition(new Vector2(targetX, lockedY));
        }

        bool IsBesidePlayer()
        {
            Vector2 playerPos = player.transform.position;
            Vector2 boxPos = transform.position;
            float horizontal = Mathf.Abs(playerPos.x - boxPos.x);
            float vertical = Mathf.Abs(playerPos.y - boxPos.y);
            return horizontal <= interactionDistance && vertical <= 1.5f;
        }

        void BeginHold()
        {
            sideFromPlayer = player.transform.position.x < transform.position.x ? 1f : -1f;
            lockedY = body.position.y;
            holding = true;
        }

        void OnDisable()
        {
            holding = false;
            if (hud) hud.SetDragPrompt(false, transform);
        }
    }
}
