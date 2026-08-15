using UnityEngine;

public class HorizontalMove : MonoBehaviour
{
    [Header("Movement")]
    public float moveDistance = 3f;
    public float moveSpeed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * moveSpeed) * moveDistance;

        transform.position = new Vector3(
            startPosition.x + x,
            startPosition.y,
            startPosition.z
        );
    }
}