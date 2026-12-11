using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelFade : MonoBehaviour
{
    private const float FadeSeconds = 0.4f;
    private static LevelFade activeFade;

    public static bool IsLoading => activeFade != null;

    public static void LoadLevel(string scenePath)
    {
        if (activeFade != null)
        {
            return;
        }

        GameObject screen = new GameObject("Loading Screen", typeof(RectTransform));
        DontDestroyOnLoad(screen);

        Canvas canvas = screen.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;

        Image blackBox = screen.AddComponent<Image>();
        blackBox.color = Color.clear;

        activeFade = screen.AddComponent<LevelFade>();
        activeFade.StartCoroutine(activeFade.SwitchScene(scenePath, blackBox));
    }

    IEnumerator SwitchScene(string scenePath, Image blackBox)
    {
        try
        {
            yield return FadeTo(blackBox, 1f);
            yield return SceneManager.LoadSceneAsync(scenePath);
            yield return null;
            yield return FadeTo(blackBox, 0f);
        }
        finally
        {
            Destroy(gameObject);
        }
    }

    IEnumerator FadeTo(Image blackBox, float targetAlpha)
    {
        Color color = blackBox.color;
        while (color.a != targetAlpha)
        {
            color.a = Mathf.MoveTowards(color.a, targetAlpha, Time.unscaledDeltaTime / FadeSeconds);
            blackBox.color = color;
            yield return null;
        }
    }
}
