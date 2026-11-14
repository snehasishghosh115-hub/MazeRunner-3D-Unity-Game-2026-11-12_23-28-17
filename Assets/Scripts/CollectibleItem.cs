using UnityEngine;

/// <summary>
/// MAZE RUNNER - CollectibleItem
/// Attach to any Coin or Key GameObject.
/// Rotates + floats continuously in place, triggers visual collection feedback,
/// and updates player score / key inventory upon pickup.
/// </summary>
[RequireComponent(typeof(Collider))]
public class CollectibleItem : MonoBehaviour
{
    public enum ItemType { Coin, Key }

    [Header("Item Type")]
    public ItemType itemType = ItemType.Coin;

    [Header("Idle Animation Settings")]
    public float rotationSpeed = 100f;
    public float floatSpeed    = 2.5f;
    public float floatHeight   = 0.18f;

    private Vector3 startPos;
    private bool isCollected = false;

    void Start()
    {
        startPos = transform.position;
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        // Continuous rotation around Y axis
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        // Sinusoidal vertical bobbing (Mathf.Sin)
        float y = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, y, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        // Check for Player
        PlayerController player = other.GetComponent<PlayerController>()
                               ?? other.GetComponentInParent<PlayerController>();

        if (player == null && !other.CompareTag("Player")) return;

        isCollected = true;

        if (itemType == ItemType.Coin)
        {
            if (player != null) player.coinsCollected++;

            // Spawn floating "+1 Coin!" visual feedback
            CollectionEffect.Create(transform.position + Vector3.up * 0.5f, "+1 COIN!", Color.yellow);
            Debug.Log($"Coin collected! Total: {(player != null ? player.coinsCollected : 1)}");
        }
        else if (itemType == ItemType.Key)
        {
            if (player != null) player.hasKey = true;
            if (GameManager.instance != null) GameManager.instance.hasKey = true;

            // Spawn floating "KEY FOUND!" visual feedback
            CollectionEffect.Create(transform.position + Vector3.up * 0.5f, "KEY FOUND! Exit Unlocked", Color.green);
            Debug.Log("Key collected! Exit door unlocked.");
        }

        // Destroy the collectible GameObject
        Destroy(gameObject);
    }
}
