using UnityEngine;

public class AffixTo : MonoBehaviour
{
    [SerializeField] private GameObject other;
    [SerializeField] private Vector2 offset;
    [SerializeField] private bool inheritPlayerRotation = false;

    private Vector2 currentRotation;

    void Start()
    {
        currentRotation = Vector2.up;
    }

    void LateUpdate()
    {
        if (inheritPlayerRotation)
            currentRotation = PlayerMovement.instance.currentDirection;

        transform.position = other.transform.position +
            (Vector3)rotateVector(offset, currentRotation);
    }

    private Vector2 rotateVector(Vector2 vector, Vector2 direction)
    {
        return Quaternion.FromToRotation(vector.normalized, direction.normalized) * vector;
    }
}