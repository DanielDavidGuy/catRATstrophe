using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    private float initialTime;
    public static float gameTime;
    [SerializeField] RandomSpawner randomSpawner;
    [SerializeField] Dictionary<EnemySpawner, int> spawnerReference;
    [SerializeField] Dictionary<Resource, int> resourceReference;
    [SerializeField] protected float enemySpawnTime, resourceSpawnTime;
    private float lastEnemySpawnTime, lastResourceSpawnTime;
    private Dictionary<int, List<EnemySpawner>> spawnersByScore = new Dictionary<int, List<EnemySpawner>>();
    private Dictionary<int, List<Resource>> resourcesByScore = new Dictionary<int, List<Resource>>();
    public int currentScore = 1;

    void Start()
    {
        initialTime = Time.time;
        GroupDictionary<EnemySpawner>(spawnerReference, spawnersByScore);
        GroupDictionary<Resource>(resourceReference, resourcesByScore);
    }

    void Update()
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
}
