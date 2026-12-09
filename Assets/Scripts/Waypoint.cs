using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private Waypoint nextWaypoint;
    private int referenceCount;
    private bool isBeingRemoved;

    public Waypoint NextWaypoint => nextWaypoint;
    public int ReferenceCount => referenceCount;

    private void Awake()
    {
        if (nextWaypoint != null)
            nextWaypoint.AddReference();
    }

    public void SetNextWaypoint(Waypoint waypoint)
    {
        if (nextWaypoint == waypoint)
            return;

        if (waypoint == this)
        {
            Debug.LogError("A waypoint cannot link to itself.", this);
            return;
        }

        if (waypoint != null)
            waypoint.AddReference();

        Waypoint previousWaypoint = nextWaypoint;
        nextWaypoint = waypoint;
        if (previousWaypoint != null)
            previousWaypoint.ReleaseReference();
    }

    public void AddReference()
    {
        if (isBeingRemoved)
        {
            Debug.LogWarning($"Cannot reference waypoint {name} because it is being removed.", this);
            return;
        }

        referenceCount++;
    }

    public void ReleaseReference()
    {
        if (referenceCount <= 0)
        {
            Debug.LogWarning($"Waypoint {name} has no references to release.", this);
            return;
        }

        referenceCount--;
        if (referenceCount > 0)
            return;

        isBeingRemoved = true;
        Waypoint linkedWaypoint = nextWaypoint;
        nextWaypoint = null;
        if (linkedWaypoint != null)
            linkedWaypoint.ReleaseReference();

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (nextWaypoint == null)
            return;

        Waypoint linkedWaypoint = nextWaypoint;
        nextWaypoint = null;
        linkedWaypoint.ReleaseReference();
    }
}
