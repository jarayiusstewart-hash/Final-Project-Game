using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject controlsText;
    public GameObject controlsHint;

    public MonoBehaviour[] gameplayScripts;

    private bool isPaused = false;
    private bool controlsWereVisible;
    private bool hintWasVisible;

    void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        isPaused = true;

        controlsWereVisible = controlsText.activeSelf;
        hintWasVisible = controlsHint.activeSelf;

        controlsText.SetActive(false);
        controlsHint.SetActive(false);
        pausePanel.SetActive(true);

        Time.timeScale = 0f;

        foreach (MonoBehaviour script in gameplayScripts)
        {
            script.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;

        pausePanel.SetActive(false);
        controlsText.SetActive(controlsWereVisible);
        controlsHint.SetActive(hintWasVisible);

        Time.timeScale = 1f;

        foreach (MonoBehaviour script in gameplayScripts)
        {
            script.enabled = true;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }
}