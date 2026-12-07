
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void PlayStory()
    {
        SceneManager.LoadScene("Hollowlight_Story");
    }
    public void PlayDemo()
    {
        SceneManager.LoadScene("HollowLight_Prototype");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Exit button pressed");
    }
}
