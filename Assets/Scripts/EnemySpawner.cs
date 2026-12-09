using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : LevelElement
{
    [SerializeField] private Enemy2D enemyPrefab;
    [SerializeField] private float spawnTime, spawnTimeVariance, lifetime;
    [SerializeField] private bool canSpawn;
    
    void Start()
    {
        StartCoroutine(DespawnAfterTime());
    }

    void FixedUpdate()
    {
        if (canSpawn)
            StartCoroutine(Spawn(Vector2.up));
    }

    protected virtual IEnumerator Spawn(Vector2 spawnDirection)
    {
        canSpawn = false;
        float nextSpawnTime = spawnTime + Random.Range(spawnTime - spawnTimeVariance, spawnTime + spawnTimeVariance);

        if (!TryGetRoute(out List<Waypoint> waypoints, out GameObject baseObject))
        {
            yield return new WaitForSeconds(nextSpawnTime);
            canSpawn = true;
            yield break;
        }

        Enemy2D newEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        newEnemy.setDirection(spawnDirection);
        newEnemy.ClearTargets();

        newEnemy.PushTarget(baseObject);
        for (int i = waypoints.Count - 1; i >= 0; i--)
            newEnemy.PushTarget(waypoints[i].gameObject);

        yield return new WaitForSeconds(nextSpawnTime);
        canSpawn = true;
    }

    private bool TryGetRoute(out List<Waypoint> waypoints, out GameObject baseObject)
    {
        waypoints = new List<Waypoint>();
        baseObject = GameObject.FindGameObjectWithTag("Base");

        if (enemyPrefab == null)
        {
            Debug.LogError("Enemy prefab is not assigned.", this);
            return false;
        }

        if (baseObject == null)
        {
            Debug.LogError("No GameObject with the Base tag was found.", this);
            return false;
        }

        Waypoint startWaypoint = FindNearbyWaypoint();
        if (startWaypoint == null)
            return true;

        HashSet<Waypoint> visited = new HashSet<Waypoint>();
        Waypoint waypoint = startWaypoint;
        while (waypoint != null)
        {
            if (!waypoint.CompareTag("Waypoint"))
            {
                Debug.LogError($"{waypoint.name} must use the Waypoint tag.", waypoint);
                return false;
            }

            if (!visited.Add(waypoint))
            {
                Debug.LogError($"Waypoint route contains a cycle at {waypoint.name}.", waypoint);
                return false;
            }

            waypoints.Add(waypoint);
            waypoint = waypoint.NextWaypoint;
        }

        return true;
    }

    private Waypoint FindNearbyWaypoint()
    {
        GameObject[] waypointObjects = GameObject.FindGameObjectsWithTag("Waypoint");
        Waypoint closestWaypoint = null;
        float closestDistanceSquared = 1f;
        Vector3 spawnerPosition = transform.position;

        foreach (GameObject waypointObject in waypointObjects)
        {
            Waypoint waypoint = waypointObject.GetComponent<Waypoint>();
            if (waypoint == null)
                continue;

            float distanceSquared = (waypoint.transform.position - spawnerPosition).sqrMagnitude;
            if (distanceSquared <= closestDistanceSquared)
            {
                closestWaypoint = waypoint;
                closestDistanceSquared = distanceSquared;
            }
        }

        return closestWaypoint;
    }

    private IEnumerator DespawnAfterTime()
    {
        yield return new WaitForSeconds(lifetime);
		ParticleHelper.playParticle(placeParticlePrefab, transform.position, placeParticleColor);
        Destroy(gameObject);
    }
}