using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PabloTeleport : MonoBehaviour
{
    [Header("Scene Destination")]
    [Tooltip("Exact scene name in File > Build Settings (e.g. SewerLevel2)")]
    public string nextSceneName = "SewerLevel2";

    [Tooltip("Optional delay before loading the next scene (e.g. for a door animation or sound)")]
    public float teleportDelay = 0f;

    [Header("Unlock State")]
    [Tooltip("Set to true from your door unlock script once unlocked with the key")]
    public bool isUnlocked = false;

    private bool playerInRange = false;
    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;

        if (isUnlocked && !isTeleporting)
        {
            StartCoroutine(TeleportAfterDelay());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    /// <summary>
    /// Call this from your existing door unlock script when Pablo unlocks the door.
    /// </summary>
    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;

        // Teleports immediately if Pablo is already standing in the doorway trigger when it unlocks
        if (isUnlocked && playerInRange && !isTeleporting)
        {
            StartCoroutine(TeleportAfterDelay());
        }
    }

    private IEnumerator TeleportAfterDelay()
    {
        isTeleporting = true;

        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogWarning($"[{name}] nextSceneName is empty. Assign the target scene in the Inspector.", this);
            isTeleporting = false;
            yield break;
        }

        if (teleportDelay > 0f)
        {
            yield return new WaitForSeconds(teleportDelay);
        }

        SceneManager.LoadScene(nextSceneName);
    }
}