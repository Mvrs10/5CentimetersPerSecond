using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private PlayerController playerController;

    [Header("Settings")]
    [SerializeField, Min(0f)] private float walkingThreshold = 0.1f;
    [SerializeField, Min(0f)] private float jumpingVelocityThreshold = 0.01f;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponentInParent<Rigidbody2D>();
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Update()
    {
        if (rb == null || playerController == null)
            return;

        float horizontalSpeed = rb.linearVelocity.x;
        float verticalSpeed = rb.linearVelocity.y;

        bool isGrounded = playerController.IsGrounded;
        bool isCharging = playerController.IsCharging;
        bool isBouncing = playerController.IsBouncing;
        bool isJumping =
            !isGrounded &&
            verticalSpeed > jumpingVelocityThreshold;
        bool isWalking =
            isGrounded &&
            !isCharging &&
            Mathf.Abs(horizontalSpeed) > walkingThreshold;

        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsWalking", isWalking);
        animator.SetBool("IsCharging", isCharging);
        animator.SetBool("IsBouncing", isBouncing);
        animator.SetBool("IsJumping", isJumping);
        animator.SetFloat("FallTime", playerController.FallingTime);

        if (horizontalSpeed > walkingThreshold)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalSpeed < -walkingThreshold)
        {
            spriteRenderer.flipX = true;
        }
    }
}