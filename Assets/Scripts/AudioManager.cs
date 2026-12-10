using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] int poolSize = 20;
    AudioSource[] audioSources;
    int currentSource = 0;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        audioSources = new AudioSource[poolSize];

        for (int i = 0; i < poolSize; i++)
        {
            audioSources[i] = gameObject.AddComponent<AudioSource>();
            audioSources[i].playOnAwake = false;
        }
    }

    public void PlaySound(
        AudioClip audioClip,
        float minPitch = 1f,
        float maxPitch = 1f)
    {
        if (audioClip == null)
        {
            Debug.LogWarning("Audio not set!");
            return;
        }

        AudioSource source = audioSources[currentSource];

        currentSource = (currentSource + 1) % poolSize;

        source.Stop();
        source.clip = audioClip;
        source.pitch = Random.Range(minPitch, maxPitch);
        source.Play();
    }
}