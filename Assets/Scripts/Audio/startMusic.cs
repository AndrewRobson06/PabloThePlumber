using UnityEngine;

public class startMusic : MonoBehaviour
{


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.Instance.ChangeMusic(AudioManager.SoundType.Music);


    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
