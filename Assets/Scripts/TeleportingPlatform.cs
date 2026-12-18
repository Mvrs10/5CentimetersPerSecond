using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TeleportingPlatform : MonoBehaviour
{
    [Header("Teleport Settings")]
    [SerializeField] private TeleportingPlatform pairedPlatform;
    [SerializeField] private float teleportCooldown = 1f;
    [SerializeField] private float landingOffset = 0.05f;

    private BoxCollider2D platformCollider;

    private void Awake()
    {
        platformCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player == null || pairedPlatform == null) return;

        bool landedOnTop = false;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.7f)
            {
                landedOnTop = true;
                break;
            }
        }

        if (!landedOnTop) return;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        TeleportPlayer(rb);
    }

    private void TeleportPlayer(Rigidbody2D rb)
    {
        TeleportCooldown cooldown = rb.GetComponent<TeleportCooldown>();

        if (cooldown == null)
        {
            cooldown = rb.gameObject.AddComponent<TeleportCooldown>();
        }

        if (!cooldown.CanTeleport()) return;

        cooldown.StartCooldown(teleportCooldown);

        BoxCollider2D targetCollider = pairedPlatform.platformCollider;

        Collider2D playerCollider = rb.GetComponent<Collider2D>();

        float targetX = targetCollider.bounds.center.x;
        float platformTop = targetCollider.bounds.max.y;

        float targetY = platformTop + playerCollider.bounds.extents.y + landingOffset;

        rb.position = new Vector2(targetX, targetY);
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
}
