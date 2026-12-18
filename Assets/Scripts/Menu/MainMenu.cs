using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : BasePanel<MainMenu>
{
    [SerializeField] private Button btnPlay;
    [SerializeField] private Button btnExit;

    void Start()
    {
        btnPlay.onClick.AddListener(() =>
        {
            SceneManager.LoadScene("Level_v1");
            HideMe();
        });

        btnExit.onClick.AddListener(() =>
        {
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
        });
    }
}
