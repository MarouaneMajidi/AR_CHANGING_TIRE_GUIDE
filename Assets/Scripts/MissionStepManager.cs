using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MissionStepManager : MonoBehaviour
{
    [Tooltip("Drag all 9 of your Step Toggles into this list in order")]
    public Toggle[] stepToggles;

    [Header("Colors")]
    public Color completedColor = Color.green;
    public Color activeColor = Color.white;
    public Color lockedColor = new Color(0.5f, 0.5f, 0.5f, 0.5f); // Semi-transparent gray

    void Start()
    {
        for (int i = 0; i < stepToggles.Length; i++)
        {
            int stepIndex = i;
            stepToggles[i].onValueChanged.AddListener((isChecked) =>
            {
                OnStepToggled(stepIndex, isChecked);
            });
        }

        // Initial color setup
        RefreshColors(0);
    }

    public void OnStepToggled(int stepIndex, bool isChecked)
    {
        // We only need to refresh colors if a step was just completed
        if (isChecked)
        {
            Debug.Log("Step " + (stepIndex + 1) + " completed!");
            RefreshColors(stepIndex + 1);
        }
    }

    public void RefreshColors(int currentActiveIndex)
    {
        for (int i = 0; i < stepToggles.Length; i++)
        {
            TextMeshProUGUI tmpText = stepToggles[i].GetComponentInChildren<TextMeshProUGUI>();

            if (tmpText == null) continue;

            if (i < currentActiveIndex)
            {
                // Already finished
                tmpText.color = completedColor;
            }
            else if (i == currentActiveIndex)
            {
                // The one the user needs to do right now
                tmpText.color = activeColor;
            }
            else
            {
                // Locked/Future steps
                tmpText.color = lockedColor;
            }
        }
    }
}