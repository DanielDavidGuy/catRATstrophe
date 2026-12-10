using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathSegmentVisual : MonoBehaviour
{
    private readonly List<PathRun> pathRuns = new List<PathRun>();
    private Coroutine fadeCoroutine;
    private Waypoint destinationWaypoint;
    private Vector3[] pathPoints;
    private float[] cumulativeDistances;
    private float totalPathLength;
    private float revealedPathDistance;
    private float maxAlpha;
    private float revealFadeDuration;

    public bool IsFading => fadeCoroutine != null;

    public void SetDestinationWaypoint(Waypoint waypoint)
    {
        if (destinationWaypoint == waypoint)
            return;

        if (destinationWaypoint != null)
            destinationWaypoint.UnregisterIncomingPathVisual(this);

        destinationWaypoint = waypoint;
        if (destinationWaypoint != null)
            destinationWaypoint.RegisterIncomingPathVisual(this);
    }

    public static PathSegmentVisual Create(
        List<Vector3> path,
        Sprite straightSprite,
        Sprite diagonalSprite,
        float width,
        int sortingLayerId,
        int sortingOrder,
        float targetAlpha,
        float fadeInDuration)
    {
        if (path == null || path.Count < 2)
            return null;

        GameObject segmentObject = new GameObject("Enemy Path Segment");
        PathSegmentVisual segment = segmentObject.AddComponent<PathSegmentVisual>();
        segment.maxAlpha = Mathf.Clamp(targetAlpha, 0f, 1.0f);
        segment.revealFadeDuration = Mathf.Max(0f, fadeInDuration);
        segment.pathPoints = path.ToArray();
        segment.cumulativeDistances = new float[path.Count];

        for (int i = 1; i < path.Count; i++)
        {
            segment.totalPathLength += Vector3.Distance(path[i - 1], path[i]);
            segment.cumulativeDistances[i] = segment.totalPathLength;
        }

        Vector3 runStart = path[0];
        Vector3 runEnd = path[1];
        Vector2 runDirection = ((Vector2)(runEnd - runStart)).normalized;
        float runStartDistance = 0f;
        float pathDistance = Vector3.Distance(runStart, runEnd);

        for (int i = 1; i < path.Count - 1; i++)
        {
            Vector2 direction = ((Vector2)(path[i + 1] - path[i])).normalized;
            float nextLength = Vector3.Distance(path[i], path[i + 1]);
            if (Vector2.Dot(runDirection, direction) > 0.999f)
            {
                runEnd = path[i + 1];
                pathDistance += nextLength;
                continue;
            }

            segment.AddRun(
                runStart,
                runEnd,
                runDirection,
                runStartDistance,
                pathDistance,
                straightSprite,
                diagonalSprite,
                width,
                sortingLayerId,
                sortingOrder);
            runStartDistance = pathDistance;
            runStart = path[i];
            runEnd = path[i + 1];
            runDirection = direction;
            pathDistance += nextLength;
        }

        segment.AddRun(
            runStart,
            runEnd,
            runDirection,
            runStartDistance,
            pathDistance,
            straightSprite,
            diagonalSprite,
            width,
            sortingLayerId,
            sortingOrder);
        if (segment.pathRuns.Count == 0)
        {
            Destroy(segmentObject);
            return null;
        }

        return segment;
    }

    private void AddRun(
        Vector3 start,
        Vector3 end,
        Vector2 direction,
        float startDistance,
        float endDistance,
        Sprite straightSprite,
        Sprite diagonalSprite,
        float width,
        int sortingLayerId,
        int sortingOrder)
    {
        float length = Vector3.Distance(start, end);
        if (length <= Mathf.Epsilon)
            return;

        bool isDiagonal = Mathf.Abs(Mathf.Abs(direction.x) - Mathf.Abs(direction.y))
            <= Mathf.Max(Mathf.Abs(direction.x), Mathf.Abs(direction.y)) * 0.25f;
        Sprite sprite = isDiagonal ? diagonalSprite : straightSprite;
        if (sprite == null)
        {
            Debug.LogError($"The {(isDiagonal ? "diagonal" : "straight")} path sprite is not assigned.", this);
            return;
        }

        GameObject runObject = new GameObject("Path");
        runObject.transform.SetParent(transform, false);
        SpriteRenderer spriteRenderer = runObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingLayerID = sortingLayerId;
        spriteRenderer.sortingOrder = sortingOrder;
        spriteRenderer.enabled = false;

        Vector2 spriteSize = sprite.bounds.size;
        float scaleX = width / spriteSize.x;
        float scaleY = length / spriteSize.y;
        pathRuns.Add(new PathRun(
            spriteRenderer,
            start,
            end,
            direction,
            startDistance,
            endDistance,
            scaleX,
            scaleY,
            spriteSize,
            isDiagonal));
    }

    public void UpdateReveal(Vector3 position, float deltaTime)
    {
        if (fadeCoroutine != null || pathPoints == null || totalPathLength <= Mathf.Epsilon)
            return;

        const float maximumDistanceSquared = 2.25f;
        float closestDistanceSquared = maximumDistanceSquared;
        float closestPathDistance = revealedPathDistance;
        for (int i = 0; i < pathPoints.Length - 1; i++)
        {
            Vector3 segmentStart = pathPoints[i];
            Vector3 pathDelta = pathPoints[i + 1] - segmentStart;
            float segmentLengthSquared = pathDelta.sqrMagnitude;
            if (segmentLengthSquared <= Mathf.Epsilon)
                continue;

            float projection = Mathf.Clamp01(Vector3.Dot(position - segmentStart, pathDelta) / segmentLengthSquared);
            Vector3 closestPoint = segmentStart + projection * pathDelta;
            float distanceSquared = (position - closestPoint).sqrMagnitude;
            if (distanceSquared < closestDistanceSquared)
            {
                closestDistanceSquared = distanceSquared;
                closestPathDistance = cumulativeDistances[i] + projection * Mathf.Sqrt(segmentLengthSquared);
            }
        }

        if (closestDistanceSquared >= maximumDistanceSquared)
            return;

        revealedPathDistance = Mathf.Max(revealedPathDistance, closestPathDistance);
        foreach (PathRun run in pathRuns)
            run.Reveal(revealedPathDistance, maxAlpha, revealFadeDuration, deltaTime);
    }

    public void FadeAfterDelay(float delay, float duration)
    {
        if (fadeCoroutine != null)
            return;

        SetDestinationWaypoint(null);
        foreach (PathRun run in pathRuns)
            run.BeginFade();
        fadeCoroutine = StartCoroutine(FadeRoutine(delay, duration));
    }

    private IEnumerator FadeRoutine(float delay, float duration)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        if (duration > 0f)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float fade = Mathf.Lerp(1f, 0f, elapsed / duration);
                foreach (PathRun run in pathRuns)
                    run.Fade(fade);

                yield return null;
            }
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        SetDestinationWaypoint(null);
    }

    private sealed class PathRun
    {
        private readonly SpriteRenderer spriteRenderer;
        private readonly Transform runTransform;
        private readonly Vector3 start;
        private readonly Vector3 end;
        private readonly Vector2 direction;
        private readonly float startDistance;
        private readonly float endDistance;
        private readonly float fullScaleX;
        private readonly float fullScaleY;
        private readonly Vector2 spriteSize;
        private readonly bool isDiagonal;
        private float revealFadeElapsed;
        private float fadeStartAlpha;

        public PathRun(
            SpriteRenderer spriteRenderer,
            Vector3 start,
            Vector3 end,
            Vector2 direction,
            float startDistance,
            float endDistance,
            float fullScaleX,
            float fullScaleY,
            Vector2 spriteSize,
            bool isDiagonal)
        {
            this.spriteRenderer = spriteRenderer;
            runTransform = spriteRenderer.transform;
            this.start = start;
            this.end = end;
            this.direction = direction;
            this.startDistance = startDistance;
            this.endDistance = endDistance;
            this.fullScaleX = fullScaleX;
            this.fullScaleY = fullScaleY;
            this.spriteSize = spriteSize;
            this.isDiagonal = isDiagonal;
        }

        public void Reveal(float pathDistance, float maxAlpha, float fadeDuration, float deltaTime)
        {
            float length = endDistance - startDistance;
            float visibleLength = Mathf.Clamp(pathDistance - startDistance, 0f, length);
            if (visibleLength <= 0f)
                return;

            spriteRenderer.enabled = true;
            float progress = visibleLength / length;
            float scaleY = fullScaleY * progress;
            float spriteAxisAngle = isDiagonal
                ? Mathf.Atan2(scaleY * spriteSize.y, fullScaleX * spriteSize.x) * Mathf.Rad2Deg
                : 90f;
            float directionAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            runTransform.rotation = Quaternion.Euler(0f, 0f, directionAngle - spriteAxisAngle);
            runTransform.localScale = new Vector3(fullScaleX, scaleY, 1f);
            Vector3 visibleCenter = Vector3.Lerp(start, end, progress * 0.5f);
            Vector3 spriteCenterOffset = Vector3.Scale(spriteRenderer.sprite.bounds.center, runTransform.localScale);
            runTransform.position = visibleCenter - runTransform.rotation * spriteCenterOffset;

            revealFadeElapsed = Mathf.Min(revealFadeElapsed + deltaTime, fadeDuration);
            float fadeProgress = fadeDuration > 0f ? revealFadeElapsed / fadeDuration : 1f;
            Color color = spriteRenderer.color;
            color.a = maxAlpha * Mathf.SmoothStep(0f, 1f, fadeProgress);
            spriteRenderer.color = color;
        }

        public void BeginFade()
        {
            fadeStartAlpha = spriteRenderer.color.a;
        }

        public void Fade(float fadeProgress)
        {
            if (!spriteRenderer.enabled)
                return;

            Color color = spriteRenderer.color;
            color.a = fadeStartAlpha * fadeProgress;
            spriteRenderer.color = color;
        }
    }
}
