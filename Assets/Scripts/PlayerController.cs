using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// MAZE RUNNER - PlayerController
/// 
/// Academic & Viva Highlights for 3rd-Semester B.Tech CSE:
/// - Physics-based movement using Rigidbody.MovePosition (prevents wall tunneling)
/// - Vector mathematics: normalization, direction vectors, Quaternion rotation
/// - Smooth interpolation: Quaternion.Slerp for continuous visual turning
/// - Input handling via Unity New Input System (Keyboard.current)
/// - Collision & Hazard response (Knockback vectors on trap collision)
/// - Dynamic OnGUI Heads-Up Display (HUD)
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    // ── Movement Settings ─────────────────────────────────────────
    [Header("Movement Settings")]
    [Tooltip("Base movement speed in meters per second.")]
    public float moveSpeed = 6.0f;

    [Tooltip("Sprint multiplier when LeftShift is held.")]
    public float sprintMultiplier = 1.4f;

    [Tooltip("Rotation turning speed toward movement direction.")]
    public float rotationSpeed = 12.0f;

    // ── Inventory ─────────────────────────────────────────────────
    [Header("Inventory")]
    public int  coinsCollected = 0;
    public bool hasKey         = false;

    // ── Private Physics & Input Variables ─────────────────────────
    private Rigidbody  rb;
    private Vector3    moveInput;
    private bool       isSprinting = false;

    // ─────────────────────────────────────────────────────────────
    void Awake()
    {
        // Ensure GameObject has the standard "Player" tag
        if (!gameObject.CompareTag("Player"))
        {
            gameObject.tag = "Player";
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        SetupRigidbody();
        SetupCollider();
    }

    void SetupRigidbody()
    {
        // Physics settings: freeze rotations so the capsule never tips over
        rb.freezeRotation         = true;
        rb.constraints            = RigidbodyConstraints.FreezeRotationX
                                  | RigidbodyConstraints.FreezeRotationY
                                  | RigidbodyConstraints.FreezeRotationZ;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation          = RigidbodyInterpolation.Interpolate;
        rb.useGravity             = true;
    }

    void SetupCollider()
    {
        CapsuleCollider col = GetComponent<CapsuleCollider>();
        if (col != null)
        {
            if (col.height < 1.0f) col.height = 2.0f;
            if (col.radius < 0.2f) col.radius = 0.4f;
        }
    }

    // ── Input Detection (Update runs every visual frame) ──────────
    void Update()
    {
        // Synchronize hasKey state with GameManager.instance.hasKey
        if (hasKey && GameManager.instance != null && !GameManager.instance.hasKey)
        {
            GameManager.instance.hasKey = true;
        }
        else if (GameManager.instance != null && GameManager.instance.hasKey && !hasKey)
        {
            hasKey = true;
        }

        if (Keyboard.current == null) return;

        var kb = Keyboard.current;

        // Pause Game toggle (ESC or P key)
        if (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.TogglePause();
            }
        }

        // If game is paused, ignore movement input
        if (GameManager.instance != null && GameManager.instance.IsPaused)
        {
            moveInput = Vector3.zero;
            return;
        }

        // WASD & Arrow Key Movement
        float h = 0f, v = 0f;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    v += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  v -= 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  h -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;

        // Sprinting when holding LeftShift
        isSprinting = kb.leftShiftKey.isPressed;

        // Normalize movement vector to avoid faster diagonal speed (Pythagoras theorem)
        moveInput = new Vector3(h, 0f, v).normalized;
    }

    // ── Physics Updates (FixedUpdate runs on physics time-step) ───
    void FixedUpdate()
    {
        // Calculate current speed (base speed or sprint speed)
        float currentSpeed = moveSpeed * (isSprinting ? sprintMultiplier : 1.0f);

        // Move using Rigidbody.MovePosition to ensure proper wall collisions
        Vector3 newPos = rb.position + moveInput * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);

        // Smoothly rotate the player toward the movement direction
        if (moveInput.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }

    /// <summary>
    /// Called by MovingTrap when the player collides with a hazard.
    /// </summary>
    public void TakeHazardHit(Vector3 knockbackForce, float penalty)
    {
        // Apply physics knockback push
        if (rb != null)
        {
            rb.AddForce(knockbackForce, ForceMode.Impulse);
        }

        Debug.Log($"Player took trap hit! Knockback applied.");
    }

    // ── Heads-Up Display (HUD) ────────────────────────────────────
    void OnGUI()
    {
        // Hide HUD when game is won, over, or paused
        GameManager gm = GameManager.instance;
        if (gm != null && (gm.IsGameOver || gm.IsWon || gm.IsPaused)) return;

        // Main HUD container box
        GUI.Box(new Rect(12, 12, 230, 115), "");

        GUIStyle s = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold };

        // 1. Coins Display
        s.normal.textColor = Color.yellow;
        GUI.Label(new Rect(20, 16, 210, 22), "Coins: " + coinsCollected, s);

        // 2. Key Status
        bool keyFound = hasKey || (gm != null && gm.hasKey);
        s.normal.textColor = keyFound ? Color.green : new Color(1f, 0.4f, 0.4f);
        GUI.Label(new Rect(20, 38, 210, 22), keyFound ? "Key: FOUND (Unlocked)" : "Key: Not Found", s);

        // 3. Countdown Timer (Color-coded based on urgency)
        if (gm != null)
        {
            int seconds = Mathf.CeilToInt(gm.TimeRemaining);
            int mins    = seconds / 60;
            int secs    = seconds % 60;

            if (gm.TimeRemaining < 30f)
                s.normal.textColor = Color.red;
            else if (gm.TimeRemaining < 60f)
                s.normal.textColor = Color.yellow;
            else
                s.normal.textColor = Color.cyan;

            GUI.Label(new Rect(20, 60, 210, 22), string.Format("Time: {0:00}:{1:00}", mins, secs), s);
        }

        // 4. Controls Tip
        GUIStyle tipStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Italic };
        tipStyle.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
        GUI.Label(new Rect(20, 85, 210, 20), "[Shift]: Sprint  |  [ESC]: Pause", tipStyle);

        if (gm != null && gm.BestScore > 0)
        {
            GUI.Label(new Rect(20, 102, 210, 20), $"High Score: {gm.BestScore} coins", tipStyle);
        }
    }
}
