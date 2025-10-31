using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform playerTransform;
    public Vector3 offset;
    public float lerpSpeed = 2.0f;

    void Update()
    {
        if (playerTransform == null)
        {
            Debug.LogWarning("Player transform not assigned to CameraFollow script");
            return;
        }

        Vector3 targetPosition = playerTransform.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, lerpSpeed * Time.deltaTime);
    }
}

