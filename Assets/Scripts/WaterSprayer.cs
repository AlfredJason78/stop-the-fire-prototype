using UnityEngine;

// MEMBER B - Water spray
// Put this on the Player, together with a Line Renderer (draws the water)
// and an Audio Source (the spray sound, with Loop ticked).
// PlayerMovement.cs tells it when Space is held (isSpraying) and where to aim (aimDirection).
public class WaterSprayer : MonoBehaviour
{
    [Header("Where the water comes out (the HosePoint object on the Player)")]
    public Transform hosePoint;

    [Header("Water length")]
    public float waterRange = 4f;        // how far the water reaches with no upgrades
    public float rangePerUpgrade = 1.5f; // extra length for each Longer Hose upgrade (max 3 -> 8.5)

    [Header("Water look")]
    public float waterWidth = 0.22f;     // how thick the stream is
    public float streamSpeed = 30f;      // how fast the water shoots out

    [Header("Spray sound")]
    public AudioSource sprayAudio;

    [HideInInspector] public bool isSpraying;                      // set by PlayerMovement (Space)
    [HideInInspector] public Vector2 aimDirection = Vector2.right; // set by PlayerMovement (W/S)

    LineRenderer waterLine;
    int points = 24;      // the water line is drawn with this many points
    float frontOfWater;   // how far the front of the water has travelled
    float backOfWater;    // the back of the water (moves forward after Space is let go)
    Vector2 lastStart;    // where the water was coming from when Space was let go
    Vector2 lastDirection;

    void Start()
    {
        waterLine = GetComponent<LineRenderer>();
        waterLine.positionCount = points + 1;
        waterLine.useWorldSpace = true;

        // SPRAY SHAPE: narrow at the nozzle, then wider further out
        waterLine.widthCurve = new AnimationCurve(
            new Keyframe(0f, 0.35f), new Keyframe(0.2f, 0.8f),
            new Keyframe(0.85f, 1f), new Keyframe(1f, 0.6f));
        waterLine.widthMultiplier = waterWidth;
        waterLine.enabled = false;
    }

    void Update()
    {
        // LONGER HOSE: every upgrade bought in the shop adds to the water length
        float maxLength = waterRange + GameState.hoseUpgrade * rangePerUpgrade;

        if (isSpraying)
        {
            // Space held: the water grows out of the nozzle until it reaches maxLength
            backOfWater = 0;
            frontOfWater = Mathf.Min(maxLength, frontOfWater + streamSpeed * Time.deltaTime);
            lastStart = hosePoint.position;
            lastDirection = aimDirection;
        }
        else if (frontOfWater > 0)
        {
            // Space let go: the last bit of water keeps flying forward until it is gone
            backOfWater += streamSpeed * Time.deltaTime;
            if (backOfWater >= frontOfWater)
            {
                frontOfWater = 0;
                backOfWater = 0;
            }
        }

        // spray sound plays only while spraying
        if (isSpraying && !sprayAudio.isPlaying) sprayAudio.Play();
        if (!isSpraying && sprayAudio.isPlaying) sprayAudio.Stop();

        // no water to draw
        if (frontOfWater <= 0)
        {
            waterLine.enabled = false;
            return;
        }
        waterLine.enabled = true;

        Vector2 start = isSpraying ? (Vector2)hosePoint.position : lastStart;
        Vector2 direction = isSpraying ? aimDirection : lastDirection;

        // the water stops where it hits a fire (and puts it out)
        frontOfWater = HitFires(start, direction, frontOfWater);

        // DRAW THE WATER: place each point of the line along the stream
        for (int i = 0; i <= points; i++)
        {
            float distance = Mathf.Lerp(backOfWater, frontOfWater, (float)i / points);
            Vector2 point = start + direction * distance;
            point.y += Mathf.Sin(Time.time * 28f - distance * 3f) * 0.02f; // small wobble so it looks like flowing water
            waterLine.SetPosition(i, point);
        }
    }

    // checks along the water for a fire, puts it out a little, and returns where the water stops
    float HitFires(Vector2 start, Vector2 direction, float length)
    {
        float radius = waterWidth * 0.7f;
        RaycastHit2D[] hits = Physics2D.CircleCastAll(start, radius, direction, length);

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider.gameObject == gameObject) continue; // ignore the player

            Fire fire = hit.collider.GetComponent<Fire>();
            if (fire != null && isSpraying)
            {
                fire.HitWithWater();
            }
            return hit.distance; // the water stops here
        }
        return length; // nothing hit: the water reaches its full length
    }
}
