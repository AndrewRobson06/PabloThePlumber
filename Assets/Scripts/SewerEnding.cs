using UnityEngine;
using UnityEngine.InputSystem;

public class SewerEnding : MonoBehaviour
{
    private bool clicked;

    void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame)
        {
            clicked = true;
        }

        if (clicked && !LevelFade.IsLoading)
        {
            LevelFade.LoadLevel("Assets/Scenes/SewerLevel07.unity");
            enabled = false;
        }
    }
}
