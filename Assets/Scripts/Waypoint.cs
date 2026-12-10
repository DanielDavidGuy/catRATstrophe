using UnityEngine;
using System.Collections.Generic;

public class Waypoint : MonoBehaviour
{
    [SerializeField] private Waypoint nextWaypoint;
    private readonly List<PathSegmentVisual> incomingPathVisuals = new List<PathSegmentVisual>();
    private int referenceCount;
    private bool isBeingRemoved;
    private PathSegmentVisual pathSegmentVisual;
    private Vector3 pathVisualEndPosition;
    private Waypoint pathVisualEndWaypoint;
    private float pathFadeDelay = 2f;
    private float pathFadeDuration = 1.5f;
    private float pathFadeStagger = 0.25f;

    public Waypoint NextWaypoint => nextWaypoint;
    public int ReferenceCount => referenceCount;
    public PathSegmentVisual PathVisual => pathSegmentVisual;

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
        FadePathVisual(pathFadeDelay, pathFadeDuration);
        if (previousWaypoint != null)
            previousWaypoint.ReleaseReference();
    }

    public void EnsurePathVisual(
        List<Vector3> path,
        Vector3 endPosition,
        Waypoint endWaypoint,
        Sprite straightSprite,
        Sprite diagonalSprite,
        float width,
        int sortingLayerId,
        int sortingOrder,
        float targetAlpha,
        float revealFadeDuration,
        float fadeDelay,
        float fadeDuration,
        float fadeStagger)
    {
        pathFadeDelay = fadeDelay;
        pathFadeDuration = fadeDuration;
        pathFadeStagger = fadeStagger;

        if (pathSegmentVisual != null &&
            !pathSegmentVisual.IsFading &&
            pathVisualEndPosition == endPosition &&
            pathVisualEndWaypoint == endWaypoint)
            return;

        FadePathVisual(pathFadeDelay, pathFadeDuration);
        pathSegmentVisual = PathSegmentVisual.Create(
            path,
            straightSprite,
            diagonalSprite,
            width,
            sortingLayerId,
            sortingOrder,
            targetAlpha,
            revealFadeDuration);
        if (pathSegmentVisual != null)
            pathSegmentVisual.SetDestinationWaypoint(endWaypoint);
        pathVisualEndPosition = endPosition;
        pathVisualEndWaypoint = endWaypoint;
    }

    public void RegisterIncomingPathVisual(PathSegmentVisual visual)
    {
        if (visual != null && !incomingPathVisuals.Contains(visual))
            incomingPathVisuals.Add(visual);
    }

    public void UnregisterIncomingPathVisual(PathSegmentVisual visual)
    {
        incomingPathVisuals.Remove(visual);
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

    public void ReleaseReference(
        float fadeDelay = 0f,
        float fadeDuration = 1.5f,
        float fadeStagger = 0.25f)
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
        FadePathVisual(fadeDelay, fadeDuration);
        if (linkedWaypoint != null)
            linkedWaypoint.ReleaseReference(fadeDelay + fadeDuration + fadeStagger, fadeDuration, fadeStagger);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        FadePathVisual(pathFadeDelay, pathFadeDuration);
        for (int i = incomingPathVisuals.Count - 1; i >= 0; i--)
        {
            if (incomingPathVisuals[i] != null)
                incomingPathVisuals[i].FadeAfterDelay(pathFadeDelay, pathFadeDuration);
        }

        incomingPathVisuals.Clear();

        Waypoint linkedWaypoint = nextWaypoint;
        nextWaypoint = null;
        if (linkedWaypoint != null)
            linkedWaypoint.ReleaseReference(
                pathFadeDelay + pathFadeDuration + pathFadeStagger,
                pathFadeDuration,
                pathFadeStagger);
    }

    private void FadePathVisual(float delay, float duration)
    {
        if (pathSegmentVisual == null)
            return;

        pathSegmentVisual.FadeAfterDelay(delay, duration);
        pathSegmentVisual = null;
        pathVisualEndWaypoint = null;
    }
}
