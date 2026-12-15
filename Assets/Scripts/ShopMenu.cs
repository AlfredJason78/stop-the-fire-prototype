using TMPro;
using UnityEngine;
using UnityEngine.UI;

// MEMBER D - Shop
// Put this on the "Shop and Screens" object (a Canvas with the shop panel inside it).
// Press B, or the HUD's shop button, to open it. The game is frozen while it is open.
public class ShopMenu : MonoBehaviour
{
    [Header("Shop window")]
    public GameObject shopPanel;  // the whole shop window
    public TMP_Text coinText;     // how many coins the player has
    public TMP_Text levelText;    // "Level 0 / 3     Cost: $25"
    public Button upgradeButton;

    [Header("Longer Hose upgrade")]
    public int hoseCost = 25;
    public int maxUpgrades = 3;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip buySound;

    void Awake()
    {
        GameState.shopButtonPressed = false;
        Close(); // the shop starts closed
    }

    void Update()
    {
        // the HUD's shop button was pressed
        if (GameState.shopButtonPressed)
        {
            GameState.shopButtonPressed = false;
            Open();
        }

        // B opens and closes the shop
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (GameState.shopOpen) Close();
            else Open();
        }

        if (GameState.shopOpen) UpdateShopWindow();
    }

    // opens the shop and freezes the game
    void Open()
    {
        if (GameState.gameOver || GameState.paused) return;

        GameState.shopOpen = true;
        shopPanel.SetActive(true);
        Time.timeScale = 0;
    }

    // Close button: On Click -> ShopMenu.Close
    public void Close()
    {
        GameState.shopOpen = false;
        shopPanel.SetActive(false);
        Time.timeScale = 1;
    }

    void UpdateShopWindow()
    {
        coinText.text = GameState.coins.ToString();
        levelText.text = "Level " + GameState.hoseUpgrade + " / " + maxUpgrades + "     Cost: $" + hoseCost;

        // the Upgrade button is greyed out when it is maxed out or the player is short of coins
        bool maxedOut = GameState.hoseUpgrade >= maxUpgrades;
        bool enoughCoins = GameState.coins >= hoseCost;
        upgradeButton.interactable = !maxedOut && enoughCoins;
    }

    // Upgrade button: On Click -> ShopMenu.Upgrade
    public void Upgrade()
    {
        GameState.coins -= hoseCost;
        GameState.hoseUpgrade++; // WaterSprayer.cs makes the water longer for each upgrade
        audioSource.PlayOneShot(buySound);
    }
}
