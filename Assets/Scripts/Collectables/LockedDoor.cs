using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class LockedDoor : MonoBehaviour
{
    //public bool hasPlunger = false;

    private Key key;

    void Start()
    {
        key = GetComponent<Key>();
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.transform.tag == "Locked Door" && key.hasKey == true)
        {

            AudioManager.Instance.Play(AudioManager.SoundType.LockedDoor);
            key.hasKey = false;

            PabloTeleport teleportDoor = other.GetComponentInParent<PabloTeleport>();
            if (teleportDoor != null)
            {
                teleportDoor.SetUnlocked(true);
            }
            Destroy(other.gameObject);
        }

    }
}