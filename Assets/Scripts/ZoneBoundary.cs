using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider2D))]
public sealed class ZoneBoundary : MonoBehaviour
{
    [Header("Zones separated by this collider")]
    [SerializeField, Range(1, 3)] private int lowerZone = 1;
    [SerializeField, Range(2, 4)] private int upperZone = 2;

    [Header("References")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Transform playerTransform;

    private Collider2D boundaryCollider;

    private void Awake()
    {
        boundaryCollider = GetComponent<Collider2D>();
        boundaryCollider.isTrigger = true;

        if (cameraController == null)
            cameraController = FindAnyObjectByType<CameraController>();

        if (upperZone <= lowerZone)
            Debug.LogWarning(
                $"ZoneBoundary on '{name}': upperZone ({upperZone}) should be greater than lowerZone ({lowerZone}).",
                this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleBoundaryContact(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        HandleBoundaryContact(other);
    }

    private void HandleBoundaryContact(Collider2D other)
    {
        if (cameraController == null)
            return;

        Transform target = other.attachedRigidbody != null
            ? other.attachedRigidbody.transform
            : other.transform;

        if (playerTransform != null &&
            target != playerTransform &&
            other.transform != playerTransform)
        {
            return;
        }

        Rigidbody2D body = other.attachedRigidbody;

        if (body != null && Mathf.Abs(body.linearVelocity.y) > 0.01f)
        {
            bool movingUp = body.linearVelocity.y > 0f;
            cameraController.HandleBoundaryCrossed(lowerZone, upperZone, movingUp);
            return;
        }

        // If the player is momentarily stationary, use their position
        // relative to the boundary as a fallback.
        float boundaryY = boundaryCollider.bounds.center.y;
        bool positionedBelowBoundary = target.position.y <= boundaryY;

        cameraController.HandleBoundaryCrossed(
            lowerZone,
            upperZone,
            positionedBelowBoundary);
    }
}