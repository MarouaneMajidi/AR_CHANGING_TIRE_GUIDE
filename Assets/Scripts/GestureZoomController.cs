using UnityEngine;

public class GestureZoomController : MonoBehaviour
{
    [Header("Hand Tracking")]
    public OVRHand leftHand; // Drag LeftHandAnchor here

    [Header("Zoom Components")]
    public GameObject magnifyingLens; // The Quad parented to your hand
    public Camera zoomCamera;         // The separate Zoom Camera
    public Transform vehicleTarget;   // The Nissan car model

    [Header("Settings")]
    public float zoomDistance = 0.8f; // How close the zoom eye gets to the car
    public OVRHand.HandFinger gestureFinger = OVRHand.HandFinger.Ring;

    void Update()
    {
        if (leftHand == null || magnifyingLens == null || vehicleTarget == null) return;

        // 1. Check for the Ring Finger Pinch
        bool isPinching = leftHand.GetFingerIsPinching(gestureFinger);

        // 2. Show or Hide the lens based on the gesture
        magnifyingLens.SetActive(isPinching);
        zoomCamera.enabled = isPinching; // Save performance by turning off camera when not in use

        if (isPinching)
        {
            UpdateZoomPosition();
        }
    }

    void UpdateZoomPosition()
    {
        // 3. Find the direction from the hand to the car
        Vector3 directionToCar = (vehicleTarget.position - magnifyingLens.transform.position).normalized;

        // 4. Position the ZoomCamera between the car and the hand
        zoomCamera.transform.position = vehicleTarget.position - (directionToCar * zoomDistance);

        // 5. Look at the car
        zoomCamera.transform.LookAt(vehicleTarget.position);
    }
}