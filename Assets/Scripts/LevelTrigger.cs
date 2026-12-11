using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Rigidbody))]
public class LevelTrigger : MonoBehaviour
{
    [Range(1, 7)] public int level = 1;

    void OnTriggerEnter(Collider other)
    {
        if (!isActiveAndEnabled || other.GetComponent<PabloMovement>() == null)
        {
            return;
        }

        switch (level)
        {
            case 1:
                LoadLevel(1);
                break;
            case 2:
                LoadLevel(2);
                break;
            case 3:
                LoadLevel(3);
                break;
            case 4:
                LoadLevel(4);
                break;
            case 5:
                LoadLevel(5);
                break;
            case 6:
                LoadLevel(6);
                break;
            case 7:
                LoadLevel(7);
                break;
            default:
                break;
        }
    }

    void LoadLevel(int levelNumber)
    {
        string scenePath = "Assets/Scenes/SewerLevel0" + levelNumber + ".unity";

        LevelFade.LoadLevel(scenePath);
    }
}
