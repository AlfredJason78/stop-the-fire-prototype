using TMPro;
using UnityEngine;

// MEMBER C - HUD (the bar at the top of the screen)
// Put this on the HUD Canvas inside the Game Manager prefab.
// It writes the time and coins on the screen every frame.
public class HUD : MonoBehaviour
{
    public TMP_Text timeText; // the number under "TIME"
    public TMP_Text coinText; // the number next to the coin

    public Color normalTimeColor = Color.white;
    public Color warningTimeColor = Color.red; // used when less than 10 seconds are left

    void Update()
    {
        timeText.text = GameState.timeLeft.ToString("0.0");
        if (GameState.timeLeft < 10) timeText.color = warningTimeColor;
        else timeText.color = normalTimeColor;

        coinText.text = GameState.coins.ToString();
    }

    // Shop button: On Click -> HUD.ShopButton
    public void ShopButton()
    {
        if (GameState.CanPlay()) GameState.shopButtonPressed = true; // the shop opens itself
    }

    // Pause button: On Click -> HUD.PauseButton
    public void PauseButton()
    {
        if (GameState.CanPlay()) GameState.pauseButtonPressed = true; // the pause menu opens itself
    }
}
