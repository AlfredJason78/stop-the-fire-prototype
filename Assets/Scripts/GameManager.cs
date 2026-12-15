using UnityEngine;
using UnityEngine.SceneManagement;

// MEMBER C - Timer, coins and level end
// Put this on the "Game Manager" object, save it as a prefab, and drag it into Level 1, 2 and 3.
// It counts down the time, plays the fire-out sound, and decides if the level is won or lost.
public class GameManager : MonoBehaviour
{
    [Header("Time limit for Level 1, 2 and 3 (seconds)")]
    public float[] levelTimes = { 25f, 35f, 40f };

    [Header("Sounds")]
    public AudioSource audioSource;
    public AudioClip fireOutSound;
    public AudioClip winSound;
    public AudioClip loseSound;

    int firesLastFrame; // to notice when a fire has just gone out

    void Awake()
    {
        // Level 1 is scene 1 in Build Settings, Level 2 is scene 2, Level 3 is scene 3
        GameState.levelNumber = SceneManager.GetActiveScene().buildIndex;

        // every level starts fresh: coins and upgrades do not carry over
        GameState.coins = 0;
        GameState.hoseUpgrade = 0;
        GameState.firesLeft = 0;  // each fire adds itself when it starts
        GameState.gameOver = false;
        GameState.won = false;
        GameState.pauseButtonPressed = false;
        GameState.shopButtonPressed = false;
        GameState.timeLeft = levelTimes[GameState.levelNumber - 1];
        Time.timeScale = 1;
    }

    void Update()
    {
        if (GameState.gameOver) return;

        // a fire just went out (Fire.cs already added its coins)
        if (GameState.firesLeft < firesLastFrame)
        {
            audioSource.PlayOneShot(fireOutSound);

            if (GameState.firesLeft <= 0)
            {
                EndLevel(true); // all fires out: win
                return;
            }
        }
        firesLastFrame = GameState.firesLeft;

        // count down (this stops by itself while the game is paused or the shop is open)
        GameState.timeLeft -= Time.deltaTime;
        if (GameState.timeLeft <= 0)
        {
            GameState.timeLeft = 0;
            EndLevel(false); // time is up: lose
        }
    }

    void EndLevel(bool playerWon)
    {
        GameState.gameOver = true;
        GameState.won = playerWon;
        GameState.timeTaken = levelTimes[GameState.levelNumber - 1] - GameState.timeLeft;

        if (playerWon)
        {
            audioSource.PlayOneShot(winSound);

            // unlock the next level on the main menu
            if (GameState.levelReached < GameState.levelNumber + 1)
            {
                GameState.levelReached = GameState.levelNumber + 1;
            }
        }
        else
        {
            audioSource.PlayOneShot(loseSound);
        }
        // EndScreen.cs sees that gameOver is true and shows the win or lose screen
    }
}
