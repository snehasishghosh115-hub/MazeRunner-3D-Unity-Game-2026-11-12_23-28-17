#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// ============================================================
//  MAZE RUNNER: THE ESCAPE CHALLENGE
//  Level 1 & Level 2 Scene Builder  –  Editor Script
//
//  Adds Unity Menu:
//    • Tools > MazeRunner > Build Level 1
//    • Tools > MazeRunner > Build Level 2
//    • Tools > MazeRunner > Build All Scenes & Register
// ============================================================

[InitializeOnLoad]
public static class MazeSceneBuilder
{
    static MazeSceneBuilder()
    {
        EditorApplication.delayCall += CheckAndAutoBuild;
    }

    private static void CheckAndAutoBuild()
    {
        if (Application.isPlaying) return;

        // If the active scene already has walls, do nothing
        if (GameObject.Find("MazeWalls") != null) return;

        string level1Path = "Assets/Scenes/Level1.unity";
        if (System.IO.File.Exists(level1Path))
        {
            string fileContent = System.IO.File.ReadAllText(level1Path);
            if (fileContent.Contains("MazeWalls"))
            {
                if (EditorSceneManager.GetActiveScene().path != level1Path &&
                    EditorSceneManager.GetActiveScene().path != "Assets/Scenes/Level2.unity" &&
                    EditorSceneManager.GetActiveScene().path != "Assets/Scenes/MainMenu.unity")
                {
                    EditorSceneManager.OpenScene(level1Path, OpenSceneMode.Single);
                }
                return;
            }
        }

        Debug.Log("[MazeRunner] Generating complete Level 1 3D Maze...");
        BuildLevel1SceneInternal(false);
    }

    // ── Common Dimensions ─────────────────────────────────────────
    private const float CELL = 3f;
    private const float WALL_H = 3f;

    // ── Level 1: 15x15 Matrix ─────────────────────────────────────
    private static readonly int[,] GridL1 = new int[,]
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

    private static readonly Vector2Int[] CoinsL1 = new Vector2Int[]
    {
        new Vector2Int(1, 3), new Vector2Int(1, 10), new Vector2Int(3, 10),
        new Vector2Int(5, 5), new Vector2Int(7, 7), new Vector2Int(9, 2),
        new Vector2Int(11, 10), new Vector2Int(13, 8)
    };

    private static readonly Vector2Int KeyL1 = new Vector2Int(3, 11);

