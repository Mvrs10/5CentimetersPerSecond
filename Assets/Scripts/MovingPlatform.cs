using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MovementPattern
{
    BackAndForth, // 0-1-2-3-2-1-0
    Cyclic // 0-1-2-3-0-1-2-3
}

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField, Min(0f)]
    protected float moveSpeed = 2f;

    [SerializeField, Min(0f)]
    protected float waitDurationAtWayPoint = 1f;

    [SerializeField]
    protected MovementPattern movementPattern = MovementPattern.BackAndForth;

    [Header("Waypoints")]
    [SerializeField]
    protected List<Vector3> wayPoints = new List<Vector3>();
    protected List<Vector3> worldWayPoints = new List<Vector3>();

    protected int currentWaypointIdx;
    protected int direction = 1;

    protected Coroutine movementCoroutine;
    protected Rigidbody2D rb;
    protected SpriteRenderer rocketSpriteRenderer;

    [SerializeField]
    protected bool isMoving;
    [SerializeField]
    protected bool isPaused;

    public Vector2 CurrentVelocity { get; protected set; }

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (CompareTag("Rocket"))
        {
            Transform visual = transform.Find("Visual");

            if (visual != null)
            {
                rocketSpriteRenderer = visual.GetComponent<SpriteRenderer>();
            }
        }

        worldWayPoints.Clear();

        foreach (Vector3 worldPoint in wayPoints)
        {
            worldWayPoints.Add(worldPoint);
        }
    }

    private void Start()
    {
        StartMovement();
    }

    public void StartMovement()
    {
        if (isMoving || worldWayPoints.Count < 2 || rb == null)
            return;

        isMoving = true;
        isPaused = false;

        if (movementCoroutine == null)
        {
            movementCoroutine = StartCoroutine(MoveBetweenWaypoints());
        }
    }

    public void StopMovement()
    {
        isMoving = false;
        isPaused = false;

        if (movementCoroutine != null)
        {
            StopCoroutine(movementCoroutine);
            movementCoroutine = null;
        }
    }

    public void PauseMovement()
    {
        if (isMoving)
            isPaused = true;
    }

    public void ResumeMovement()
    {
        if (isMoving)
            isPaused = false;
    }

    protected virtual IEnumerator MoveBetweenWaypoints()
    {
        WaitForFixedUpdate waitForFixed = new WaitForFixedUpdate();

        while (isMoving)
        {
            if (isPaused)
            {
                CurrentVelocity = Vector2.zero;
                yield return waitForFixed;
                continue;
            }

            Vector3 target = worldWayPoints[currentWaypointIdx];

            while (Vector2.Distance(rb.position, target) > 0.01f)
            {
                if (!isMoving)
                {
                    CurrentVelocity = Vector2.zero;
                    movementCoroutine = null;
                    yield break;
                }

                if (isPaused)
                {
                    CurrentVelocity = Vector2.zero;
                    yield return waitForFixed;
                    continue;
                }

                Vector2 prevPos = rb.position;
                Vector2 newPos = Vector2.MoveTowards(
                    prevPos,
                    target,
                    moveSpeed * Time.fixedDeltaTime);

                rb.MovePosition(newPos);
                CurrentVelocity = (newPos - prevPos) / Time.fixedDeltaTime;

                UpdateRocketFlip(CurrentVelocity);

                yield return waitForFixed;
            }

            rb.MovePosition(target);
            CurrentVelocity = Vector2.zero;

            float waitTime = 0f;

            while (waitTime < waitDurationAtWayPoint)
            {
                if (!isMoving)
                {
                    movementCoroutine = null;
                    yield break;
                }

                if (!isPaused)
                {
                    waitTime += Time.fixedDeltaTime;
                }

                yield return waitForFixed;
            }

            UpdateNextWaypoints();
        }

        CurrentVelocity = Vector2.zero;
        movementCoroutine = null;
    }

    protected virtual void UpdateNextWaypoints()
    {
        if (movementPattern == MovementPattern.Cyclic)
        {
            currentWaypointIdx =
                (currentWaypointIdx + 1) % worldWayPoints.Count;

            return;
        }

        if (currentWaypointIdx >= worldWayPoints.Count - 1)
        {
            direction = -1;
        }
        else if (currentWaypointIdx <= 0)
        {
            direction = 1;
        }

        currentWaypointIdx += direction;
    }

    protected virtual void UpdateRocketFlip(Vector2 velocity)
    {
        if (rocketSpriteRenderer == null ||
            Mathf.Abs(velocity.x) <= 0.001f)
        {
            return;
        }

        rocketSpriteRenderer.flipX = velocity.x < 0f;
    }
}