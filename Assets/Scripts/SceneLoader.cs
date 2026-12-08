using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneLoader : MonoBehaviour
{
    public void LoadIntro()
    {
        SceneManager.LoadScene("IntroScene");
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenuScene");
    }

    public void LoadDescription()
    {
        SceneManager.LoadScene("DescriptionScene");
    }

    public void LoadHowToPlay()
    {
        SceneManager.LoadScene("HowToPlayScene");
    }

    public void LoadInvestigation()
    {
        SceneManager.LoadScene("InvestigationStartsNowScene");
    }

    public void LoadGameplay()
    {
        SceneManager.LoadScene("GameplayScene");
    }

    public void LoadWinScreen()
    {
        SceneManager.LoadScene("WinScreen");
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
            EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}

