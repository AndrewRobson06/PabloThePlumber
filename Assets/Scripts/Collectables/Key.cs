using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Key : MonoBehaviour
{
    public bool hasKey = false;

    public Image key;
    public Sprite collected;

    public Sprite notCollected;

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

    private void Update()
    {
        if (hasKey == false)
        {
            key.sprite = notCollected;
        }

        else
        {
            key.sprite = collected;
        }
    }

    public void ImageChange()
    {

    }

}
