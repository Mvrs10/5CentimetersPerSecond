using UnityEngine;

public class IcePlatform : MonoBehaviour
{
    [Range(0.1f, 10f)]
    public float acceleration = 1.5f;

    [Range(0.1f, 10f)]
    public float deceleration = 9f;

    [Min(0f)]
    public float maximumSpeed = 3f;
}
