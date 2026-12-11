using UnityEngine;
using UnityEngine.InputSystem;

public class MainMenu : MonoBehaviour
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
            LevelFade.LoadLevel("Assets/Scenes/SewerLevel01.unity");
            enabled = false;
        }
    }
}
