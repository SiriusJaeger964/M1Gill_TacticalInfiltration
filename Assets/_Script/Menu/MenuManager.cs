using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartGameEasy()
    {
        SceneManager.LoadScene("Game_easy");

    }
    public void StartGameNormal()
    {
        SceneManager.LoadScene("Game_normal");

    }
    public void StartGameHard()
    {
        SceneManager.LoadScene("Game_hard");

    }

    public void QuitApp()
    {
        Application.Quit();
    }

}
