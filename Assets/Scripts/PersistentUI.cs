using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PersistentUI : MonoBehaviour
{
    public static PersistentUI instance;
    [SerializeField] protected RawImage screenCover;
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public IEnumerator FadeScreen(float targetAlpha, float smoothTime)
    {
        float velocity = 0f;
        Color coverColor = screenCover.color;

        while (Mathf.Abs(coverColor.a - targetAlpha) > 0.01f)
        {
            coverColor.a = Mathf.SmoothDamp(
                coverColor.a,
                targetAlpha,
                ref velocity,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );

            screenCover.color = coverColor;

            yield return null;
        }

        coverColor.a = targetAlpha;
        screenCover.color = coverColor;
    }
}
