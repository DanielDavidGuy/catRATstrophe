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
    private int currentScore = 1;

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
        if (gameTime - lastEnemySpawnTime > enemySpawnTime) spawnStuff<EnemySpawner>(spawnersByScore, ref lastEnemySpawnTime, true, true);
        if (gameTime - lastResourceSpawnTime > resourceSpawnTime) spawnStuff<Resource>(resourcesByScore, ref lastResourceSpawnTime, false);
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

    void spawnStuff<T>(Dictionary<int, List<T>> scoreDict, ref float lastSpawnTime, bool useWRand, bool onBoundary=false) where T : LevelElement
    {
        int pointsSpawned = 0;
        while (pointsSpawned < currentScore) {
            int scoreToSpawn = useWRand
                ? GetWRandPoints(scoreDict.Keys.ToArray(), currentScore - pointsSpawned)
                : GetRandPoints(scoreDict.Keys.ToArray(), currentScore - pointsSpawned);
            List<T> options = scoreDict[scoreToSpawn];
            T randomToSpawn = options[UnityEngine.Random.Range(0, options.Count)];
            randomSpawner.SpawnRandom(randomToSpawn, onBoundary);
            pointsSpawned += scoreToSpawn;
        }
        lastSpawnTime = gameTime;
    }

    int calculateCurrentScore()
    {
        return (int) Math.Pow(2f, Math.Floor(gameTime / 30));
    }
}
