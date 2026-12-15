using UnityEngine;

// MEMBER B - Fire (red and blue)
// Put this on every fire in Level 1, 2 and 3.
// Red fires:  leave "Is Blue Fire" unticked.
// Blue fires: tick "Is Blue Fire" (the 4 fires in Level 3).
public class Fire : MonoBehaviour
{
    [Header("Tick this for the blue fires in Level 3")]
    public bool isBlueFire;

    [Header("Drag this fire's smoke here")]
    public GameObject smoke;

    float health;       // seconds of water still needed to put the fire out
    float startHealth;  // the health it started with
    int reward;         // coins for putting it out
    Vector3 startSize;  // the size it started with

    void Start()
    {
        if (isBlueFire)
        {
            health = 4f;   // BLUE FIRE: needs 4 seconds of water
            reward = 40;   //            and gives 40 coins
        }
        else
        {
            health = 1.5f; // RED FIRE: needs 1.5 seconds of water
            reward = 25;   //           and gives 25 coins
        }

        startHealth = health;
        startSize = transform.localScale;

        GameState.firesLeft++; // count this fire as burning
    }

    // WaterSprayer.cs calls this every frame the water touches this fire
    public void HitWithWater()
    {
        // lose 1 health for every second of water
        health -= Time.deltaTime;

        // SHRINK: the fire goes from full size (100%) down to 40% as it loses health
        float healthLeft = Mathf.Max(0, health / startHealth); // 1 = full, 0 = none
        transform.localScale = startSize * (0.4f + 0.6f * healthLeft);

        if (health <= 0)
        {
            PutOut();
        }
    }

    void PutOut()
    {
        // add the coins and count this fire as out (the Game Manager plays the sound and checks for a win)
        GameState.coins += reward;
        GameState.firesLeft--;

        // SMOKE: stop making new smoke, let the last smoke float away, then delete it after 5 seconds
        if (smoke != null)
        {
            smoke.GetComponent<ParticleSystem>().Stop();
            Destroy(smoke, 5f);
        }

        // GONE: remove the fire from the level
        Destroy(gameObject);
    }
}
