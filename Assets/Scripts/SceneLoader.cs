using UnityEngine;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Debug.Log("Click!");
        StartCoroutine(GameManager.instance.TransitionTo(sceneName));
    }
}
