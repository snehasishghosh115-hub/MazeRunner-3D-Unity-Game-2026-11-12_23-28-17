using UnityEngine;

/// <summary>
/// MAZE RUNNER: THE ESCAPE CHALLENGE - Level 1
/// MazeGenerator builds the 3D ground, walls, start pad, and exit goal.
/// Uses a beginner-friendly 2D array (Grid Matrix) - ideal for B.Tech CSE presentation.
/// 
/// Grid Legend:
/// 1 = Solid Wall
/// 0 = Walkable Corridor
/// 2 = Start Point (Player Spawn)
/// 3 = Exit Point (Goal to Escape)
/// </summary>
public class MazeGenerator : MonoBehaviour
{
    [Header("Grid & Dimension Settings")]
    [Tooltip("Size of each grid cell in Unity world units.")]
    public float cellSize = 3.0f;

    [Tooltip("Height of the maze walls.")]
    public float wallHeight = 3.0f;

    [Header("Materials (Optional - Auto-created if empty)")]
    public Material groundMaterial;
    public Material wallMaterial;
    public Material startMaterial;
    public Material exitMaterial;

    [Header("Prefabs or Player References")]
    public GameObject playerPrefab;
    public GameObject playerInstance;

    // 15x15 Level 1 Maze Matrix (Verified solvable path)
    private readonly int[,] mazeGrid = new int[,]
    {
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        { 1, 2, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 1 },
        { 1, 1, 1, 1, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 0, 0, 0, 0, 0, 1, 0, 1, 0, 0, 0, 1, 0, 1 },
        { 1, 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 1, 0, 0, 0, 0, 0, 1, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 1, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1 },
        { 1, 0, 1, 0, 1, 0, 1, 1, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 1, 0, 1 },
        { 1, 1, 1, 0, 1, 0, 1, 0, 1, 1, 1, 0, 1, 0, 1 },
        { 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 1 },
        { 1, 0, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 0, 1 },
        { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 3, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 }
    };

    void Awake()
    {
        // Check if maze is already generated in the scene hierarchy (root or child)
        if (GameObject.Find("MazeWalls") != null || transform.Find("MazeWalls") != null)
        {
            return;
        }
        BuildLevel1();
    }

