using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private Waypoint nextWaypoint;

    public Waypoint NextWaypoint => nextWaypoint;
}
