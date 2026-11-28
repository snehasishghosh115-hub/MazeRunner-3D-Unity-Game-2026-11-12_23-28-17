# 🎮 MAZE RUNNER: THE ESCAPE CHALLENGE

> **Academic 3D Game Development Project**  
> **Course:** 3rd-Semester B.Tech Computer Science & Engineering  
> **Author:** Snehasish Ghosh  
> **Platform & Engine:** Unity 3D (C#) | Built-in Render Pipeline | New Input System  

---

## 📌 1. Project Overview

**MAZE RUNNER: THE ESCAPE CHALLENGE** is a 3D labyrinth puzzle and navigation game developed from scratch using Unity and C#. The player controls an avatar who must explore a maze, collect gold coins, retrieve a hidden golden key to unlock the exit portal, evade dynamic hazard traps, and escape before the countdown timer expires.

This project was developed to demonstrate core **Object-Oriented Programming (OOP)** principles, fundamental **Data Structures and Algorithms**, and **real-time 3D game physics** as part of university-level computer science coursework.

---

## 🌟 2. Key Features

- **Procedural & Static Maze Architecture:**
  - **Level 1 (15×15 Grid):** Introductory labyrinth designed to test navigation and key retrieval.
  - **Level 2 (17×17 Grid):** Advanced labyrinth featuring winding corridors, increased coin distribution, and moving hazard traps.
  - All mazes are algorithmically verified for solvability using **Breadth-First Search (BFS)** graph traversal.
- **Physics-Based Player Controller:**
  - Continuous collision detection and locked rotational axes via Unity's `Rigidbody` component, preventing wall clipping.
  - Direction-normalized WASD and Arrow-key input with smooth angular interpolation (`Quaternion.Slerp`).
  - Sprint mechanic (`LeftShift`) for rapid traversal.
- **Dynamic Third-Person Camera:**
  - Smooth follow using `Vector3.Lerp` inside `LateUpdate` to eliminate frame jitter.
  - Real-time `Physics.Raycast` wall collision avoidance to prevent the camera from clipping inside maze walls.
- **Interactive Gameplay Elements:**
  - **Gold Coins:** Metallic collectibles with continuous dual-axis rotation, sinusoidal floating animation (`Mathf.Sin`), and screen-space floating text (`+1 COIN!`).
  - **Glowing Key:** Hidden emissive key required to unlock the exit door.
  - **Exit Portal:** Multi-component door structure with trigger collider that enforces the key prerequisite.
  - **Moving Hazard Traps:** Dynamic obstacles patrolling corridors using `Mathf.PingPong` that apply physical knockback and timer penalties upon collision.
- **State & Data Management:**
  - **GameManager Singleton:** Centralized state coordinator managing Playing, Paused, Won, and Game Over states.
  - **Data Persistence (`PlayerPrefs`):** Automatically saves and displays personal best coin score and fastest escape time across sessions.
  - **Pause System:** In-game pause toggle (`ESC` / `P`) using `Time.timeScale` manipulation.

---

## 🕹️ 3. Controls & Hotkeys

| Key / Input | Action | Description |
| :--- | :--- | :--- |
| **`W` / `↑`** | Move Forward | Moves the player forward along the corridor. |
| **`S` / `↓`** | Move Backward | Moves the player backward. |
| **`A` / `←`** | Turn / Strafe Left | Turns and moves player left. |
| **`D` / `→`** | Turn / Strafe Right | Turns and moves player right. |
| **`Left Shift`** | Sprint | Accelerates movement speed by 1.4×. |
| **`Escape` / `P`** | Pause / Resume | Toggles the in-game pause menu. |
| **`R`** | Quick Restart | Reloads the active level upon victory or defeat. |

---

## 🏛️ 4. Technical Architecture & B.Tech CSE Viva Concepts

This project directly maps theoretical computer science concepts learned in the classroom to real-world software engineering:

### 1. Object-Oriented Programming (OOP)
- **Encapsulation:** 
  - `GameManager` exposes read-only properties with private setters (e.g., `TimeRemaining { get; private set; }`, `IsWon`, `IsPaused`), protecting internal state while allowing other scripts to query game status.
- **Inheritance & Polymorphism:**
  - `ExitTrigger` inherits from `ExitDoor`, allowing backward compatibility and shared trigger behaviors while supporting specialized overrides.
  - All game components inherit from Unity's base `MonoBehaviour` lifecycle (`Awake`, `Start`, `Update`, `FixedUpdate`, `LateUpdate`, `OnGUI`).
- **Single Responsibility Principle (SRP):**
  - Player movement is strictly handled by `PlayerController.cs`.
  - Camera tracking is isolated in `ThirdPersonCamera.cs`.
  - Level state and persistence reside exclusively in `GameManager.cs`.

### 2. Design Patterns
- **Singleton Pattern (`GameManager.Instance`):**
  - Guarantees exactly one instance of the game coordinator exists throughout runtime.
  - Prevents race conditions and duplicate coordinators through `Awake()` instance checking.

### 3. Data Structures & Discrete Mathematics
- **2D Grid Array (Matrix Representation):**
  - Mazes are modeled as 2D integer matrices (`int[,]`):
    - `1` = Solid Wall Cube
    - `0` = Walkable Corridor
    - `2` = Starting Spawn Coordinate
    - `3` = Exit Goal Coordinate
  - Cell coordinates are mapped to 3D Cartesian coordinates:  
    $$\text{World Position} = (c \times \text{CellSize},\; \text{Height} / 2,\; r \times \text{CellSize})$$
- **Graph Traversal & Solvability (Breadth-First Search - BFS):**
  - Every generated matrix is verified before build using a Queue-based BFS algorithm to guarantee the existence of a valid path from `(1,1)` to the exit `(n-2, n-2)`.

### 4. Mathematics & Trigonometry in Game Logic
- **Vector Normalization:**  
  $$\hat{v} = \frac{\vec{v}}{\|\vec{v}\|}$$  
  Prevents diagonal movement speed exploitation ($1.414\times$ speed glitch).
- **Periodic Oscillation:**  
  $$y(t) = y_0 + A \cdot \sin(\omega t)$$  
  Powers the smooth floating animation of coins and keys.
- **Linear & Spherical Interpolation:**  
  - `Vector3.Lerp` for camera lag smoothing.
  - `Quaternion.Slerp` for smooth player turning rotation without instant snapping.

### 5. Data Persistence
- **Unity `PlayerPrefs`:**
  - Utilizes persistent key-value storage (`PlayerPrefs.GetInt`, `PlayerPrefs.SetInt`) to store high scores and fastest times in the local registry/application data across game launches.

---

## 📂 5. Project Directory Structure

```text
MazeRunner/
├── Assets/
│   ├── Materials/
│   │   ├── BombMaterial.mat          # Charcoal metallic material with warning glow
│   │   ├── ExitDoorMaterial.mat      # Crimson door pillars & arch
│   │   ├── ExitMaterial.mat          # Luminous teal exit portal
│   │   ├── GlowingKeyMaterial.mat    # Emissive bright gold key
│   │   ├── GoldCoinMaterial.mat      # Metallic reflective coin
│   │   ├── GreenGroundMaterial.mat   # Grass green maze floor
│   │   ├── PlayerMaterial.mat        # High-visibility orange player capsule
│   │   ├── StartMaterial.mat         # Emerald green spawn pad
│   │   └── WallMaterial.mat          # Steel-blue slate walls
│   ├── Prefabs/
│   │   └── Player.prefab             # Pre-configured player asset
│   ├── Scenes/
│   │   ├── Level1.unity              # 15x15 introductory maze scene
│   │   └── Level2.unity              # 17x17 advanced maze scene with moving traps
│   └── Scripts/
│       ├── CollectibleItem.cs        # Collectible logic for coins and keys
│       ├── CollectionEffect.cs       # Screen-space floating visual feedback
│       ├── ExitDoor.cs               # Exit gate validation and win trigger
│       ├── ExitTrigger.cs            # Backward-compatible subclass of ExitDoor
│       ├── GameManager.cs            # Singleton state, timer, pause, high scores
│       ├── MazeGenerator.cs          # Runtime procedural maze generation
│       ├── MovingTrap.cs             # PingPong patrol hazard with knockback
│       ├── PlayerController.cs       # Rigidbody physics movement, sprint, HUD
│       ├── ThirdPersonCamera.cs      # Smooth camera follow with wall raycasting
│       └── Editor/
│           ├── Level1SetupWindow.cs  # Editor window helper
│           └── MazeSceneBuilder.cs   # Custom Unity Editor menu builder
├── ProjectSettings/                  # Project input, graphics, and build configuration
└── README.md                         # Academic documentation
```

---

## 🚀 6. How to Run and Build the Project

1. Open **Unity Hub** and add the project folder `/MazeRunner`.
2. Launch using **Unity 6000.6.7f1** (or compatible Unity 6 / 2022+ version).
3. In the Unity Project browser at the bottom, navigate to:
   - `Assets` ➔ `Scenes` ➔ Double-click **`Level1.unity`**.
4. Press the **Play (▶)** button at the top center of the editor.
5. *(Optional)* To regenerate the 3D environments from source, use the top menu bar:
   - **`Tools` ➔ `MazeRunner` ➔ `Build Level 1`**
   - **`Tools` ➔ `MazeRunner` ➔ `Build Level 2`**

---

## 🎓 7. Viva Voce Questions & Model Answers

### Q1: Why did you use `Rigidbody.MovePosition()` instead of `Transform.Translate()`?
> **Answer:** `Transform.Translate()` teleports the object coordinates directly, which can bypass colliders at higher speeds (known as *tunneling*). `Rigidbody.MovePosition()` integrates with the Unity PhysX engine, calculating velocity and continuous swept collision testing to ensure the player strictly collides with and slides against walls without clipping.

### Q2: What is the Singleton Pattern and why is it used in `GameManager`?
> **Answer:** The Singleton pattern ensures a class has only one instance throughout the entire application lifecycle and provides a global access point (`GameManager.Instance`). It prevents duplicate game state managers, avoids passing manager references between scenes, and centralizes scoring, timing, and win/loss states.

### Q3: How do you verify that the procedural maze is solvable?
> **Answer:** We represent the maze matrix as an unweighted graph where walkable cells `0` are vertices and adjacent open passages are edges. We run a Breadth-First Search (BFS) starting at coordinates $(1, 1)$ seeking destination $(N-2, N-2)$. Because BFS explores layer-by-layer using a FIFO queue, finding the exit proves the existence of a solvable path and gives the shortest path length.

### Q4: What is the difference between `Update()`, `FixedUpdate()`, and `LateUpdate()` in your project?
> **Answer:**
> - `Update()` runs once per visual frame (variable timestep) — used in `PlayerController` for immediate keyboard input capture.
> - `FixedUpdate()` runs on a reliable fixed physics timestep ($0.02\text{s}$) — used for `Rigidbody` movement calculations.
> - `LateUpdate()` runs after all `Update()` and physics cycles — used in `ThirdPersonCamera` so the camera calculates position after the player has finished moving, eliminating jitter.

### Q5: How is data saved across sessions?
> **Answer:** We use Unity's `PlayerPrefs` class, which serializes key-value pairs (integers and floats) into local non-volatile storage. When a level is completed, if the player's score or escape time beats the previous record, `PlayerPrefs.SetInt()` and `PlayerPrefs.Save()` commit the new record to disk.

---

## 📜 8. License & Academic Integrity

This project is created for educational and academic evaluation purposes.  
Developed as part of the B.Tech Computer Science & Engineering curriculum.
