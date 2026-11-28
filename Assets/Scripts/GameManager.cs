// ============================================================================
// Project: MAZE RUNNER - THE ESCAPE CHALLENGE
// Author : Snehasish Ghosh (3rd Semester B.Tech Computer Science & Engineering)
// Course : College Mini-Project / SWAYAM Assignment
// Engine : Unity 3D (C#)
// ============================================================================

using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// MAZE RUNNER - GameManager (Singleton Pattern)
/// 
/// Academic & Viva Highlights for 3rd-Semester B.Tech CSE:
/// - Design Pattern: Singleton Pattern (guarantees a single global point of access)
/// - Data Persistence: PlayerPrefs (saving & loading high scores across sessions)
/// - State Management: Handles Playing, Paused, Won, and Game-Over states
/// - Time Manipulation: Time.timeScale for game pause/resume logic
/// - Event Handling: GUI-based user interactions (Restart, Next Level, Quit)
/// </summary>
public class GameManager : MonoBehaviour
{
    // ── Singleton Instance ────────────────────────────────────────
    public static GameManager Instance { get; private set; }
    public static GameManager instance => Instance;

    // ── Level & Timer Settings ────────────────────────────────────
    [Header("Level Configuration")]
    [Tooltip("Current level number (1 or 2).")]
    public int currentLevel = 1;

    [Tooltip("Total countdown time in seconds.")]
    public float levelTimeSeconds = 180f; // 3 minutes

    [Header("Inventory / Objectives")]
    public bool hasKey = false;

    // ── Runtime State Properties (Encapsulation) ──────────────────
    public float TimeRemaining { get; private set; }
    public bool  IsGameOver    { get; private set; }
    public bool  IsWon         { get; private set; }
    public bool  IsPaused      { get; private set; }

    /// <summary>Formatted timer string (MM:SS) for UI displays.</summary>
    public string FormattedTimeRemaining
    {
        get
        {
            int s = Mathf.CeilToInt(TimeRemaining);
            return string.Format("{0:00}:{1:00}", s / 60, s % 60);
        }
    }

    // ── High Score & Best Stats (PlayerPrefs) ────────────────────
    public int   BestScore     { get; private set; }
    public float BestTime      { get; private set; }

    // ── Private tracking ──────────────────────────────────────────
    private bool  gameActive   = true;
    private float penaltyNoticeTimer = 0f;
    private float lastPenaltyAmount = 0f;

