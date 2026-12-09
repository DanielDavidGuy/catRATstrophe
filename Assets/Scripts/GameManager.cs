using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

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

    public void TransitionTo(string sceneName, bool resetTimeScale)
    {
        StartCoroutine(TransitionCoroutine(sceneName, resetTimeScale));
    }

    protected IEnumerator TransitionCoroutine(string sceneName, bool resetTimeScale)
    {
        yield return PersistentUI.instance.FadeScreen(1f, 0.3f);
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(sceneName);
        if (resetTimeScale) Time.timeScale = 1f;
        yield return PersistentUI.instance.FadeScreen(0f, 0.3f);
    }
}
