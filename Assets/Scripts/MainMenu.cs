using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// MEMBER A - Main menu
// Put this on the "Main Menu" object in the Main Menu scene.
// The buttons are made by hand on a Canvas. Each button's On Click calls one of the functions below.
public class MainMenu : MonoBehaviour
{
    // drag the Level 1, Level 2 and Level 3 buttons here, in that order
    public Button[] levelButtons;

    void Start()
    {
        Time.timeScale = 1; // in case we came back from a paused game

        // a level button can only be clicked if that level is unlocked
        // (GameState.levelReached goes up by 1 every time a level is won)
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            levelButtons[i].interactable = levelNumber <= GameState.levelReached;
        }
    }

    // Level buttons: On Click -> MainMenu.PlayLevel, and type 1, 2 or 3 in the box
    public void PlayLevel(int levelNumber)
    {
        SceneManager.LoadScene("Level " + levelNumber);
    }

    // Quit button: On Click -> MainMenu.QuitGame
    public void QuitGame()
    {
        Application.Quit(); // closes the built game

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stops Play mode inside Unity
#endif
    }
}
