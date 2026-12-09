using System.Collections;
using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] protected AudioSource backgroundMusic;
    public void LoadScene(string sceneName)
    {
        GameManager.instance.TransitionTo(sceneName, false);
        StartCoroutine(FadeMusic(0f, 0.3f));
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
