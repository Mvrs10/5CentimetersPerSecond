using UnityEngine;

public class TeleportCooldown : MonoBehaviour
{
    private float nextTeleportTime;

    public bool CanTeleport()
    {
        return Time.time >= nextTeleportTime;
    }

    public void StartCooldown(float duration)
    {
        nextTeleportTime = Time.time + duration;
    }
}