    // ─────────────────────────────────────────────────────────────
    void Awake()
    {
        // Singleton pattern implementation
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        TimeRemaining = levelTimeSeconds;

        // Ensure timeScale is normal when scene starts
        Time.timeScale = 1.0f;
        IsPaused = false;

        // Load saved high scores from PlayerPrefs (Data Persistence)
        LoadHighScores();

        // Auto-detect current level number from scene name
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName.Contains("Level2")) currentLevel = 2;
        else if (sceneName.Contains("Level1")) currentLevel = 1;
    }

    void Update()
    {
        if (!gameActive || IsPaused) return;

        // Countdown timer logic
        TimeRemaining -= Time.deltaTime;
        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            TriggerGameOver();
        }

        // Trap penalty alert display timer
        if (penaltyNoticeTimer > 0f)
        {
            penaltyNoticeTimer -= Time.deltaTime;
        }
    }

    // ── Public Gameplay API ───────────────────────────────────────

    /// <summary>
    /// Escapes the maze. Can be called as Win() or TriggerWin().
    /// </summary>
    public void Win()
    {
        TriggerWin();
    }

    public void TriggerWin()
    {
        if (!gameActive) return;

        IsWon = true;
        gameActive = false;

        // Calculate and save high scores using PlayerPrefs
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        int coins = pc != null ? pc.coinsCollected : 0;
        float timeSpent = levelTimeSeconds - TimeRemaining;

        SaveHighScores(coins, timeSpent);

        Debug.Log($"GameManager: LEVEL {currentLevel} COMPLETE! Escaped in {timeSpent:F1}s with {coins} coins.");
    }

    public void TriggerGameOver()
    {
        if (!gameActive) return;

        IsGameOver = true;
        gameActive = false;
        Debug.Log("GameManager: TIME UP! Game Over.");
    }

    /// <summary>
    /// Applies a time penalty (e.g. from hitting a moving trap).
    /// </summary>
    public void ApplyTimePenalty(float penaltySeconds)
    {
        if (!gameActive) return;

        TimeRemaining -= penaltySeconds;
        lastPenaltyAmount = penaltySeconds;
        penaltyNoticeTimer = 2.0f;

        if (TimeRemaining <= 0f)
        {
            TimeRemaining = 0f;
            TriggerGameOver();
        }

        Debug.Log($"GameManager: Time Penalty Applied: -{penaltySeconds}s! Remaining: {TimeRemaining:F1}s");
    }

    // ── Pause / Resume System ─────────────────────────────────────

    /// <summary>Toggles pause on/off (called by pressing ESC or P).</summary>
    public void TogglePause()
    {
        if (IsGameOver || IsWon) return;

        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        IsPaused = true;
        Time.timeScale = 0f; // Freeze physics and game time
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1.0f; // Restore normal time
    }

    // ── Level Transitions & Scene Management ──────────────────────

    public void RestartLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1.0f;
        if (currentLevel == 1)
        {
            // If Level2 exists in build, load it; otherwise reload Level1
            if (Application.CanStreamedLevelBeLoaded("Level2"))
            {
                SceneManager.LoadScene("Level2");
            }
            else
            {
                Debug.LogWarning("Level2 scene not yet added to Build Settings! Reloading Level 1.");
                RestartLevel();
            }
        }
        else
        {
            // If already on Level 2, reload or go to MainMenu
            RestartLevel();
        }
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1.0f;
        if (Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            SceneManager.LoadScene("MainMenu");
        }
        else
        {
            // Fallback: restart active level
            RestartLevel();
        }
    }

    // ── PlayerPrefs Data Persistence (College Viva Concept) ───────

    private void LoadHighScores()
    {
        BestScore = PlayerPrefs.GetInt("MazeRunner_BestCoins", 0);
        BestTime  = PlayerPrefs.GetFloat("MazeRunner_BestTime", 999f);
    }

    private void SaveHighScores(int newCoins, float newTime)
    {
        bool isNewRecord = false;

        if (newCoins > BestScore)
        {
            BestScore = newCoins;
            PlayerPrefs.SetInt("MazeRunner_BestCoins", BestScore);
            isNewRecord = true;
        }

        if (newTime < BestTime)
        {
            BestTime = newTime;
            PlayerPrefs.SetFloat("MazeRunner_BestTime", BestTime);
            isNewRecord = true;
        }

        if (isNewRecord)
        {
            PlayerPrefs.Save();
            Debug.Log($"[GameManager] New Best Record Saved! Score: {BestScore}, Time: {BestTime:F1}s");
        }
    }

    // ── Full-screen UI Panels (OnGUI) ─────────────────────────────
    void OnGUI()
    {
        // 1. Trap hit penalty banner
        if (penaltyNoticeTimer > 0f && !IsGameOver && !IsWon)
        {
            int bw = 360, bh = 45;
            int bx = (Screen.width - bw) / 2;
            GUI.Box(new Rect(bx, 15, bw, bh), "");
            GUIStyle ps = new GUIStyle(GUI.skin.label)
                { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            ps.normal.textColor = Color.red;
            GUI.Label(new Rect(bx, 15, bw, bh), $"TRAP HIT!  -{lastPenaltyAmount:F0}s Penalty!", ps);
        }

        // 2. Victory Panel
        if (IsWon)
        {
            DrawPanel("LEVEL COMPLETE!", Color.yellow, won: true);
        }
        // 3. Game Over Panel
        else if (IsGameOver)
        {
            DrawPanel("TIME'S UP!  GAME OVER", Color.red, won: false);
        }
        // 4. Pause Menu Panel
        else if (IsPaused)
        {
            DrawPausePanel();
        }
    }

    void DrawPausePanel()
    {
        int bw = 420, bh = 300;
        int bx = (Screen.width - bw) / 2;
        int by = (Screen.height - bh) / 2;

        GUI.Box(new Rect(bx, by, bw, bh), "");

        GUIStyle ts = new GUIStyle(GUI.skin.label)
            { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        ts.normal.textColor = Color.cyan;
        GUI.Label(new Rect(bx, by + 20, bw, 40), "GAME PAUSED", ts);

        GUIStyle bs = new GUIStyle(GUI.skin.button) { fontSize = 16, fontStyle = FontStyle.Bold };

        if (GUI.Button(new Rect(bx + 60, by + 80, 300, 45), "Resume Game", bs))
            ResumeGame();

        if (GUI.Button(new Rect(bx + 60, by + 140, 300, 45), "Restart Level", bs))
            RestartLevel();

        if (GUI.Button(new Rect(bx + 60, by + 200, 300, 45), "Quit to Desktop", bs))
            Application.Quit();
    }

    void DrawPanel(string title, Color titleColor, bool won)
    {
        int bw = 500, bh = 340;
        int bx = (Screen.width  - bw) / 2;
        int by = (Screen.height - bh) / 2;

        GUI.Box(new Rect(bx, by, bw, bh), "");

        // Title
        GUIStyle ts = new GUIStyle(GUI.skin.label)
            { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        ts.normal.textColor = titleColor;
        GUI.Label(new Rect(bx, by + 20, bw, 40), title, ts);

        // Stats
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        GUIStyle ns = new GUIStyle(GUI.skin.label)
            { fontSize = 15, alignment = TextAnchor.MiddleCenter };
        ns.normal.textColor = Color.white;

        int coins = pc != null ? pc.coinsCollected : 0;
        float timeSpent = levelTimeSeconds - TimeRemaining;

        if (won)
        {
            GUI.Label(new Rect(bx, by + 70, bw, 24),
                      $"Level: {currentLevel}  |  Time Taken: {timeSpent:F1}s", ns);
            GUI.Label(new Rect(bx, by + 98, bw, 24),
                      $"Coins Collected: {coins}  |  Key: Found!", ns);
            GUI.Label(new Rect(bx, by + 126, bw, 24),
                      $"Best Coins: {BestScore}  |  Best Time: {(BestTime < 900 ? BestTime.ToString("F1") + "s" : "--")}", ns);
        }
        else
        {
            GUI.Label(new Rect(bx, by + 75, bw, 24),
                      "You ran out of time before reaching the exit!", ns);
            GUI.Label(new Rect(bx, by + 105, bw, 24),
                      $"Coins Collected: {coins}  |  Watch out for traps!", ns);
        }

        // Action Buttons
        GUIStyle bs = new GUIStyle(GUI.skin.button) { fontSize = 15, fontStyle = FontStyle.Bold };

        if (won && currentLevel == 1)
        {
            // Level 1 Win: offer Next Level button
            if (GUI.Button(new Rect(bx + 50, by + 175, 180, 50), "Next Level ➔", bs))
                LoadNextLevel();

            if (GUI.Button(new Rect(bx + 270, by + 175, 180, 50), "Play Again", bs))
                RestartLevel();
        }
        else
        {
            // Level 2 Win or Game Over
            if (GUI.Button(new Rect(bx + 50, by + 175, 180, 50), "Play Again", bs))
                RestartLevel();

            if (GUI.Button(new Rect(bx + 270, by + 175, 180, 50), "Quit Game", bs))
                Application.Quit();
        }

        if (GUI.Button(new Rect(bx + 160, by + 245, 180, 42), "Quit", bs))
            Application.Quit();
    }
}
