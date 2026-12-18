using UnityEngine;
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    [Header("Animation States")]
    public bool isGrounded;
    public bool isCharging;
    public bool isBouncing;
    [Header("Settings")]
    public float walkingThreshold = 0.1f;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        float horizontalSpeed = rb.linearVelocity.x;
        float verticalSpeed = rb.linearVelocity.y;
        bool isWalking = isGrounded && !isCharging && Mathf.Abs(horizontalSpeed) > walkingThreshold;
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsWalking", isWalking);
        animator.SetBool("IsCharging", isCharging);
        animator.SetBool("IsBouncing", isBouncing);
        animator.SetFloat("VerticalSpeed", verticalSpeed);
        // Face the movement direction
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