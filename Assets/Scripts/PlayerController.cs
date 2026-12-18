using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class PlayerController : MonoBehaviour
{
    [Header("Collision")]
    [SerializeField] private LayerMask terrainLayers;
    [SerializeField, Range(0.5f, 1f)] private float groundNormalThreshold = 0.7f;

    [Header("Ground movement")]
    [SerializeField, Min(0f)] private float walkSpeed = 1f;
    [SerializeField, Min(0f)] private float landingLockTime = 0.08f;

    [Header("Charged jump")]
    [SerializeField, Min(0.01f)] private float fullChargeTime = 0.8f;
    [SerializeField, Min(0f)] private float minimumJumpSpeed = 3f;
    [SerializeField, Min(0f)] private float maximumJumpSpeed = 8f;
    [SerializeField, Min(0f)] private float horizontalJumpSpeed = 4f;
    [SerializeField] private bool autoJumpAtFullCharge = true;

    [Header("Air physics")]
    [SerializeField, Min(0f)] private float gravityScale = 3f;
    [SerializeField, Min(1f)] private float maximumFallSpeed = 25f;
    [SerializeField, Range(0f, 1f)] private float wallBounceRetention = 0.8f;

    [Header("Zone Teleport Cheat Codes")]
    [SerializeField] private Vector2 zone1Position;
    [SerializeField] private Vector2 zone2Position;
    [SerializeField] private Vector2 zone3Position;
    [SerializeField] private Vector2 zone4Position;

    [SerializeField] private CameraController cameraController;

    private PlayerAnimationController playerAnimation;

    public bool IsGrounded { get; private set; }
    public bool IsCharging { get; private set; }
    public bool IsBouncing { get; private set; }
    public float FallingTime => fallingTime;
    public float Charge01 => Mathf.Clamp01(chargeTime / fullChargeTime);

    [SerializeField, Min(0f)] private float bounceAnimationTime = 0.15f;

    private Rigidbody2D body;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[32];
    private ContactFilter2D terrainFilter;
    private PhysicsMaterial2D runtimeMaterial;
    private PhysicsMaterial2D previousMaterial;
    private float moveInput;
    private float chargeTime;
    private float landingTimer;
    private float queuedCharge;
    private float queuedDirection;
    private bool jumpQueued;
    private bool jumpArmed;
    private bool suppressGroundOnce;
    private Vector2 incomingVelocity;
    private float lastWallBounceTime = float.NegativeInfinity;

    private IcePlatform currentIcePlatform;
    private MovingPlatform currentMovingPlatform;

    private const float FallSoundDelay = 0.3f;

    private float fallingTime;
    private bool landedOnGroundOrPlatform;
    private float bounceTimer;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.freezeRotation = true;
        body.gravityScale = gravityScale;
        body.linearDamping = 0f;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        previousMaterial = body.sharedMaterial;
        runtimeMaterial = new PhysicsMaterial2D("Player zero friction")
        {
            friction = 0f,
            bounciness = 0f
        };
        body.sharedMaterial = runtimeMaterial;
        terrainFilter = new ContactFilter2D();
        terrainFilter.SetLayerMask(terrainLayers);
        terrainFilter.useTriggers = false;

        if (terrainLayers.value == 0)
            Debug.LogWarning("Assign Terrain Layers on PlayerController.", this);

        if (cameraController == null)
            cameraController = FindFirstObjectByType<CameraController>();

        if (playerAnimation == null)
            playerAnimation = GetComponentInChildren<PlayerAnimationController>();
    }

    private void Update()
    {
        HandleZoneCheatCodes();

        ReadInput(out float direction, out bool pressed, out bool held, out bool released);
        moveInput = direction;
        if (Time.timeScale == 0f) return;

        if (!held) jumpArmed = true;

        if (!IsGrounded)
        {
            CancelCharge();
            return;
        }

        if (pressed && jumpArmed && landingTimer <= 0f && !jumpQueued)
        {
            IsCharging = true;
            chargeTime = 0f;
            jumpArmed = false;
        }

        if (!IsCharging) return;
        chargeTime = Mathf.Min(chargeTime + Time.deltaTime, fullChargeTime);
        if (released || (autoJumpAtFullCharge && chargeTime >= fullChargeTime))
        {
            queuedCharge = Charge01;
            queuedDirection = moveInput;
            jumpQueued = true;

            if (released)
                SoundManager.PlaySound(SoundType.JUMP);

            CancelCharge();
        }
    }

    private void FixedUpdate()
    {
        bounceTimer = Mathf.Max(0f, bounceTimer - Time.fixedDeltaTime);
        IsBouncing = bounceTimer > 0f;

        bool wasGrounded = IsGrounded;
        bool hasGroundContact = HasGroundContact();

        Vector2 velocity = body.linearVelocity;

        if (!hasGroundContact && velocity.y < 0f)
            fallingTime += Time.fixedDeltaTime;

        bool landed = hasGroundContact && !wasGrounded;

        IsGrounded = hasGroundContact;

        if (suppressGroundOnce)
        {
            IsGrounded = false;
            suppressGroundOnce = false;
            landed = false;
        }

        landingTimer = Mathf.Max(0f, landingTimer - Time.fixedDeltaTime);

        if (landed)
        {
            landingTimer = landingLockTime;

            if (landedOnGroundOrPlatform)
            {
                if (fallingTime >= FallSoundDelay)
                    SoundManager.PlaySound(SoundType.FALL);
                else
                    SoundManager.PlaySound(SoundType.LAND);
            }

            fallingTime = 0f;
        }
        else if (IsGrounded)
        {
            fallingTime = 0f;
        }

        if (jumpQueued)
        {
            jumpQueued = false;

            if (IsGrounded)
            {
                velocity = new Vector2(
                    queuedDirection * horizontalJumpSpeed,
                    Mathf.Lerp(minimumJumpSpeed, maximumJumpSpeed, queuedCharge));

                IsGrounded = false;
                suppressGroundOnce = true;
            }
        }
        else if (IsGrounded)
        {
            if (currentIcePlatform != null)
            {
                float targetSpeed = IsCharging || landingTimer > 0f
                    ? 0f
                    : moveInput * currentIcePlatform.maximumSpeed;

                bool changingDirection =
                    Mathf.Abs(moveInput) > 0f &&
                    Mathf.Sign(moveInput) != Mathf.Sign(velocity.x);

                float rate = targetSpeed == 0f || changingDirection
                    ? currentIcePlatform.deceleration
                    : currentIcePlatform.acceleration;

                velocity.x = Mathf.MoveTowards(
                    velocity.x,
                    targetSpeed,
                    rate * Time.fixedDeltaTime);
            }
            else
            {
                velocity.x = IsCharging || landingTimer > 0f
                    ? 0f
                    : moveInput * walkSpeed;
            }

            if (currentMovingPlatform != null)
            {
                velocity.x += currentMovingPlatform.CurrentVelocity.x;
                velocity.y = currentMovingPlatform.CurrentVelocity.y;
            }
        }

        velocity.y = Mathf.Max(velocity.y, -maximumFallSpeed);
        body.linearVelocity = velocity;
        incomingVelocity = velocity;
    }

    private bool HasGroundContact()
    {
        currentIcePlatform = null;
        currentMovingPlatform = null;
        landedOnGroundOrPlatform = false;

        int count = body.GetContacts(terrainFilter, contacts);
        bool grounded = false;

        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y < groundNormalThreshold)
                continue;

            grounded = true;
            landedOnGroundOrPlatform = true;

            Collider2D platform = contacts[i].collider;

            if (platform != null && platform.attachedRigidbody == body)
            {
                platform = contacts[i].otherCollider;
            }

            if (platform == null)
                continue;

            IcePlatform ice = platform.GetComponentInParent<IcePlatform>();
            if (ice != null)
            {
                currentIcePlatform = ice;
            }

            MovingPlatform movingPlatform = platform.GetComponentInParent<MovingPlatform>();
            if (movingPlatform != null)
            {
                currentMovingPlatform = movingPlatform;
            }
        }

        return grounded;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((terrainLayers.value & (1 << collision.gameObject.layer)) == 0)
            return;

        bool floorContact = false;
        bool ceilingContact = false;
        Vector2 wallNormal = Vector2.zero;
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 normal = collision.GetContact(i).normal;
            if (normal.y >= groundNormalThreshold) floorContact = true;
            else if (normal.y <= -groundNormalThreshold) ceilingContact = true;
            else if (Mathf.Abs(normal.x) > 0.9f) wallNormal = normal;
        }

        Vector2 velocity = body.linearVelocity;
        if (ceilingContact && incomingVelocity.y > 0f)
            velocity.y = 0f;

        if (!floorContact && !IsGrounded && wallNormal != Vector2.zero &&
            incomingVelocity.x * wallNormal.x < -0.01f &&
            Time.fixedTime > lastWallBounceTime)
        {
            velocity.x = -incomingVelocity.x * wallBounceRetention;
            lastWallBounceTime = Time.fixedTime;

            bounceTimer = bounceAnimationTime;
            IsBouncing = true;

            SoundManager.PlaySound(SoundType.BOUNCE);
        }
        body.linearVelocity = velocity;
    }

    private static void ReadInput(out float direction, out bool pressed,
        out bool held, out bool released)
    {
        direction = 0f;
        pressed = held = released = false;
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;
        bool left = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
        bool right = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
        direction = (right ? 1f : 0f) - (left ? 1f : 0f);
        pressed = keyboard.spaceKey.wasPressedThisFrame;
        held = keyboard.spaceKey.isPressed;
        released = keyboard.spaceKey.wasReleasedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        direction = ((Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ? 1f : 0f)
                  - ((Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? 1f : 0f);
        pressed = Input.GetKeyDown(KeyCode.Space);
        held = Input.GetKey(KeyCode.Space);
        released = Input.GetKeyUp(KeyCode.Space);
#endif
    }

    private void CancelCharge()
    {
        IsCharging = false;
        chargeTime = 0f;
    }

    private void OnDisable()
    {
        CancelCharge();
        jumpQueued = false;
        jumpArmed = false;
        moveInput = 0f;
        IsGrounded = false;
        IsBouncing = false;
        bounceTimer = 0f;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (focused) return;
        CancelCharge();
        jumpQueued = false;
        jumpArmed = false;
        moveInput = 0f;
    }

    private void OnDestroy()
    {
        if (body != null && body.sharedMaterial == runtimeMaterial)
            body.sharedMaterial = previousMaterial;
        if (runtimeMaterial != null) Destroy(runtimeMaterial);
    }

    private void HandleZoneCheatCodes()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null) return;

        if (keyboard.digit1Key.wasPressedThisFrame || keyboard.numpad1Key.wasPressedThisFrame)
            TeleportToZone(1);

        else if (keyboard.digit2Key.wasPressedThisFrame || keyboard.numpad2Key.wasPressedThisFrame)
            TeleportToZone(2);

        else if (keyboard.digit3Key.wasPressedThisFrame || keyboard.numpad3Key.wasPressedThisFrame)
            TeleportToZone(3);

        else if (keyboard.digit4Key.wasPressedThisFrame || keyboard.numpad4Key.wasPressedThisFrame)
            TeleportToZone(4);

#elif ENABLE_LEGACY_INPUT_MANAGER
    if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        TeleportToZone(1);

    else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        TeleportToZone(2);

    else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        TeleportToZone(3);

    else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
        TeleportToZone(4);
#endif
    }

    private void TeleportToZone(int zone)
    {
        Vector2 targetPosition = zone switch
        {
            1 => zone1Position,
            2 => zone2Position,
            3 => zone3Position,
            4 => zone4Position,
            _ => body.position
        };

        CancelCharge();

        jumpQueued = false;
        jumpArmed = false;
        moveInput = 0f;

        body.linearVelocity = Vector2.zero;
        incomingVelocity = Vector2.zero;

        IsGrounded = false;
        currentIcePlatform = null;
        landingTimer = 0f;
        suppressGroundOnce = false;

        body.position = targetPosition;

        Physics2D.SyncTransforms();

        if (cameraController != null)
            cameraController.SwitchToZone(zone);

        Debug.Log($"Cheat Code Activated: Teleported to Zone {zone}!");
    }
}