    /// <summary>
    /// Builds the entire Level 1 Maze: Ground, Walls, Start Marker, Exit Goal, and Player.
    /// Can be called from Awake() or from Editor scripts.
    /// </summary>
    [ContextMenu("Generate Maze")]
    public void BuildLevel1()
    {
        // 1. Prepare default materials if not set
        EnsureMaterials();

        // 2. Clear old generated children if any
        ClearOldObjects();

        int rows = mazeGrid.GetLength(0);
        int cols = mazeGrid.GetLength(1);

        // 3. Build 3D Ground
        CreateGround(rows, cols);

        // Parent container for walls to keep Hierarchy organized
        GameObject wallsParent = new GameObject("MazeWalls");
        wallsParent.transform.SetParent(this.transform);

        Vector3 startPosition = Vector3.zero;
        Vector3 exitPosition = Vector3.zero;

        // 4. Nested Loop: Traverse 2D Array Matrix
        // In CSE presentation: explain nested loop iteration O(rows * cols)
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int cellType = mazeGrid[r, c];
                Vector3 worldPos = new Vector3(c * cellSize, 0f, r * cellSize);

                switch (cellType)
                {
                    case 1: // WALL
                        CreateWall(worldPos, wallsParent.transform);
                        break;

                    case 2: // START
                        startPosition = worldPos;
                        CreateStartPoint(worldPos);
                        break;

                    case 3: // EXIT
                        exitPosition = worldPos;
                        CreateExitPoint(worldPos);
                        break;

                    case 0: // WALKABLE CORRIDOR
                    default:
                        break;
                }
            }
        }

        // 5. Position or spawn Player Character
        SetupPlayer(startPosition);

        Debug.Log("Level 1 Maze successfully generated! Start: " + startPosition + " | Exit: " + exitPosition);
    }

    private void EnsureMaterials()
    {
        // Use Standard shader for reliable rendering across all pipelines
        Shader standardShader = Shader.Find("Standard");
        if (standardShader == null) standardShader = Shader.Find("Universal Render Pipeline/Lit");
        if (standardShader == null) standardShader = Shader.Find("Diffuse");

        if (groundMaterial == null)
        {
            groundMaterial = new Material(standardShader);
            groundMaterial.color = new Color(0.18f, 0.20f, 0.25f); // Elegant dark slate
        }

        if (wallMaterial == null)
        {
            wallMaterial = new Material(standardShader);
            wallMaterial.color = new Color(0.28f, 0.40f, 0.55f); // Modern steel blue
        }

        if (startMaterial == null)
        {
            startMaterial = new Material(standardShader);
            startMaterial.color = new Color(0.15f, 0.85f, 0.35f); // Vibrant emerald green
        }

        if (exitMaterial == null)
        {
            exitMaterial = new Material(standardShader);
            exitMaterial.color = new Color(1.0f, 0.78f, 0.05f); // Brilliant golden yellow
        }
    }

    private void ClearOldObjects()
    {
        // Remove old children to prevent duplicate overlapping
        while (transform.childCount > 0)
        {
            Transform child = transform.GetChild(0);
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
    }

    private void CreateGround(int rows, int cols)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(this.transform);

        float groundWidth = cols * cellSize;
        float groundLength = rows * cellSize;

        // Position ground centered under the maze
        ground.transform.position = new Vector3(
            (cols - 1) * cellSize / 2f,
            -0.5f,
            (rows - 1) * cellSize / 2f
        );
        ground.transform.localScale = new Vector3(groundWidth + 2f, 1.0f, groundLength + 2f);

        // Assign ground material
        if (groundMaterial != null)
        {
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;
        }
    }

    private void CreateWall(Vector3 worldPos, Transform parent)
    {
        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Wall";
        wall.transform.SetParent(parent);

        // Position wall cube so its base touches the ground (Y = wallHeight / 2)
        wall.transform.position = new Vector3(worldPos.x, wallHeight / 2f, worldPos.z);
        wall.transform.localScale = new Vector3(cellSize, wallHeight, cellSize);

        // Ensure BoxCollider is present and solid
        BoxCollider collider = wall.GetComponent<BoxCollider>();
        if (collider == null) collider = wall.AddComponent<BoxCollider>();
        collider.isTrigger = false;

        // Assign wall material
        if (wallMaterial != null)
        {
            wall.GetComponent<Renderer>().sharedMaterial = wallMaterial;
        }
    }

    private void CreateStartPoint(Vector3 worldPos)
    {
        GameObject startPad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        startPad.name = "StartPoint_Marker";
        startPad.transform.SetParent(this.transform);

        // Flat circular pad on the ground
        startPad.transform.position = new Vector3(worldPos.x, 0.05f, worldPos.z);
        startPad.transform.localScale = new Vector3(cellSize * 0.75f, 0.1f, cellSize * 0.75f);

        // Remove cylinder collider so player doesn't bump on pad edges
        Collider padCol = startPad.GetComponent<Collider>();
        if (padCol != null) DestroyImmediate(padCol);

        if (startMaterial != null)
        {
            startPad.GetComponent<Renderer>().sharedMaterial = startMaterial;
        }

        // Add a soft ambient point light above the start pad
        GameObject startLightObj = new GameObject("StartLight");
        startLightObj.transform.SetParent(startPad.transform);
        startLightObj.transform.localPosition = new Vector3(0f, 15f, 0f);
        Light startLight = startLightObj.AddComponent<Light>();
        startLight.type = LightType.Point;
        startLight.color = new Color(0.2f, 1f, 0.4f);
        startLight.intensity = 2.0f;
        startLight.range = 6.0f;
    }

    private void CreateExitPoint(Vector3 worldPos)
    {
        GameObject exitObj = new GameObject("ExitGoal");
        exitObj.transform.SetParent(this.transform);
        exitObj.transform.position = new Vector3(worldPos.x, 0f, worldPos.z);

        // 1. Base glowing cylinder pad
        GameObject exitPad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        exitPad.name = "ExitPad";
        exitPad.transform.SetParent(exitObj.transform);
        exitPad.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        exitPad.transform.localScale = new Vector3(cellSize * 0.75f, 0.1f, cellSize * 0.75f);
        Collider padCol = exitPad.GetComponent<Collider>();
        if (padCol != null) DestroyImmediate(padCol);

        if (exitMaterial != null)
        {
            exitPad.GetComponent<Renderer>().sharedMaterial = exitMaterial;
        }

        // 2. Rotating Golden Diamond / Gem floating at exit
        GameObject gem = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gem.name = "ExitGem";
        gem.transform.SetParent(exitObj.transform);
        gem.transform.localPosition = new Vector3(0f, 1.3f, 0f);
        gem.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
        gem.transform.localRotation = Quaternion.Euler(45f, 45f, 45f);

        // Remove physical collider from gem
        Collider gemCol = gem.GetComponent<Collider>();
        if (gemCol != null) DestroyImmediate(gemCol);

        if (exitMaterial != null)
        {
            gem.GetComponent<Renderer>().sharedMaterial = exitMaterial;
        }

        // 3. Add ExitTrigger component and Trigger BoxCollider
        BoxCollider trigger = exitObj.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(cellSize * 0.9f, 2.5f, cellSize * 0.9f);
        trigger.center = new Vector3(0f, 1.25f, 0f);

        ExitTrigger exitScript = exitObj.AddComponent<ExitTrigger>();

        // 4. Golden point light
        GameObject exitLightObj = new GameObject("ExitLight");
        exitLightObj.transform.SetParent(exitObj.transform);
        exitLightObj.transform.localPosition = new Vector3(0f, 1.8f, 0f);
        Light exitLight = exitLightObj.AddComponent<Light>();
        exitLight.type = LightType.Point;
        exitLight.color = new Color(1f, 0.85f, 0.2f);
        exitLight.intensity = 3.0f;
        exitLight.range = 8.0f;
    }

    private void SetupPlayer(Vector3 startPos)
    {
        // Try finding existing player in scene
        PlayerController existingPlayer = FindAnyObjectByType<PlayerController>();

        GameObject playerGO;

        if (existingPlayer != null)
        {
            playerGO = existingPlayer.gameObject;
        }
        else if (playerInstance != null)
        {
            playerGO = playerInstance;
        }
        else
        {
            // Create default Capsule player
            playerGO = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            playerGO.name = "Player";
            playerGO.tag = "Player";

            // Add PlayerController
            playerGO.AddComponent<PlayerController>();

            // Assign a hero color material (Bright Orange/Cyan)
            Shader standardShader = Shader.Find("Standard") ?? Shader.Find("Universal Render Pipeline/Lit");
            Material playerMat = new Material(standardShader);
            playerMat.color = new Color(0.95f, 0.45f, 0.1f); // Hero Orange
            playerGO.GetComponent<Renderer>().sharedMaterial = playerMat;
        }

        // Position player at Start coordinate (Y = 1.0f so capsule stands on ground)
        playerGO.transform.position = new Vector3(startPos.x, 1.0f, startPos.z);
        playerGO.transform.rotation = Quaternion.identity;

        // Ensure Camera follows this player
        ThirdPersonCamera camScript = FindAnyObjectByType<ThirdPersonCamera>();
        if (camScript == null)
        {
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                camScript = mainCam.gameObject.AddComponent<ThirdPersonCamera>();
            }
        }

        if (camScript != null)
        {
            camScript.target = playerGO.transform;
        }
    }
}

