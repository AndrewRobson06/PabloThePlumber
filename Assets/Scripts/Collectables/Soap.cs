using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Soap : MonoBehaviour
{

    private void Start()
    {
        Health = GetComponent<PabloHealth>();
    }
    private PabloHealth Health;
    private void OnTriggerEnter(Collider other)
    {

        if (other.transform.tag == "Soap")
        {
            if (Health != null)
            {
                Health.Heal(2);
            }
            AudioManager.Instance.Play(AudioManager.SoundType.Soap);
            Destroy(other.gameObject);
        }
    }

}
