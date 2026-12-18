using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class WinMenu : BasePanel<WinMenu>
{
    [SerializeField] private Button btnMainMenu;
    [SerializeField] private Button btnExit;

    void Start()
    {
        HideMe();
        btnMainMenu.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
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
