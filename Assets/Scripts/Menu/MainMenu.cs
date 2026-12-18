using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : BasePanel<MainMenu>
{
    [SerializeField] private Button btnPlay;
    [SerializeField] private Button btnExit;

    private void Start()
    {
        SoundManager.PlaySound(SoundType.BGM);
        btnPlay.onClick.AddListener(() =>
        {
            SoundManager.PlaySound(SoundType.CLICK);
            StartCoroutine(LoadLevelCoroutine());
        });

        btnExit.onClick.AddListener(() =>
        {
            SoundManager.PlaySound(SoundType.CLICK);
            StartCoroutine(ExitApplicationCoroutine());
        });
    }

    private IEnumerator LoadLevelCoroutine()
    {
        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene("Level_v1");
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
