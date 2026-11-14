using UnityEngine;

/// <summary>
/// MAZE RUNNER - MovingTrap
/// Represents a moving hazard in the maze.
/// Demonstrates for 3rd-Semester CSE Viva:
/// - Object-Oriented Programming (Classes & Methods)
/// - Periodic movement using Trigonometry / Mathf.PingPong
/// - Collision / Trigger interaction with the Player
/// - Penalty calculation (deducting time from GameManager)
/// </summary>
[RequireComponent(typeof(Collider))]
public class MovingTrap : MonoBehaviour
{
    [Header("Patrol Settings")]
    [Tooltip("Movement axis: X (horizontal) or Z (vertical along corridor).")]
    public Vector3 moveDirection = Vector3.forward; // Default moves along Z axis

    [Tooltip("Distance the trap travels back and forth in meters.")]
    public float patrolDistance = 4.0f;

    [Tooltip("Movement speed.")]
    public float moveSpeed = 2.5f;

    [Header("Hazard Settings")]
    [Tooltip("Seconds deducted from the countdown timer on hit.")]
    public float timePenalty = 10.0f;

    [Tooltip("Knockback force pushed against the player.")]
    public float knockbackForce = 6.0f;

    // Private tracking variables
    private Vector3 startPosition;
    private float hitCooldown = 0f;

    void Start()
    {
        startPosition = transform.position;

        // Ensure collider is configured
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            // Can be either solid or trigger; trigger is smoother for hazards
            col.isTrigger = true;
        }
    }

    void Update()
    {
        // Periodic back-and-forth movement using Mathf.PingPong
        // PingPong(t, length) oscillates smoothly between 0 and length
        float offset = Mathf.PingPong(Time.time * moveSpeed, patrolDistance) - (patrolDistance * 0.5f);
        transform.position = startPosition + (moveDirection.normalized * offset);

        // Cooldown timer to prevent rapid multi-hits in one second
        if (hitCooldown > 0f)
        {
            hitCooldown -= Time.deltaTime;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (hitCooldown > 0f) return;

        // Check if player touched the trap
        PlayerController player = other.GetComponent<PlayerController>()
                               ?? other.GetComponentInParent<PlayerController>();

        if (player == null && !other.CompareTag("Player")) return;

        hitCooldown = 1.2f; // 1.2-second immunity between hits

        // 1. Calculate knockback direction away from the trap
        Vector3 pushDir = (other.transform.position - transform.position).normalized;
        pushDir.y = 0.2f; // Slight upward pop

        // 2. Apply hazard response on Player
        if (player != null)
        {
            player.TakeHazardHit(pushDir * knockbackForce, timePenalty);
        }

        // 3. Deduct time penalty from GameManager
        if (GameManager.instance != null)
        {
            GameManager.instance.ApplyTimePenalty(timePenalty);
        }

        Debug.Log($"[MovingTrap] Trap hit! Deducted {timePenalty}s penalty.");
    }
}

