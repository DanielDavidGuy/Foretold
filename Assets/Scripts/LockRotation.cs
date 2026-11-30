using UnityEngine;

public class LockRotation : MonoBehaviour
{
    private Quaternion initialRotation;

    void Start()
    {
        // Save the starting world rotation (usually Quaternion.identity for 2D)
        initialRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Force the text to keep its original world rotation after the parent rotates
        transform.rotation = initialRotation;
    }
}
