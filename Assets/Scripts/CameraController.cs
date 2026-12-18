using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public sealed class CameraController : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private Transform player;

    [Header("Fixed Camera Y Positions")]
    [SerializeField] private float zone1Y;
    [SerializeField] private float zone2Y;
    [SerializeField] private float zone3Y;
    [SerializeField] private float zone4Y;

    [Header("Zone Boundaries (Y Position)")]
    [SerializeField] private float boundary12Y;
    [SerializeField] private float boundary23Y;
    [SerializeField] private float boundary34Y;

    [Header("Starting Settings")]
    [SerializeField, Range(1, 4)]
    private int startingZone = 1;

    public int CurrentZone { get; private set; }

    private float fixedZ;

    private void Awake()
    {
        fixedZ = transform.position.z;

        // Automatically find the player if no reference is assigned.
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        // Detect the player's starting zone.
        CurrentZone = player != null ? GetPlayerZone() : startingZone;
        ApplyPosition();
        UpdateZoneMusic();
    }

    /// <summary>
    /// Determines the player's current zone based on their Y position.
    /// </summary>
    private int GetPlayerZone()
    {
        float playerY = player.position.y;

        if (playerY < boundary12Y)
            return 1;

        if (playerY < boundary23Y)
            return 2;

        if (playerY < boundary34Y)
            return 3;

        return 4;
    }

    /// <summary>
    /// Called when the player crosses a zone boundary.
    /// movingUp = true when entering from the lower zone.
    /// movingUp = false when falling from the upper zone.
    /// </summary>
    public void HandleBoundaryCrossed(
        int lowerZone,
        int upperZone,
        bool movingUp)
    {
        int targetZone = movingUp ? upperZone : lowerZone;

        if (targetZone != CurrentZone)
        {
            SwitchToZone(targetZone);
        }
    }

    public void SwitchToZone(int zoneNumber)
    {
        if (zoneNumber < 1 || zoneNumber > 4)
        {
            Debug.LogWarning("CameraController: zone must be between 1 and 4.", this);
            return;
        }

        CurrentZone = zoneNumber;
        ApplyPosition();
        UpdateZoneMusic();
    }

    private void UpdateZoneMusic()
    {
        if (CurrentZone == 4)
        {
            SoundManager.StopBGM();
            SoundManager.PlaySound(SoundType.BGM2);
        }
        else
        {
            SoundManager.StopBGM();
        }
    }

    private void ApplyPosition()
    {
        float y = CurrentZone switch
        {
            2 => zone2Y,
            3 => zone3Y,
            4 => zone4Y,
            _ => zone1Y,
        };

        transform.position = new Vector3(transform.position.x, y, fixedZ);
    }
}