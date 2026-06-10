using UnityEngine;

public class InstructionToggleController : MonoBehaviour
{
    [Tooltip("Drag your InstructionUIManager object here")]
    public InstructionUIManager uiManager;

    void Update()
    {
        // OVRInput.RawButton.A is the bottom button on the Right Controller
        // You can change it to OVRInput.RawButton.B if you prefer the top button
        if (OVRInput.GetDown(OVRInput.RawButton.A))
        {
            if (uiManager.instructionPanel.activeSelf)
            {
                uiManager.HideInstructions();
            }
            else
            {
                uiManager.ShowInstructions();
            }
        }
    }
}