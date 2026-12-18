using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : BasePanel<PauseMenu>
{
    [SerializeField] private Button btnResume;
    [SerializeField] private Button btnExit;

    private void Start()
    {
        HideMe();
        Time.timeScale = 1f;

        btnResume.onClick.AddListener(() =>
        {
            SoundManager.PlaySound(SoundType.CLICK);
            ResumeGame();
        });

        btnExit.onClick.AddListener(() =>
        {
            SoundManager.PlaySound(SoundType.CLICK);
            StartCoroutine(ExitApplicationCoroutine());
        });
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Time.timeScale == 0f)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void PauseGame()
    {
        ShowMe();
        Time.timeScale = 0f;
    }

    private void ResumeGame()
    {
        HideMe();
        Time.timeScale = 1f;
    }

    private IEnumerator ExitApplicationCoroutine()
    {
        Time.timeScale = 1f;

        yield return new WaitForSeconds(0.5f);

        if (Application.isEditor)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
        else
        {
            Application.Quit();
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
