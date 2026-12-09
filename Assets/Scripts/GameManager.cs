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

    // Update is called once per frame
    public IEnumerator TransitionTo(string sceneName)
    {
        yield return PersistentUI.instance.FadeScreen(1f, 0.3f);
        yield return new WaitForSecondsRealtime(1f);
        SceneManager.LoadScene(sceneName);
        yield return PersistentUI.instance.FadeScreen(0f, 0.3f);
    }
}
