using UnityEngine;

public class AudioHelper
{
    public static void PlaySoundWithRandomizedPitch(
        AudioSource audioSource,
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
        soundObject.transform.position = audioSource.transform.position;

        AudioSource tempSource = soundObject.AddComponent<AudioSource>();

        tempSource.clip = audioClip;
        tempSource.pitch = Random.Range(minPitch, maxPitch);
        tempSource.volume = audioSource.volume;
        tempSource.spatialBlend = audioSource.spatialBlend;
        tempSource.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;

        tempSource.Play();

        Object.Destroy(soundObject, audioClip.length / Mathf.Abs(tempSource.pitch));
    }
}