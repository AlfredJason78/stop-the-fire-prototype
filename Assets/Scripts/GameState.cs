using UnityEngine;

// SHARED - every member has this same file.
// It holds the values that several scripts need, so each member's scripts work on their own.
// Nothing to put on an object: other scripts just read and change these, for example GameState.coins.
public static class GameState
{
    // progress
    public static int levelReached = 1; // highest unlocked level (the main menu reads it, winning raises it)
    public static int levelNumber;      // the level being played: 1, 2 or 3

    // this level
    public static int coins;            // coins collected (back to 0 every level)
    public static int hoseUpgrade;      // Longer Hose upgrades bought (0 to 3)
    public static int firesLeft;        // fires still burning
    public static float timeLeft;       // seconds left
    public static float timeTaken;      // seconds the player took, set when the level ends

    // what is happening right now
    public static bool gameOver;        // true once the level is won or lost
    public static bool won;             // true if the level was won
    public static bool paused;          // true while the pause menu is open
    public static bool shopOpen;        // true while the shop is open

    // the HUD buttons set these, and the pause menu and shop open themselves when they see them
    public static bool pauseButtonPressed;
    public static bool shopButtonPressed;

    // can the player move and spray right now?
    public static bool CanPlay()
    {
        return !gameOver && !paused && !shopOpen;
    }

    // only Level 1 is unlocked when the game starts
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetWhenGameStarts()
    {
        levelReached = 1;
        gameOver = false;
        paused = false;
        shopOpen = false;
        pauseButtonPressed = false;
        shopButtonPressed = false;
    }
}
