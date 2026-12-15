using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// MEMBER D - Win and lose screens
// Put this on the "Shop and Screens" object, next to ShopMenu.
// When the level ends, it shows the win or lose panel and fills in the numbers.
public class EndScreen : MonoBehaviour
{
    [Header("Win screen")]
    public GameObject winPanel;
    public TMP_Text winTitleText;      // "LEVEL COMPLETE!" or "YOU WIN!" on the last level
    public TMP_Text winTimeText;       // how long the player took
    public TMP_Text winCoinsText;      // total coins
    public GameObject nextLevelButton; // hidden on the last level

    [Header("Lose screen")]
    public GameObject losePanel;
    public TMP_Text loseFiresText;     // fires still burning
    public TMP_Text loseCoinsText;     // total coins

    bool shown; // so the screen is only filled in once

    void Start()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    void Update()
    {
        // wait until the level is over
        if (shown || !GameState.gameOver) return;
        shown = true;

        if (GameState.won)
        {
            bool lastLevel = GameState.levelNumber == 3;

            if (lastLevel) winTitleText.text = "YOU WIN!";
            else winTitleText.text = "LEVEL COMPLETE!";

            winTimeText.text = GameState.timeTaken.ToString("0.0") + "s";
            winCoinsText.text = GameState.coins.ToString();
            nextLevelButton.SetActive(!lastLevel);
            winPanel.SetActive(true);
        }
        else
        {
            loseFiresText.text = GameState.firesLeft.ToString();
            loseCoinsText.text = GameState.coins.ToString();
            losePanel.SetActive(true);
        }
    }

    // Next Level button: On Click -> EndScreen.NextLevel
    public void NextLevel()
    {
        SceneManager.LoadScene("Level " + (GameState.levelNumber + 1));
    }

    // Restart and Try Again buttons: On Click -> EndScreen.Restart
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Main Menu buttons: On Click -> EndScreen.GoToMainMenu
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
