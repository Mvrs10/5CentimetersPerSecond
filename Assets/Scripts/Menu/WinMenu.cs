using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinMenu : BasePanel<WinMenu>
{
    [SerializeField] private Button btnMainMenu;
    [SerializeField] private Button btnExit;

    private void Start()
    {
        HideMe();

        btnMainMenu.onClick.AddListener(() =>
        {
            SoundManager.StopBGM();
            SoundManager.PlaySound(SoundType.CLICK);
            StartCoroutine(LoadMainMenuCoroutine());
        });

        btnExit.onClick.AddListener(() =>
        {
            SoundManager.PlaySound(SoundType.CLICK);
            StartCoroutine(ExitApplicationCoroutine());
        });
    }

    private IEnumerator LoadMainMenuCoroutine()
    {
        Time.timeScale = 1f;

        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("MainMenu");
        HideMe();
    }

    private IEnumerator ExitApplicationCoroutine()
    {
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
}
