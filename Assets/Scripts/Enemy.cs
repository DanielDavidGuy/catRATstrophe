using UnityEngine;
using System.Collections.Generic;
using System;

public class Enemy2D : MonoBehaviour
{
    public static HashSet<Enemy2D> Enemies = new HashSet<Enemy2D>();
    [SerializeField] protected float health, moveSpeed;
	[SerializeField] CircleCollider2D towerDetectionArea;
    [SerializeField] private bool isAggroOnTowers;
    [SerializeField] protected ParticleSystem hurtParticle, deathParticle;
    [SerializeField] protected Color particleColor;
    private float currentHealth;
    protected Rigidbody2D rb;

    private Pathfinder pathfinder;
    [SerializeField] private List<TargetEntry> targets = new List<TargetEntry>();
    private List<Vector3> path;
    private int currentPathIndex;
    [SerializeField] private float targetThreshold = 0.2f;
    private GridManager grid;
    private Vector3Int lastTargetCell;
    private bool hasLastTargetCell;

    private enum TargetType
    {
        Tile,
        GameObject
    }

    [Serializable]
    private class TargetEntry
    {
        public TargetType type;
        public Vector3Int tile;
        public GameObject gameObject;

        public TargetEntry(Vector3Int tile)
        {
            type = TargetType.Tile;
            this.tile = tile;
        }

        public TargetEntry(GameObject gameObject)
        {
            type = TargetType.GameObject;
            this.gameObject = gameObject;
        }
    }

    void Awake()
    {
        Enemies.Add(this);
        pathfinder = FindAnyObjectByType<Pathfinder>();
        grid = FindAnyObjectByType<GridManager>();
        if (!pathfinder) Debug.LogWarning("No pathfinder in enemy");
    }

    void Start()
    {
        currentHealth = health;
        rb = GetComponent<Rigidbody2D>();
        RecalculatePath();
    }

    public void PushTarget(Vector3Int tile)
    {
        targets.Add(new TargetEntry(tile));
        RecalculatePath();
    }

    public void PushTarget(GameObject gameObject)
    {
        if (gameObject == null)
        {
            Debug.LogWarning("Cannot push a null GameObject target.", this);
            return;
        }

        targets.Add(new TargetEntry(gameObject));
        RecalculatePath();
    }

    public bool PopTarget()
    {
        if (targets.Count == 0)
            return false;

        targets.RemoveAt(targets.Count - 1);
        RecalculatePath();
        return true;
    }

    public void ClearTargets()
    {
        targets.Clear();
        RecalculatePath();
    }

    public void setDirection(Vector3 dir)
    {
        transform.up = dir;
    }

    void FixedUpdate()
    {
        // GameObject player = GameObject.FindGameObjectWithTag("Player");
        // if (player != null)
        // {
        //     float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        //     if (distanceToPlayer < 3f)
        //     {
        //         if (targets.Count == 0 ||
        //             targets[targets.Count - 1].type != TargetType.GameObject ||
        //             targets[targets.Count - 1].gameObject != player)
        //         {
        //             PushTarget(player);
        //         }
        //     }
        //     else
        //     {
        //         if (targets.Count > 0 && targets[targets.Count - 1].type == TargetType.GameObject && targets[targets.Count - 1].gameObject == player)
        //         {
        //             PopTarget();
        //         }
        //     }
        // }
        if (isAggroOnTowers && towerDetectionArea != null) TargetClosestTower();

        UpdateMovingTargetPath();

        while (path != null && currentPathIndex >= path.Count && IsTopTargetWaypoint())
            PopTarget();

        if (path == null || currentPathIndex >= path.Count)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 currentPos = rb.position;

        while (currentPathIndex < path.Count - 1)
        {
            float currentDistance = Vector2.Distance(
                currentPos, path[currentPathIndex]
            );

            float nextDistance = Vector2.Distance(
                currentPos, path[currentPathIndex + 1]
            );

            if (nextDistance < currentDistance)
                currentPathIndex++;
            else
                break;
        }

        Vector2 targetPos = path[currentPathIndex];
        Vector2 direction = (targetPos - currentPos).normalized;

        rb.linearVelocity = direction * moveSpeed;

        if (Vector2.Distance(currentPos, targetPos) <= targetThreshold)
        {
            currentPathIndex++;
        }

        if (rb.linearVelocity.sqrMagnitude > 0.01f)
        {
            float targetAngle = Mathf.Atan2(
                rb.linearVelocity.y,
                rb.linearVelocity.x
            ) * Mathf.Rad2Deg - 90f;

            float maxStep = 30f;

            float nextAngle = Mathf.MoveTowardsAngle(
                rb.rotation, targetAngle, maxStep
            );

            rb.MoveRotation(nextAngle);
        }
    }

