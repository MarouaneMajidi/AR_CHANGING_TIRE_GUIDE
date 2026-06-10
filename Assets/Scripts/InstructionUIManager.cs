using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class StepModule
{
    public string stepName;
    public GameObject stepUI;
    public GameObject worldVisual;
    public Toggle stepListToggle;
}

public class InstructionUIManager : MonoBehaviour
{
    [Header("Main Containers")]
    public GameObject instructionPanel;
    public StepUIManager stepListManager;

    [Header("Step Configuration")]
    public StepModule[] steps;
    public int currentStepIndex = 0;

    void Start()
    {
        for (int i = 0; i < steps.Length; i++)
        {
            int index = i;
            if (steps[i].stepListToggle != null)
            {
                steps[i].stepListToggle.onValueChanged.AddListener((isOn) => {
                    if (isOn) OnToggleChecked(index);
                });
            }
        }

        // Hide instructions at start. The WelcomeGestureGuide will trigger StartSimulation() when ready.
        HideInstructions();
        RefreshStepDisplay();
    }

    // The WelcomeGestureGuide script calls this when the user finishes the intro
    public void StartSimulation()
    {
        ShowInstructions();
    }

    private void OnToggleChecked(int toggledIndex)
    {
        // Rule: Only allow checking if it's the CORRECT current step
        if (toggledIndex == currentStepIndex)
        {
            // 1. Hide old visuals
            if (steps[currentStepIndex].worldVisual != null)
                steps[currentStepIndex].worldVisual.SetActive(false);

            // 2. Advance Step
            currentStepIndex++;

            // 3. Automatically hide the Step List Canvas when a step is finished
            if (stepListManager != null)
            {
                stepListManager.stepListCanvas.SetActive(false);
            }

            // 4. Check if we have more steps, or if we are done
            if (currentStepIndex < steps.Length)
            {
                RefreshStepDisplay();
                ShowInstructions();
            }
            else
            {
                // All steps completed! Just hide the instructions.
                HideInstructions();
                Debug.Log("All tasks completed!");
            }
        }
    }

    private void RefreshStepDisplay()
    {
        for (int i = 0; i < steps.Length; i++)
        {
            // 1. Handle Instructions UI
            if (steps[i].stepUI != null)
                steps[i].stepUI.SetActive(i == currentStepIndex);

            // 2. Handle 3D Visuals
            if (steps[i].worldVisual != null)
                steps[i].worldVisual.SetActive(i == currentStepIndex);

            // 3. ENFORCE ORDER: Disable interaction for all steps except the current one
            if (steps[i].stepListToggle != null)
            {
                steps[i].stepListToggle.interactable = (i == currentStepIndex);
            }
        }
    }

    public void HideInstructions()
    {
        if (instructionPanel != null) instructionPanel.SetActive(false);
    }

    public void ShowInstructions()
    {
        if (instructionPanel != null) instructionPanel.SetActive(true);
    }

    public void ToggleInstructions()
    {
        if (instructionPanel != null)
        {
            instructionPanel.SetActive(!instructionPanel.activeSelf);
        }
    }
}