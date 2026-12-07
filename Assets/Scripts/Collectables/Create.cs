using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class Create : MonoBehaviour
{
    //public bool hasPlunger = false;

    private Hammer hammer;

    void Start()
    {
        hammer = GetComponent<Hammer>();
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.transform.tag == "Create" && hammer.hasHammer == true)
        {

            AudioManager.Instance.Play(AudioManager.SoundType.Create);
            Destroy(other.gameObject);
        }

    }
}