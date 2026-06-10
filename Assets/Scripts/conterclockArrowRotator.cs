using UnityEngine;

public class StepArrowRotator : MonoBehaviour
{
    // A positive value here will spin it counter-clockwise
    public float rotateSpeed = 150f;

    void Update()
    {
        // Depending on your 3D model's orientation, 
        // you might need to change 'Vector3.forward' to 'Vector3.up' or 'Vector3.right'
        transform.Rotate(Vector3.forward * rotateSpeed * Time.deltaTime, Space.Self);
    }
}