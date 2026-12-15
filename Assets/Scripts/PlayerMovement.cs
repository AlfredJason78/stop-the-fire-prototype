using UnityEngine;

// MEMBER B - Player movement (on the Player)
// A/D or arrows: walk.  W/S or arrows: aim the water.  Space: spray.
// Drag the Player into the "Water Sprayer" slot so the water works.
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public WaterSprayer waterSprayer; // the WaterSprayer on this Player (empty until Member B adds it)

    [Header("Aiming")]
    public float aimSpeed = 100f;  // how fast W/S turn the water (degrees per second)
    public float maxAimUp = 75f;   // highest you can aim
    public float maxAimDown = 40f; // lowest you can aim

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;
    float horizontalInput;
    int facing = 1;  // 1 = right, -1 = left
    float aimAngle;  // 0 = straight ahead
    Vector3 hoseStartPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb.freezeRotation = true;

        if (waterSprayer != null)
        {
            hoseStartPosition = waterSprayer.hosePoint.localPosition;
        }
    }

    void Update()
    {
        // can't move when the game is over, paused, or the shop is open
        if (!GameState.CanPlay())
        {
            horizontalInput = 0;
            if (waterSprayer != null) waterSprayer.isSpraying = false;
            return;
        }

        // A/D or arrow keys: walk and face that way
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (horizontalInput < 0) facing = -1;
        if (horizontalInput > 0) facing = 1;
        spriteRenderer.flipX = facing == -1;

        if (waterSprayer == null) return; // no water yet

        // move the hose to the other hand when facing left
        Vector3 hosePosition = hoseStartPosition;
        hosePosition.x = hosePosition.x * facing;
        waterSprayer.hosePoint.localPosition = hosePosition;

        // W/S: aim the water up and down. It stays where you leave it.
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) aimAngle += aimSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) aimAngle -= aimSpeed * Time.deltaTime;
        aimAngle = Mathf.Clamp(aimAngle, -maxAimDown, maxAimUp);

        float radians = aimAngle * Mathf.Deg2Rad;
        waterSprayer.aimDirection = new Vector2(facing * Mathf.Cos(radians), Mathf.Sin(radians));

        // Space: spray
        waterSprayer.isSpraying = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        // stop the player from walking off the screen
        float screenEdge = Camera.main.orthographicSize * Camera.main.aspect - 0.5f;
        Vector2 position = rb.position;
        position.x = Mathf.Clamp(position.x, -screenEdge, screenEdge);
        rb.position = position;
    }
}
