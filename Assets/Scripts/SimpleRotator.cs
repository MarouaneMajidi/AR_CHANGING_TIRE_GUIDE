using UnityEngine;

public class SimpleRotator : MonoBehaviour
{
    // You can change this number in the Unity Inspector to make it faster or slower!
    public float rotationSpeed = 30f;

    void Update()
    {
        // This rotates the object on its Y-axis smoothly, regardless of frame rate
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0, Space.Self);
    }
}