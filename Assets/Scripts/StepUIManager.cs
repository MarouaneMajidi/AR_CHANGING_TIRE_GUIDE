using UnityEngine;

public class StepUIManager : MonoBehaviour
{
    [Tooltip("Drag the ENTIRE 'StepListCanvas' object here, NOT just the Panel")]
    public GameObject stepListCanvas;


    public void ToggleCanvas()
    {
        if (stepListCanvas != null)
        {
            // Find out if the whole canvas is currently visible
            bool isActive = stepListCanvas.activeSelf;

            // Toggle the entire canvas package
            stepListCanvas.SetActive(!isActive);

            Debug.Log("Entire Canvas visibility is now: " + !isActive);
        }
        else
        {
            Debug.LogError("Cannot toggle UI: The Step List Canvas is not assigned!");
        }
    }
}