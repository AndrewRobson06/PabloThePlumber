using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Key : MonoBehaviour
{
    public bool hasKey = false;

    private void OnTriggerEnter(Collider other)
    {

        if (other.transform.tag == "Key")
        {
            hasKey = true;
            AudioManager.Instance.Play(AudioManager.SoundType.LockedDoor);
            Debug.Log(hasKey);
            Destroy(other.gameObject);

        }
    }

    private void Start()
    {

    }

}
