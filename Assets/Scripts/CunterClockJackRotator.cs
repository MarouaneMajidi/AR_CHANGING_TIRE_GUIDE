using UnityEngine;

public class CounterClockJackRotator : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public Vector3 rotationAxis = Vector3.right; // X axis

    void Update()
    {
        transform.Rotate(rotationAxis * -rotationSpeed * Time.deltaTime);
    }
}