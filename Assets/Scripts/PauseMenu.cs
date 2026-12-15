using UnityEngine;
using UnityEngine.SceneManagement;

// MEMBER A - Pause menu
// Put this on the "Pause Menu" object (a Canvas with a pause panel inside it).
// Save it as a prefab and drag it into Level 1, 2 and 3.
// Press P or Esc, or the HUD's pause button, to pause.
public class PauseMenu : MonoBehaviour
{
    // drag the pause panel (the dark window with the 3 buttons) here
    public GameObject pausePanel;

    void Awake()
    {
        GameState.pauseButtonPressed = false;
        Resume(); // every level starts unpaused
    }

    void Update()
    {
        // the HUD's pause button was pressed
        if (GameState.pauseButtonPressed)
        {
            GameState.pauseButtonPressed = false;
            Pause();
        }

        // no pausing while the shop is open or after the level has ended
        if (GameState.gameOver || GameState.shopOpen) return;

        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameState.paused) Resume();
            else Pause();
        }
    }

    // opens the pause menu and freezes the game
    void Pause()
    {
        if (GameState.gameOver || GameState.shopOpen) return;

        GameState.paused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0; // 0 = everything that moves with time stops (timer, player, smoke)
    }

    // Resume button: On Click -> PauseMenu.Resume
    public void Resume()
    {
        GameState.paused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1; // 1 = normal speed
    }

    // Restart button: On Click -> PauseMenu.Restart
    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Main Menu button: On Click -> PauseMenu.GoToMainMenu
    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Main Menu");
    }
}
