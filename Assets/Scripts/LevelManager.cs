using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    private float initialTime;
    public static float gameTime;
    public static LevelManager instance;
    [SerializeField] RandomSpawner randomSpawner;
    [SerializeField] Dictionary<EnemySpawner, int> spawnerReference;
    [SerializeField] Dictionary<Resource, int> resourceReference;
    [SerializeField] protected float enemySpawnTime, resourceSpawnTime;
    [SerializeField] protected AudioSource backgroundMusic;
    [SerializeField] protected RawImage screenCover;
    private float lastEnemySpawnTime, lastResourceSpawnTime;
    private Dictionary<int, List<EnemySpawner>> spawnersByScore = new Dictionary<int, List<EnemySpawner>>();
    private Dictionary<int, List<Resource>> resourcesByScore = new Dictionary<int, List<Resource>>();
    public int currentScore = 1;
    public static bool gameOn;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        initialTime = Time.time;
        gameOn = true;
        GroupDictionary<EnemySpawner>(spawnerReference, spawnersByScore);
        GroupDictionary<Resource>(resourceReference, resourcesByScore);
    }

    void FixedUpdate()
    {
        gameTime = Time.time - initialTime;
        currentScore = calculateCurrentScore();
        PlayerMovement.instance.scaleSpeed(1 + gameTime * 0.005f);
        if (gameTime - lastEnemySpawnTime > enemySpawnTime) spawnStuff<EnemySpawner>(spawnersByScore, ref lastEnemySpawnTime, true, 10, true);
        if (gameTime - lastResourceSpawnTime > resourceSpawnTime) spawnStuff<Resource>(resourcesByScore, ref lastResourceSpawnTime, false, 3);
    }

    void GroupDictionary<T>(Dictionary<T, int> reference, Dictionary<int, List<T>> output)
    {
        foreach (var entry in reference)
        {
            if (!output.TryGetValue(entry.Value, out var list))
            {
                list = new List<T>();
                output[entry.Value] = list;
            }

            list.Add(entry.Key);
        }
    }

    int GetWRandPoints(int[] weights, int maxWeight)
    {
        List<int> validWeights = weights.Where(w => w > 0 && w <= maxWeight).ToList();

        int totalWeight = validWeights.Sum();
        if (totalWeight == 0) return -1;

        int randomNumber = UnityEngine.Random.Range(0, totalWeight);

        foreach (int weight in validWeights)
        {
            randomNumber -= weight;
            if (randomNumber < 0) return weight;
        }

        return -1;
    }

    int GetRandPoints(int[] nums, int maxNum)
    {
        List<int> validWeights = nums.Where(w => w > 0 && w <= maxNum).ToList();
        int length = validWeights.Count;
        if (length == 0) return -1;
        return validWeights[UnityEngine.Random.Range(0, length)];
    }

    void spawnStuff<T>(Dictionary<int, List<T>> scoreDict, ref float lastSpawnTime, bool useWRand, int maxSpawns, bool onBoundary=false) where T : LevelElement
    {
        int pointsSpawned = 0;
        int spawns = 0;
        while (pointsSpawned < currentScore && spawns < maxSpawns) {
            int scoreToSpawn = useWRand
                ? GetWRandPoints(scoreDict.Keys.ToArray(), currentScore - pointsSpawned)
                : GetRandPoints(scoreDict.Keys.ToArray(), currentScore - pointsSpawned);
            List<T> options = scoreDict[scoreToSpawn];
            T randomToSpawn = options[UnityEngine.Random.Range(0, options.Count)];
            randomSpawner.SpawnRandom(randomToSpawn, onBoundary);
            pointsSpawned += scoreToSpawn;
            spawns++;
        }
        lastSpawnTime = gameTime;
    }

    int calculateCurrentScore()
    {
        float maxScore = Mathf.Pow(2f, gameTime / 30f);

        float phase = 2f * Mathf.PI / 0.1f * 
                    Mathf.Log(1f + 0.1f * gameTime / 10f);

        float oscillation = 0.5f + 0.5f * Mathf.Sin(phase);

        return (int)Math.Ceiling(maxScore * oscillation);
    }

    public IEnumerator EndGame()
    {
        Debug.Log("Food bowl died.");
        Time.timeScale = 0f;
        Coroutine zoom = StartCoroutine(ZoomIn(2f, 0.3f));
        Coroutine fadeMusic = StartCoroutine(FadeMusic(0f, 0.3f));
        yield return zoom;
        yield return fadeMusic;
        yield return new WaitForSecondsRealtime(1f);
        FoodBowl.instance.Explode();
        yield return new WaitForSecondsRealtime(2f);
        Coroutine fadeScreen = StartCoroutine(FadeScreen(1f, 0.3f));
        yield return fadeScreen;
    }

    public IEnumerator ZoomIn(float targetSize, float smoothTime)
    {
        float currentVelocity = 0f;

        while (Mathf.Abs(Camera.main.orthographicSize - targetSize) > 0.01f)
        {
            Camera.main.orthographicSize = Mathf.SmoothDamp(
                Camera.main.orthographicSize,
                targetSize,
                ref currentVelocity,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );
            yield return null;
        }

        Camera.main.orthographicSize = targetSize;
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

    public IEnumerator FadeScreen(float targetAlpha, float smoothTime)
    {
        float velocity = 0f;
        Color coverColor = screenCover.color;

        while (Mathf.Abs(coverColor.a - targetAlpha) > 0.01f)
        {
            coverColor.a = Mathf.SmoothDamp(
                coverColor.a,
                targetAlpha,
                ref velocity,
                smoothTime,
                Mathf.Infinity,
                Time.unscaledDeltaTime
            );

            screenCover.color = coverColor;

            yield return null;
        }

        coverColor.a = targetAlpha;
        screenCover.color = coverColor;
    }
}
