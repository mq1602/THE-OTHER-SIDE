using UnityEngine;

[DefaultExecutionOrder(1000)]
public class ParallaxObject : MonoBehaviour
{
    public Transform cameraTransform;

    [Range(0f, 1f)]
    public float parallax = 0.1f;

    private Vector3 startPosition;
    private Vector3 cameraStartPosition;

    void Start()
    {
        if (cameraTransform == null)
            cameraTransform = Camera.main.transform;

        startPosition = transform.position;
        cameraStartPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        Vector3 cameraOffset =
            cameraTransform.position - cameraStartPosition;

        transform.position = new Vector3(
            startPosition.x + cameraOffset.x * parallax,
            startPosition.y + cameraOffset.y * parallax,
            startPosition.z
        );
    }
}