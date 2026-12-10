using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cinematic : MonoBehaviour
{
    [SerializeField] Sprite[] frames;
    [SerializeField] SpriteRenderer rendererA;
    [SerializeField] SpriteRenderer rendererB;
    [SerializeField] float frameFadeTime;
    [SerializeField] float frameDuration;
    protected AudioSource audioSource;
    PlayerInput input;
    InputAction continueAction;
    Coroutine coroutine;

    void Awake()
    {
        input = new PlayerInput();
        continueAction = input.Player.Mine;
    }

    void OnEnable()
    {
        input.Player.Enable();
    }

    void OnDisable()
    {
        input.Player.Disable();
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        coroutine = StartCoroutine(PlayCinematic());
    }

    void Update()
    {
        if (continueAction.WasPerformedThisFrame() && coroutine != null)
        {
            Debug.Log("Pressed!");
            StopAllCoroutines();
            EndCinematic();
        }
    }

    IEnumerator PlayCinematic()
    {
        SpriteRenderer currentRenderer = rendererA;
        SpriteRenderer nextRenderer = rendererB;

        currentRenderer.sprite = frames[0];
        yield return FadeIn(currentRenderer, frameFadeTime);
        yield return new WaitForSeconds(frameDuration);

        for (int i = 1; i < frames.Length; i++)
        {

            nextRenderer.sprite = frames[i];

            yield return Crossfade(currentRenderer, nextRenderer, frameFadeTime);

            SpriteRenderer temp = currentRenderer;
            currentRenderer = nextRenderer;
            nextRenderer = temp;

            yield return new WaitForSeconds(frameDuration);
        }

        EndCinematic();
    }

    IEnumerator FadeIn(SpriteRenderer renderer, float duration)
    {
        yield return Fade(renderer, 0f, 1f, duration);
    }

    IEnumerator Crossfade(SpriteRenderer rendererFrom, SpriteRenderer rendererTo, float duration)
    {
        Coroutine fadeOut = StartCoroutine(Fade(rendererFrom, 1f, 0f, duration));
        Coroutine fadeIn = StartCoroutine(Fade(rendererTo, 0f, 1f, duration));

        yield return fadeOut;
        yield return fadeIn;
    }
    
    IEnumerator Fade(SpriteRenderer renderer, float startAlpha, float endAlpha, float duration)
    {
        Color color = renderer.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
            renderer.color = color;

            yield return null;
        }

        color.a = endAlpha;
        renderer.color = color;
    }

    public IEnumerator FadeMusic(float targetVolume, float smoothTime)
    {
        float velocity = 0f;

        while (Mathf.Abs(audioSource.volume - targetVolume) > 0.01f)
        {
            audioSource.volume = Mathf.SmoothDamp(
                audioSource.volume,
                targetVolume,
                ref velocity,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );
            yield return null;
        }

        audioSource.volume = targetVolume;
    }

    void EndCinematic()
    {
        StartCoroutine(FadeMusic(0f, 1f));
        GameManager.instance.TransitionTo("GridTest", false);
    }
}
