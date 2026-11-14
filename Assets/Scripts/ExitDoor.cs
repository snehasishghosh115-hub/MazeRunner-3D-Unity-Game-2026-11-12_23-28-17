using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// MAZE RUNNER: THE ESCAPE CHALLENGE
/// ExitDoor Component
/// 
/// Attach to the Exit Door GameObject.
/// Requires a Collider with 'Is Trigger' enabled.
/// 
/// When the Player touches the Exit:
/// - If GameManager.instance.hasKey is true -> Calls GameManager.instance.Win()
/// - If GameManager.instance.hasKey is false -> Displays and logs "Find the key first!"
/// </summary>
[RequireComponent(typeof(Collider))]
public class ExitDoor : MonoBehaviour
{
    [Header("Exit State")]
    public bool isEscaped = false;
    public bool needsKeyPrompt = false;

    [Header("Settings")]
    public float promptDisplayDuration = 3.0f;

    private float promptTimer = 0f;

    void Reset()
    {
        // Automatically ensure collider is a trigger when attached in the Unity Editor
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void Awake()
    {
        // Enforce isTrigger at runtime
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
        {
            col.isTrigger = true;
            Debug.LogWarning("[ExitDoor] Collider on " + gameObject.name + " was not marked as Trigger. Enabled isTrigger automatically.");
        }
    }

    void Update()
    {
        // Countdown the "Find the key first!" on-screen message
        if (needsKeyPrompt)
        {
            promptTimer -= Time.deltaTime;
            if (promptTimer <= 0f)
            {
                needsKeyPrompt = false;
            }
        }

        // Optional quick restart with 'R' key after winning
        if (isEscaped && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (GameManager.instance != null)
            {
                GameManager.instance.RestartLevel();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the object touching the exit is the Player
        bool isPlayer = other.CompareTag("Player") ||
                        other.GetComponent<PlayerController>() != null ||
                        other.GetComponentInParent<PlayerController>() != null;

        if (!isPlayer) return;

        // Ensure GameManager exists
        if (GameManager.instance == null)
        {
            Debug.LogError("[ExitDoor] GameManager.instance is missing in the scene! Please ensure a GameManager GameObject exists.");
            return;
        }

        // Check whether GameManager.instance.hasKey is true
        if (GameManager.instance.hasKey)
        {
            if (!isEscaped)
            {
                isEscaped = true;
                needsKeyPrompt = false;
                Debug.Log("[ExitDoor] Player reached the Exit with the Key! Escaping maze...");
                GameManager.instance.Win();
            }
        }
        else
        {
            // If false, display and log "Find the key first!"
            needsKeyPrompt = true;
            promptTimer = promptDisplayDuration;
            Debug.Log("Find the key first!");
        }
    }

    void OnGUI()
    {
        // Display on-screen banner when the player reaches the exit without the key
        if (needsKeyPrompt && !isEscaped)
        {
            int pw = 420;
            int ph = 60;
            int px = (Screen.width - pw) / 2;
            int py = Screen.height - 130;

            GUI.Box(new Rect(px, py, pw, ph), "");
            GUIStyle promptStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            promptStyle.normal.textColor = Color.red;

            GUI.Label(new Rect(px, py + 12, pw, 36), "Find the key first!", promptStyle);
        }
    }
}

