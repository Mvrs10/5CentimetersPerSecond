using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class WinPlatform : MonoBehaviour
{
    [SerializeField] private float seconds = 3f;

    private bool winTriggered;

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (winTriggered) return;

        PlayerController player = other.gameObject.GetComponent<PlayerController>();
        if (player == null) return;

        foreach (ContactPoint2D contact in other.contacts)
        {
            if (contact.normal.y < -0.7f)
            {
                winTriggered = true;
                player.enabled = false;
                StartCoroutine(ShowWinMenuRoutine());
                break;
            }
        }
    }

    private IEnumerator ShowWinMenuRoutine()
    {
        yield return new WaitForSeconds(seconds);

        Time.timeScale = 0f;
        WinMenu.Instance.ShowMe();
    }
}
