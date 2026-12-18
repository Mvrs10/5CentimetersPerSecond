using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class WindZone2 : MonoBehaviour
{
    [Header("Wind Settings")]
    [SerializeField] private float windStrength = 5f;

    private BoxCollider2D windCollider;
    
    private void Awake()
    {
        windCollider = GetComponent<BoxCollider2D>();
        windCollider.isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        Rigidbody2D rb = other.attachedRigidbody;

        if (rb == null) return;

        PlayerController player = rb.GetComponent<PlayerController>();

        if (player == null) return;

        if (player.IsGrounded) return;

        rb.AddForce(Vector2.right * windStrength, ForceMode2D.Force);
    }
}
