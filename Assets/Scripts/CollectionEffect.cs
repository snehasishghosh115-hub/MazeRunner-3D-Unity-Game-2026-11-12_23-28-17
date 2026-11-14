using UnityEngine;

/// <summary>
/// MAZE RUNNER - CollectionEffect
/// 
/// Academic & Viva Highlights for 3rd-Semester B.Tech CSE:
/// - Visual Juice & Polish (Feedback loop for player actions)
/// - World-to-Screen space conversion (Camera.WorldToScreenPoint)
/// - Object Lifecycle: Automatic self-destruction after duration (Destroy)
/// - Interpolation: Floating upwards using Vector3 / Time.deltaTime
/// </summary>
public class CollectionEffect : MonoBehaviour
{
    [Header("Effect Settings")]
    public string message = "+1 Coin!";
    public Color textColor = Color.yellow;
    public float duration = 1.0f;
    public float riseSpeed = 1.5f;

    private float timer = 0f;
    private Vector3 worldPos;

    public static void Create(Vector3 position, string text, Color color)
    {
        GameObject effectObj = new GameObject("CollectionEffect_" + text);
        effectObj.transform.position = position;
        CollectionEffect effect = effectObj.AddComponent<CollectionEffect>();
        effect.message = text;
        effect.textColor = color;
    }

    void Start()
    {
        worldPos = transform.position;
        timer = duration;
    }

    void Update()
    {
        // Rise upward
        worldPos += Vector3.up * riseSpeed * Time.deltaTime;
        transform.position = worldPos;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    void OnGUI()
    {
        if (Camera.main == null) return;

        // Convert 3D world position to 2D screen coordinates
        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);

        // Only draw if in front of the camera
        if (screenPos.z > 0)
        {
            float alpha = Mathf.Clamp01(timer / duration);
            Color displayColor = textColor;
            displayColor.a = alpha;

            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = displayColor;

            // Invert Y coordinate for GUI space
            float guiY = Screen.height - screenPos.y;
            GUI.Label(new Rect(screenPos.x - 100, guiY - 20, 200, 40), message, style);
        }
    }
}

