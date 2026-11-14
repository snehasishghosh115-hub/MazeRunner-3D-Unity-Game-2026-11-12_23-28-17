using UnityEngine;

/// <summary>
/// MAZE RUNNER - ExitTrigger
/// Subclasses ExitDoor for backward compatibility with existing scenes and code.
/// All logic (checking GameManager.instance.hasKey, calling Win, "Find the key first!")
/// is implemented in ExitDoor.
/// </summary>
public class ExitTrigger : ExitDoor
{
}
