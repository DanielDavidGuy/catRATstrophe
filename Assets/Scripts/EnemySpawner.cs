using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : LevelElement
{
    [SerializeField] private Enemy2D enemyPrefab;
    [SerializeField] private Waypoint waypointPrefab;
    [SerializeField] private Sprite pathStraightSprite;
    [SerializeField] private Sprite pathDiagonalSprite;
    [SerializeField] private float pathWidth = 0.4f;
    [SerializeField, Range(0f, 1.0f)] private float pathAlpha = 0.5f;
    [SerializeField] private float pathRevealFadeDuration = 0.3f;
    [SerializeField] private float pathFadeDelay = 2f;
    [SerializeField] private float pathFadeDuration = 1.5f;
    [SerializeField] private float pathFadeStagger = 0.25f;
    [SerializeField] private float spawnTime, spawnTimeVariance, lifetime;
    [SerializeField] private bool canSpawn;
    private Waypoint routeStartWaypoint;
    private PathSegmentVisual spawnerPathVisual;
    private bool routeVisualsCreated;
    
    void Start()
    {
        CreateRoute();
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

        bool isPioneer = !routeVisualsCreated;
        EnsurePathVisuals(waypoints, baseObject);
        if (isPioneer)
            newEnemy.SetPioneerPathVisuals(GetPathVisuals(waypoints));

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

        if (routeStartWaypoint == null)
            return true;

        HashSet<Waypoint> visited = new HashSet<Waypoint>();
        Waypoint waypoint = routeStartWaypoint;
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

    private void EnsurePathVisuals(List<Waypoint> waypoints, GameObject baseObject)
    {
        if (pathStraightSprite == null || pathDiagonalSprite == null)
        {
            Debug.LogError("Both path sprites must be assigned.", this);
            return;
        }

        Pathfinder pathfinder = FindAnyObjectByType<Pathfinder>();
        if (pathfinder == null)
        {
            Debug.LogError("No Pathfinder was found while creating route visuals.", this);
            return;
        }

        int sortingLayerId = SortingLayer.NameToID("Tiles");
        int sortingOrder = 1;

        if (!routeVisualsCreated)
        {
            Vector3 firstTarget = waypoints.Count > 0
                ? waypoints[0].transform.position
                : baseObject.transform.position;
            List<Vector3> path = pathfinder.FindPath(transform.position, firstTarget);
            if (path == null)
            {
                Debug.LogWarning("No path found for the spawner route visual.", this);
                routeVisualsCreated = true;
                return;
            }

            spawnerPathVisual = PathSegmentVisual.Create(
                path,
                pathStraightSprite,
                pathDiagonalSprite,
                pathWidth,
                sortingLayerId,
                sortingOrder,
                pathAlpha,
                pathRevealFadeDuration);
            if (spawnerPathVisual != null && waypoints.Count > 0)
                spawnerPathVisual.SetDestinationWaypoint(waypoints[0]);
            routeVisualsCreated = true;
        }

        for (int i = 0; i < waypoints.Count; i++)
        {
            Vector3 endPosition = i + 1 < waypoints.Count
                ? waypoints[i + 1].transform.position
                : baseObject.transform.position;
            List<Vector3> path = pathfinder.FindPath(waypoints[i].transform.position, endPosition);
            if (path == null)
            {
                Debug.LogWarning($"No path found for waypoint route visual from {waypoints[i].name}.", waypoints[i]);
                continue;
            }

            waypoints[i].EnsurePathVisual(
                path,
                endPosition,
                i + 1 < waypoints.Count ? waypoints[i + 1] : null,
                pathStraightSprite,
                pathDiagonalSprite,
                pathWidth,
                sortingLayerId,
                sortingOrder,
                pathAlpha,
                pathRevealFadeDuration,
                pathFadeDelay,
                pathFadeDuration,
                pathFadeStagger);
        }
    }

    private List<PathSegmentVisual> GetPathVisuals(List<Waypoint> waypoints)
    {
        List<PathSegmentVisual> visuals = new List<PathSegmentVisual>(waypoints.Count + 1);
        if (spawnerPathVisual != null)
            visuals.Add(spawnerPathVisual);

        foreach (Waypoint waypoint in waypoints)
        {
            if (waypoint.PathVisual != null)
                visuals.Add(waypoint.PathVisual);
        }

        return visuals;
    }

    private void CreateRoute()
    {
        GameObject baseObject = GameObject.FindGameObjectWithTag("Base");
        if (baseObject == null)
        {
            Debug.LogError("No GameObject with the Base tag was found.", this);
            return;
        }

        Waypoint nearbyWaypoint = FindNearbyWaypoint(Random.Range(0f, 20f));
        Vector3 destination = nearbyWaypoint != null
            ? nearbyWaypoint.transform.position
            : baseObject.transform.position;
        int waypointCount = nearbyWaypoint != null
            ? Random.Range(1, 3)
            : Random.Range(2, 4);

        if (waypointPrefab == null)
        {
            Debug.LogError("Waypoint prefab is not assigned.", this);
            return;
        }

        GridManager grid = FindAnyObjectByType<GridManager>();
        if (grid == null)
        {
            Debug.LogError("No GridManager was found while creating a waypoint route.", this);
            return;
        }

        List<Vector3> walkablePositions = GetWalkablePositions(grid);
        if (walkablePositions.Count == 0)
        {
            Debug.LogError("No walkable tiles were found while creating a waypoint route.", this);
            return;
        }

        Vector3 startPosition = transform.position;
        Vector2 direction = ((Vector2)destination - (Vector2)startPosition).normalized;
        if (direction.sqrMagnitude < 0.001f)
            direction = Random.insideUnitCircle.normalized;

        Vector2 perpendicular = new Vector2(-direction.y, direction.x);
        Waypoint previousWaypoint = null;
        bool connectedToExistingRoute = false;

        for (int i = 0; i < waypointCount; i++)
        {
            float progress = (i + 1f) / (waypointCount + 1f);
            float side = (i % 2 == 0 ? 1f : -1f) * Random.Range(1.25f, 2.5f);
            float forwardOffset = Random.Range(-0.75f, 0.75f);
            Vector3 position = Vector2.Lerp(startPosition, destination, progress)
                + perpendicular * side
                + direction * forwardOffset;
            position = FindClosestWalkablePosition(position, grid, walkablePositions);

            Waypoint waypoint = FindNearbyWaypoint(position, 1.5f);
            if (waypoint != null)
            {
                if (previousWaypoint == null)
                {
                    routeStartWaypoint = waypoint;
                }
                else if (WouldCreateCycle(previousWaypoint, waypoint))
                {
                    break;
                }
                else
                {
                    previousWaypoint.SetNextWaypoint(waypoint);
                    previousWaypoint = waypoint;
                }

                connectedToExistingRoute = true;
                break;
            }

            waypoint = Instantiate(waypointPrefab, position, Quaternion.identity);
            if (previousWaypoint == null)
                routeStartWaypoint = waypoint;
            else
                previousWaypoint.SetNextWaypoint(waypoint);

            previousWaypoint = waypoint;
        }

        if (nearbyWaypoint != null &&
            !connectedToExistingRoute &&
            previousWaypoint != null &&
            previousWaypoint != nearbyWaypoint &&
            !WouldCreateCycle(previousWaypoint, nearbyWaypoint))
            previousWaypoint.SetNextWaypoint(nearbyWaypoint);

        if (routeStartWaypoint != null)
            routeStartWaypoint.AddReference();
    }

    private Waypoint FindNearbyWaypoint(float threshold)
    {
        return FindNearbyWaypoint(transform.position, threshold);
    }

    private Waypoint FindNearbyWaypoint(Vector3 position, float threshold)
    {
        GameObject[] waypointObjects = GameObject.FindGameObjectsWithTag("Waypoint");
        Waypoint closestWaypoint = null;
        float closestDistanceSquared = threshold * threshold;

        foreach (GameObject waypointObject in waypointObjects)
        {
            Waypoint waypoint = waypointObject.GetComponent<Waypoint>();
            if (waypoint == null)
                continue;

            float distanceSquared = (waypoint.transform.position - position).sqrMagnitude;
            if (distanceSquared < closestDistanceSquared)
            {
                closestWaypoint = waypoint;
                closestDistanceSquared = distanceSquared;
            }
        }

        return closestWaypoint;
    }

    private bool WouldCreateCycle(Waypoint source, Waypoint target)
    {
        HashSet<Waypoint> visited = new HashSet<Waypoint>();
        Waypoint waypoint = target;
        while (waypoint != null && visited.Add(waypoint))
        {
            if (waypoint == source)
                return true;

            waypoint = waypoint.NextWaypoint;
        }

        return waypoint != null;
    }

    private List<Vector3> GetWalkablePositions(GridManager grid)
    {
        List<Vector3> positions = new List<Vector3>();

        HashSet<Vector3Int> visitedCells = new HashSet<Vector3Int>();
        Tile[] tiles = FindObjectsByType<Tile>();
        foreach (Tile tile in tiles)
        {
            Vector3Int cell = grid.WorldToCell(tile.transform.position);
            if (visitedCells.Add(cell) && grid.IsWalkable(cell))
                positions.Add(grid.CellToWorldCenter(cell));
        }

        return positions;
    }

    private Vector3 FindClosestWalkablePosition(
        Vector3 position,
        GridManager grid,
        List<Vector3> walkablePositions)
    {
        Vector3Int cell = grid.WorldToCell(position);
        if (grid.IsWalkable(cell))
            return grid.CellToWorldCenter(cell);

        Vector3 closestPosition = walkablePositions[0];
        float closestDistanceSquared = (closestPosition - position).sqrMagnitude;
        for (int i = 1; i < walkablePositions.Count; i++)
        {
            float distanceSquared = (walkablePositions[i] - position).sqrMagnitude;
            if (distanceSquared < closestDistanceSquared)
            {
                closestPosition = walkablePositions[i];
                closestDistanceSquared = distanceSquared;
            }
        }

        return closestPosition;
    }

    private IEnumerator DespawnAfterTime()
    {
        yield return new WaitForSeconds(lifetime);
		ParticleManager.instance.PlayParticle(placeParticlePrefab, transform.position, placeParticleColor);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (spawnerPathVisual != null)
        {
            spawnerPathVisual.FadeAfterDelay(pathFadeDelay, pathFadeDuration);
            spawnerPathVisual = null;
        }

        if (routeStartWaypoint != null)
        {
            routeStartWaypoint.ReleaseReference(
                pathFadeDelay + pathFadeDuration + pathFadeStagger,
                pathFadeDuration,
                pathFadeStagger);
            routeStartWaypoint = null;
        }
    }
}