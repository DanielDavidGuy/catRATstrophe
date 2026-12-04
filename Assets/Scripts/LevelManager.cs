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

    void Start()
    {
        initialTime = Time.time;
    }

    void Update()
    {
        gameTime = Time.time - initialTime;
        if (gameTime - lastEnemySpawnTime > enemySpawnTime) {
            EnemySpawner randomEnemySpawner = spawnerReference.Keys.ElementAt(Random.Range(0, spawnerReference.Count));
            randomSpawner.SpawnRandom(randomEnemySpawner, true);
            lastEnemySpawnTime = gameTime;
        }

        if (gameTime - lastResourceSpawnTime > resourceSpawnTime) {
            Resource randomResource = resourceReference.Keys.ElementAt(Random.Range(0, resourceReference.Count));
            randomSpawner.SpawnRandom(randomResource, false);
            lastResourceSpawnTime = gameTime;
        }
    }
}
