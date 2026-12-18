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

        btnResume.onClick.AddListener(ResumeGame);
        btnExit.onClick.AddListener(ExitGame);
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

    private void ExitGame()
    {
        Time.timeScale = 1f;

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
