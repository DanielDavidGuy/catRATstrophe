using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public List<float> times;
    public List<int> scores;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        times = new List<float>();
        scores = new List<int>();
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

    public void recordCurrentScore(float time, int score)
    {
        times.Add(time);
        scores.Add(score);
    }

    public float getLastTime()
    {
        if (times.Count == 0) return 0;
        return times[times.Count - 1];
    }

    public int getLastScore()
    {
        if (scores.Count == 0) return 0;
        return scores[scores.Count - 1];
    }
}
