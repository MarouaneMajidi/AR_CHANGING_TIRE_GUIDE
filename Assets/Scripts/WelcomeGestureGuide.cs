using UnityEngine;

public class WelcomeGestureGuide : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("Drag your Left or Right Hand Anchor here (OVRHand component)")]
    public OVRHand trackingHand;

    [Tooltip("Drag your Camera Rig here to access the InstructionUIManager")]
    public InstructionUIManager mainUIManager;

    [Tooltip("Drag your 3 tutorial panels here IN ORDER")]
    public GameObject[] tutorialPages;

    private int currentPageIndex = 0;
    private bool isPinching = false; // Prevents double-skipping pages

    void Start()
    {
        // Make sure only the very first page is visible when the app boots
        UpdatePageDisplay();
    }

    void Update()
    {
        if (trackingHand == null) return;

        // Check if the user is pinching their index finger
        bool currentPinchState = trackingHand.GetFingerIsPinching(OVRHand.HandFinger.Index);

        if (currentPinchState)
        {
            // Only fire if they weren't ALREADY pinching (requires them to let go between pages)
            if (!isPinching)
            {
                isPinching = true;
                AdvanceTutorial();
            }
        }
        else
        {
            isPinching = false;
        }
    }

    void AdvanceTutorial()
    {
        currentPageIndex++;

        // If we still have pages left, show the next one
        if (currentPageIndex < tutorialPages.Length)
        {
            UpdatePageDisplay();
        }
        else
        {
            // We ran out of pages! The tutorial is over.

            // 1. Hide this entire welcome manager
            gameObject.SetActive(false);

            // 2. Tell the main app to start!
            if (mainUIManager != null)
            {
                mainUIManager.StartSimulation();
            }
        }
    }

    void UpdatePageDisplay()
    {
        // Loop through all pages: turn ON the current one, turn OFF the rest
        for (int i = 0; i < tutorialPages.Length; i++)
        {
            tutorialPages[i].SetActive(i == currentPageIndex);
        }
    }
}