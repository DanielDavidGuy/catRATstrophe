using UnityEngine;

public class AudioHelper
{
    public static void PlaySoundWithRandomizedPitch(
        AudioClip audioClip,
        float minPitch = 1.0f,
        float maxPitch = 1.0f)
    {
        if (audioClip == null)
        {
            Debug.LogWarning("Audio not set!");
            return;
        }
        GameObject soundObject = new GameObject("Temporary AudioSource");
        soundObject.transform.position = new Vector2(0, 0);

        AudioSource tempSource = soundObject.AddComponent<AudioSource>();

        tempSource.clip = audioClip;
        tempSource.pitch = Random.Range(minPitch, maxPitch);

        tempSource.Play();

        Object.Destroy(soundObject, audioClip.length / Mathf.Abs(tempSource.pitch));
    }
}