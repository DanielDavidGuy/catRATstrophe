using System.Collections;
using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] CanvasGroup currentCanvas;
    [SerializeField] protected AudioSource backgroundMusic;
    public void LoadScene(string sceneName)
    {
        GameManager.instance.TransitionTo(sceneName, false);
        StartCoroutine(FadeMusic(0f, 0.3f));
    }

    public void ToggleCanvasGroup(CanvasGroup newCanvas)
    {
        currentCanvas.alpha = 0f;
        currentCanvas.interactable = false;
        currentCanvas.blocksRaycasts = false;
        newCanvas.alpha = 1f;
        newCanvas.interactable = true;
        newCanvas.blocksRaycasts = true;
        currentCanvas = newCanvas;
    }

    public IEnumerator FadeMusic(float targetVolume, float smoothTime)
    {
        float velocity = 0f;

        while (Mathf.Abs(backgroundMusic.volume - targetVolume) > 0.01f)
        {
            backgroundMusic.volume = Mathf.SmoothDamp(
                backgroundMusic.volume,
                targetVolume,
                ref velocity,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );
            yield return null;
        }

        backgroundMusic.volume = targetVolume;
    }
}
