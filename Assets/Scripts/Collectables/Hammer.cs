using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Hammer : MonoBehaviour
{
    public bool hasHammer = false;

    public Image hammer;
    public Sprite collected;

    public Sprite notCollected;

    private void OnTriggerEnter(Collider other)
    {

        if (other.transform.tag == "Hammer")
        {
            hasHammer = true;
            AudioManager.Instance.Play(AudioManager.SoundType.Hammer);
            Debug.Log(hasHammer);
            Destroy(other.gameObject);

        }
    }

    private void Start()
    {

    }

    private void Update()
    {
        if (hasHammer == false)
        {
            hammer.sprite = notCollected;
        }

        else
        {
            hammer.sprite = collected;
        }
    }

    public void ImageChange()
    {

    }

}