    protected Tower GetTowerWithinDetectionRadius() {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(
            towerDetectionArea.bounds.center,
            towerDetectionArea.bounds.extents.x
        );

        Tower closestTower = null;
        float closestDistance = float.PositiveInfinity;

        foreach (Collider2D collider in colliders)
        {
            Tower tower = collider.GetComponent<Tower>();
            if (tower == null) continue;

            float distance = (
                tower.transform.position - transform.position
            ).sqrMagnitude;

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTower = tower;
            }
        }

        return closestTower;
	}

    protected void TargetClosestTower()
    {
        Tower currentTower = null;

        if (targets.Count > 0)
        {
            TargetEntry currentTarget = targets[targets.Count - 1];
            if (currentTarget.type == TargetType.GameObject && currentTarget.gameObject != null)
            {
                currentTower = currentTarget.gameObject.GetComponent<Tower>();
            }
        }

        if (currentTower != null)
        {
            float distance = Vector2.Distance(
                transform.position,
                currentTower.transform.position
            );

            if (distance <= towerDetectionArea.bounds.extents.x)
                return;
        }

        Tower targetTower = GetTowerWithinDetectionRadius();

        if (targetTower != null)
            PushTarget(targetTower.gameObject);

    }

    private bool IsTopTargetWaypoint()
    {
        if (targets.Count == 0)
            return false;

        TargetEntry target = targets[targets.Count - 1];
        return target.type == TargetType.GameObject &&
            target.gameObject != null &&
            target.gameObject.GetComponent<Waypoint>() != null;
    }

    private void UpdateMovingTargetPath()
    {
        if (targets.Count == 0 || grid == null)
            return;

        TargetEntry target = targets[targets.Count - 1];
        if (target.type != TargetType.GameObject)
            return;

        if (target.gameObject == null)
        {
            PopTarget();
            return;
        }

        Vector3Int targetCell = grid.WorldToCell(target.gameObject.transform.position);
        if (!hasLastTargetCell || targetCell != lastTargetCell)
            RecalculatePath();
    }

    public float getCurrentHealth()
    {
        return currentHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        if (currentHealth <= 0) Die();
        else ParticleHelper.playParticle(hurtParticle, transform.position, particleColor);
    }

    public void Die()
    {
        ParticleHelper.playParticle(deathParticle, transform.position, particleColor);
        Destroy(gameObject);
    }


    public void RecalculatePath()
    {
        path = null;
        currentPathIndex = 0;
        hasLastTargetCell = false;

        if (targets.Count == 0)
            return;

        if (pathfinder == null)
        {
            Debug.LogError("Pathfinder is null!");
            return;
        }

        if (grid == null)
        {
            Debug.LogError("Grid is null!");
            return;
        }

        TargetEntry target = targets[targets.Count - 1];
        Vector3 targetPosition;
        if (target.type == TargetType.Tile)
        {
            targetPosition = grid.CellToWorldCenter(target.tile);
        }
        else
        {
            if (target.gameObject == null)
            {
                Debug.LogWarning("The top GameObject target no longer exists.", this);
                return;
            }

            targetPosition = target.gameObject.transform.position;
        }

        lastTargetCell = grid.WorldToCell(targetPosition);
        hasLastTargetCell = true;

        path = pathfinder.FindPath(
            transform.position,
            targetPosition
        );

        if (path == null)
        {
            Debug.LogWarning("No valid path found!");
            return;
        }

        //Debug.Log("Path length = " + path.Count);
    }

    void OnDestroy()
    {
        Enemies.Remove(this);
    }
}