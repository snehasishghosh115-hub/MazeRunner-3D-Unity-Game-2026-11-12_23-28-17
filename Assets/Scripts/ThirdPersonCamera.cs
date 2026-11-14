using UnityEngine;

/// <summary>
/// MAZE RUNNER - ThirdPersonCamera
/// 
/// Academic & Viva Highlights for 3rd-Semester B.Tech CSE:
/// - Vector Linear Interpolation (Vector3.Lerp) for smooth camera lag
/// - Physics Raycasting (Physics.Raycast) to prevent camera from clipping inside maze walls
/// - Execution Order: LateUpdate ensures camera calculates position AFTER player movement
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The Player transform to follow.")]
    public Transform target;

    [Header("Camera Offset Settings")]
    public Vector3 offset       = new Vector3(0f, 6.5f, -7f);
    public float   smoothSpeed  = 10f;
    public Vector3 lookAtOffset = new Vector3(0f, 1f, 0f);

    [Header("Wall Collision Avoidance")]
    public bool enableCollisionAvoidance = true;
    public float minDistance = 2.0f;
    public LayerMask collisionMask = ~0; // All layers by default

    void Start()
    {
        // Auto-find player in scene if not assigned in Inspector
        if (target == null)
        {
            PlayerController pc = FindAnyObjectByType<PlayerController>();
            if (pc != null) target = pc.transform;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetLookPos = target.position + lookAtOffset;
        Vector3 desiredPos    = target.position + offset;

        // Wall collision check: Raycast from target to desired camera position
        if (enableCollisionAvoidance)
        {
            Vector3 dir = (desiredPos - targetLookPos).normalized;
            float maxDist = Vector3.Distance(targetLookPos, desiredPos);

            // Raycast towards camera position to check if a wall is in between
            if (Physics.Raycast(targetLookPos, dir, out RaycastHit hit, maxDist, collisionMask, QueryTriggerInteraction.Ignore))
            {
                // Pull camera closer to target so it doesn't clip through wall
                float hitDistance = Mathf.Max(hit.distance - 0.4f, minDistance);
                desiredPos = targetLookPos + dir * hitDistance;
            }
        }

        // Smoothly interpolate camera position toward desired position
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);

        // Always face the player
        transform.LookAt(targetLookPos);
    }
}