    // ── Level 2: 17x17 Matrix (Verified Solvable with BFS) ────────
    private static readonly int[,] GridL2 = new int[,]
    {
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 },
        { 1, 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1 },
        { 1, 0, 1, 1, 0, 0, 1, 1, 1, 1, 1, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 1 },
        { 1, 1, 0, 0, 0, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 0, 1, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 1 },
        { 1, 0, 1, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 1 },
        { 1, 0, 1, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 1 },
        { 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 1, 1, 1, 1, 1, 0, 1 },
        { 1, 0, 1, 0, 1, 0, 1, 0, 1, 0, 0, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 1, 0, 0, 0, 1, 0, 1, 1, 1, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 1, 0, 1 },
        { 1, 0, 0, 1, 1, 0, 1, 1, 1, 1, 0, 1, 1, 1, 1, 0, 1 },
        { 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 1, 0, 1 },
        { 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 0, 1, 0, 1 },
        { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 3, 1 },
        { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 }
    };

    private static readonly Vector2Int[] CoinsL2 = new Vector2Int[]
    {
        new Vector2Int(1, 5), new Vector2Int(1, 10), new Vector2Int(3, 3),
        new Vector2Int(5, 7), new Vector2Int(7, 3),  new Vector2Int(9, 11),
        new Vector2Int(11, 7), new Vector2Int(13, 5), new Vector2Int(13, 13),
        new Vector2Int(15, 3)
    };

    private static readonly Vector2Int KeyL2 = new Vector2Int(7, 15);

    // =============================================================
    //  MENU COMMANDS
    // =============================================================
    [MenuItem("Tools/MazeRunner/Build Level 1", false, 1)]
    public static void BuildLevel1Menu()
    {
        BuildLevel1SceneInternal(true);
    }

    [MenuItem("Tools/MazeRunner/Build Level 2", false, 2)]
    public static void BuildLevel2Menu()
    {
        BuildLevel2SceneInternal(true);
    }

    [MenuItem("Tools/MazeRunner/Register All Scenes in Build Settings", false, 3)]
    public static void RegisterAllScenes()
    {
        EnsureScenesFolderExists();
        var scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true)
        };
        EditorBuildSettings.scenes = scenes;
        Debug.Log("[MazeRunner] Successfully registered Level1 and Level2 in Build Settings!");
        EditorUtility.DisplayDialog("Scenes Registered", "✅ Level 1 and Level 2 are registered in Build Settings!", "Great!");
    }

    // =============================================================
    //  BUILD LEVEL 1
    // =============================================================
    public static void BuildLevel1SceneInternal(bool showDialog)
    {
        if (showDialog && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        BuildCommonEnvironment(GridL1, CoinsL1, KeyL1, levelNumber: 1, countdown: 180f);

        string path = "Assets/Scenes/Level1.unity";
        EnsureScenesFolderExists();
        EditorSceneManager.SaveScene(scene, path);

        RegisterAllScenesInternal();

        if (showDialog && !Application.isBatchMode)
        {
            EditorUtility.DisplayDialog("Level 1 Ready!",
                "✅ Complete Level 1 Maze has been created!\n\n" +
                "Scene saved to: Assets/Scenes/Level1.unity\n" +
                "Press PLAY to test!", "Awesome!");
        }
    }

    // =============================================================
    //  BUILD LEVEL 2 (With Moving Traps!)
    // =============================================================
    public static void BuildLevel2SceneInternal(bool showDialog)
    {
        if (showDialog && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject player = BuildCommonEnvironment(GridL2, CoinsL2, KeyL2, levelNumber: 2, countdown: 210f);

        // Add 3 Moving Traps for Level 2
        Material trapMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/BombMaterial.mat");
        if (trapMat == null) trapMat = MakeMaterial("BombMaterial", new Color(0.14f, 0.14f, 0.16f));

        GameObject trapsParent = new GameObject("MovingTraps");

        // Trap 1: Row 1, horizontal movement
        CreateMovingTrap(trapsParent, "Trap_Row1", new Vector3(21f, 1f, 3f), Vector3.right, 8f, 2.8f, trapMat);

        // Trap 2: Col 1, vertical movement
        CreateMovingTrap(trapsParent, "Trap_Col1", new Vector3(3f, 1f, 24f), Vector3.forward, 8f, 2.5f, trapMat);

        // Trap 3: Row 15, horizontal movement near exit
        CreateMovingTrap(trapsParent, "Trap_Row15", new Vector3(18f, 1f, 45f), Vector3.right, 7f, 3.0f, trapMat);

        string path = "Assets/Scenes/Level2.unity";
        EnsureScenesFolderExists();
        EditorSceneManager.SaveScene(scene, path);

        RegisterAllScenesInternal();

        if (showDialog && !Application.isBatchMode)
        {
            EditorUtility.DisplayDialog("Level 2 Ready!",
                "✅ Complete Level 2 Maze has been created!\n\n" +
                "Features:\n" +
                "  • 17x17 Challenging Maze Grid\n" +
                "  • 3 Moving Hazard Traps with knockback\n" +
                "  • 10 Gold Collectible Coins\n" +
                "  • Hidden Glowing Key & Exit Door\n\n" +
                "Scene saved to: Assets/Scenes/Level2.unity\n" +
                "Press PLAY to test!", "Let's Go!");
        }
    }

    private static void RegisterAllScenesInternal()
    {
        var scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true)
        };
        EditorBuildSettings.scenes = scenes;
    }

    // =============================================================
    //  COMMON ENVIRONMENT BUILDER
    // =============================================================
    private static GameObject BuildCommonEnvironment(
        int[,] grid, Vector2Int[] coins, Vector2Int keyCell, int levelNumber, float countdown)
    {
        CreateDirectionalLight();

        // GameManager setup
        GameObject gmObj = new GameObject("GameManager");
        GameManager gm = gmObj.AddComponent<GameManager>();
        gm.currentLevel = levelNumber;
        gm.levelTimeSeconds = countdown;

        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        Vector3 startWorld = Vector3.zero;
        Vector3 exitWorld  = Vector3.zero;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] == 2) startWorld = CellToWorld(r, c);
                if (grid[r, c] == 3) exitWorld  = CellToWorld(r, c);
            }
        }

        // Green Ground
        float groundW = cols * CELL + 6f;
        float groundD = rows * CELL + 6f;
        Vector3 center = new Vector3((cols - 1) * CELL * 0.5f, 0f, (rows - 1) * CELL * 0.5f);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.position   = new Vector3(center.x, -0.25f, center.z);
        ground.transform.localScale = new Vector3(groundW, 0.5f, groundD);

        Material groundMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/GreenGroundMaterial.mat");
        if (groundMat == null) groundMat = MakeMaterial("GreenGroundMaterial", new Color(0.18f, 0.58f, 0.22f));
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;
        ground.GetComponent<Collider>().enabled = true;

        // Maze Walls
        Material wallMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/WallMaterial.mat");
        if (wallMat == null) wallMat = MakeMaterial("WallMaterial", new Color(0.25f, 0.38f, 0.52f));

        GameObject wallsParent = new GameObject("MazeWalls");

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                if (grid[r, c] != 1) continue;

                GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wall.name = "Wall_" + r + "_" + c;
                wall.transform.SetParent(wallsParent.transform);
                wall.transform.position   = new Vector3(c * CELL, WALL_H * 0.5f, r * CELL);
                wall.transform.localScale = new Vector3(CELL, WALL_H, CELL);
                wall.GetComponent<Renderer>().sharedMaterial = wallMat;
            }
        }

        // Start Pad
        GameObject startPad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        startPad.name = "StartMarker";
        startPad.transform.position   = new Vector3(startWorld.x, 0.05f, startWorld.z);
        startPad.transform.localScale = new Vector3(1.6f, 0.05f, 1.6f);
        startPad.GetComponent<Collider>().enabled = false;

        Material startMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/StartMaterial.mat");
        if (startMat == null) startMat = MakeMaterial("StartMaterial", new Color(0.15f, 0.85f, 0.35f));
        startPad.GetComponent<Renderer>().sharedMaterial = startMat;

        // Player Capsule
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag  = "Player";
        player.transform.position = new Vector3(startWorld.x, 1.1f, startWorld.z);

        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        CapsuleCollider cc = player.AddComponent<CapsuleCollider>();
        cc.height = 2f;
        cc.radius = 0.4f;

        Rigidbody rb = player.AddComponent<Rigidbody>();
        rb.mass                   = 1f;
        rb.useGravity             = true;
        rb.freezeRotation         = true;
        rb.constraints            = RigidbodyConstraints.FreezeRotationX
                                  | RigidbodyConstraints.FreezeRotationY
                                  | RigidbodyConstraints.FreezeRotationZ;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation          = RigidbodyInterpolation.Interpolate;

        player.AddComponent<PlayerController>();

        Material playerMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/PlayerMaterial.mat");
        if (playerMat == null) playerMat = MakeMaterial("PlayerMaterial", new Color(0.98f, 0.45f, 0.08f));
        player.GetComponent<Renderer>().sharedMaterial = playerMat;

        // Exit Door
        CreateExitDoor(exitWorld);

        // Coins
        Material coinMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/GoldCoinMaterial.mat");
        if (coinMat == null) coinMat = MakeMaterial("GoldCoinMaterial", new Color(1f, 0.82f, 0.12f));
        CreateCoins(coins, coinMat);

        // Glowing Key
        Material keyMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/GlowingKeyMaterial.mat");
        if (keyMat == null) keyMat = MakeMaterial("GlowingKeyMaterial", new Color(1f, 0.95f, 0.25f));
        Vector3 keyWorld = CellToWorld(keyCell.x, keyCell.y);
        CreateGlowingKey(new Vector3(keyWorld.x, 0.9f, keyWorld.z), keyMat);

        // Camera
        CreateCamera(center, player.transform);

        Selection.activeGameObject = player;
        return player;
    }

    private static void CreateMovingTrap(
        GameObject parent, string name, Vector3 pos, Vector3 dir, float dist, float speed, Material mat)
    {
        GameObject trap = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trap.name = name;
        trap.transform.SetParent(parent.transform);
        trap.transform.position   = pos;
        trap.transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);

        if (mat != null) trap.GetComponent<Renderer>().sharedMaterial = mat;

        // Configure as Trigger
        Collider c = trap.GetComponent<Collider>();
        if (c != null) c.isTrigger = true;

        // Add MovingTrap script
        MovingTrap mt = trap.AddComponent<MovingTrap>();
        mt.moveDirection  = dir;
        mt.patrolDistance = dist;
        mt.moveSpeed      = speed;
        mt.timePenalty    = 10f;
        mt.knockbackForce = 7f;

        // Red/Orange warning light
        GameObject lightObj = new GameObject("HazardLight");
        lightObj.transform.SetParent(trap.transform);
        lightObj.transform.localPosition = Vector3.zero;
        Light l = lightObj.AddComponent<Light>();
        l.type      = LightType.Point;
        l.color     = new Color(1f, 0.25f, 0.1f);
        l.intensity = 2.5f;
        l.range     = 4.5f;
    }

    private static Vector3 CellToWorld(int row, int col)
    {
        return new Vector3(col * CELL, 0f, row * CELL);
    }

    private static Material MakeMaterial(string name, Color color)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        string path = "Assets/Materials/" + name + ".mat";
        AssetDatabase.CreateAsset(mat, path);
        AssetDatabase.SaveAssets();
        return mat;
    }

    private static void CreateDirectionalLight()
    {
        GameObject lightObj = new GameObject("Directional Light");
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        Light light = lightObj.AddComponent<Light>();
        light.type      = LightType.Directional;
        light.color     = new Color(1f, 0.95f, 0.84f);
        light.intensity = 1.15f;
        light.shadows   = LightShadows.Soft;

        RenderSettings.ambientLight = new Color(0.35f, 0.38f, 0.42f);
    }

    private static void CreateExitDoor(Vector3 exitWorld)
    {
        Material doorMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ExitDoorMaterial.mat");
        if (doorMat == null) doorMat = MakeMaterial("ExitDoorMaterial", new Color(0.68f, 0.18f, 0.18f));

        Material exitPanelMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/ExitMaterial.mat");
        if (exitPanelMat == null) exitPanelMat = MakeMaterial("ExitMaterial", new Color(0.1f, 0.9f, 0.5f));

        GameObject door = new GameObject("ExitDoor");
        door.transform.position = new Vector3(exitWorld.x, 0f, exitWorld.z);

        MakeChild(door, "PillarLeft",  doorMat, PrimitiveType.Cube,
            new Vector3(-0.7f, WALL_H * 0.5f, 0f), new Vector3(0.4f, WALL_H, 0.4f));
        MakeChild(door, "PillarRight", doorMat, PrimitiveType.Cube,
            new Vector3(0.7f, WALL_H * 0.5f, 0f), new Vector3(0.4f, WALL_H, 0.4f));
        MakeChild(door, "Arch",        doorMat, PrimitiveType.Cube,
            new Vector3(0f, WALL_H - 0.2f, 0f), new Vector3(2f, 0.4f, 0.4f));

        GameObject panel = MakeChild(door, "ExitPanel", exitPanelMat, PrimitiveType.Cube,
            new Vector3(0f, WALL_H * 0.5f - 0.3f, 0f), new Vector3(1f, WALL_H - 0.5f, 0.15f));

        Object.DestroyImmediate(panel.GetComponent<BoxCollider>());
        BoxCollider trigger = panel.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size      = new Vector3(1.2f, WALL_H, 1.2f);

        panel.AddComponent<ExitDoor>();

        GameObject glowLight = new GameObject("DoorGlow");
        glowLight.transform.SetParent(door.transform);
        glowLight.transform.localPosition = new Vector3(0f, WALL_H + 0.5f, 0f);
        Light l = glowLight.AddComponent<Light>();
        l.type      = LightType.Point;
        l.color     = new Color(1f, 0.85f, 0.2f);
        l.intensity = 3f;
        l.range     = 7f;
    }

    private static GameObject MakeChild(
        GameObject parent, string name, Material mat,
        PrimitiveType shape, Vector3 localPos, Vector3 localScale)
    {
        GameObject obj = GameObject.CreatePrimitive(shape);
        obj.name = name;
        obj.transform.SetParent(parent.transform);
        obj.transform.localPosition = localPos;
        obj.transform.localScale    = localScale;

        if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
        return obj;
    }

    private static void CreateCoins(Vector2Int[] coinCells, Material coinMat)
    {
        GameObject coinsGroup = new GameObject("Coins");

        for (int i = 0; i < coinCells.Length; i++)
        {
            Vector3 pos = CellToWorld(coinCells[i].x, coinCells[i].y);

            GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coin.name = "Coin_" + (i + 1);
            coin.transform.SetParent(coinsGroup.transform);
            coin.transform.position   = new Vector3(pos.x, 0.75f, pos.z);
            coin.transform.localScale = new Vector3(0.65f, 0.08f, 0.65f);
            coin.transform.rotation   = Quaternion.Euler(90f, 0f, 0f);
            coin.GetComponent<Renderer>().sharedMaterial = coinMat;

            Object.DestroyImmediate(coin.GetComponent<Collider>());
            SphereCollider sc = coin.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius    = 0.6f;

            CollectibleItem item = coin.AddComponent<CollectibleItem>();
            item.itemType      = CollectibleItem.ItemType.Coin;
            item.rotationSpeed = 100f;
        }
    }

    private static void CreateGlowingKey(Vector3 position, Material keyMat)
    {
        GameObject key = new GameObject("GlowingKey");
        key.transform.position = position;

        MakeDecorChild(key, "KeyShaft", keyMat, PrimitiveType.Cube,
            new Vector3(0f, 0f, 0f), new Vector3(0.1f, 0.6f, 0.1f));
        MakeDecorChild(key, "KeyHead", keyMat, PrimitiveType.Cylinder,
            new Vector3(0f, 0.35f, 0f), new Vector3(0.3f, 0.05f, 0.3f));
        MakeDecorChild(key, "KeyTeeth", keyMat, PrimitiveType.Cube,
            new Vector3(0.1f, -0.18f, 0f), new Vector3(0.15f, 0.1f, 0.08f));

        GameObject glowObj = new GameObject("KeyGlow");
        glowObj.transform.SetParent(key.transform);
        glowObj.transform.localPosition = Vector3.zero;
        Light gl = glowObj.AddComponent<Light>();
        gl.type      = LightType.Point;
        gl.color     = new Color(1f, 0.95f, 0.2f);
        gl.intensity = 2.5f;
        gl.range     = 5f;

        SphereCollider trigger = key.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius    = 0.8f;

        CollectibleItem script = key.AddComponent<CollectibleItem>();
        script.itemType      = CollectibleItem.ItemType.Key;
        script.rotationSpeed = 80f;
    }

    private static void MakeDecorChild(
        GameObject parent, string name, Material mat,
        PrimitiveType shape, Vector3 localPos, Vector3 localScale)
    {
        GameObject obj = GameObject.CreatePrimitive(shape);
        obj.name = name;
        obj.transform.SetParent(parent.transform);
        obj.transform.localPosition = localPos;
        obj.transform.localScale    = localScale;

        if (mat != null) obj.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(obj.GetComponent<Collider>());
    }

    private static void CreateCamera(Vector3 mazeCenter, Transform playerTransform)
    {
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";

        Camera cam = camObj.AddComponent<Camera>();
        cam.fieldOfView   = 60f;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane  = 300f;

        camObj.AddComponent<AudioListener>();

        camObj.transform.position = new Vector3(mazeCenter.x, 34f, mazeCenter.z - 9f);
        camObj.transform.rotation = Quaternion.Euler(56f, 0f, 0f);

        ThirdPersonCamera follow = camObj.AddComponent<ThirdPersonCamera>();
        follow.target       = playerTransform;
        follow.offset       = new Vector3(0f, 6.5f, -7f);
        follow.smoothSpeed  = 10f;
        follow.lookAtOffset = new Vector3(0f, 1f, 0f);
    }

    private static void EnsureScenesFolderExists()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
            AssetDatabase.CreateFolder("Assets", "Scenes");

        if (!AssetDatabase.IsValidFolder("Assets/Materials"))
            AssetDatabase.CreateFolder("Assets", "Materials");
    }
}
#endif
