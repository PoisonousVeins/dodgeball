using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class PhaseWarningUI : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement phaseWarningOverlay;
    private Label phaseWarningMessage;
    
    private BossPhaseManager bossPhaseManager;
    private Coroutine hideWarningCoroutine;

    private void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        if (uiDocument == null)
        {
            uiDocument = FindFirstObjectByType<UIDocument>();
        }

        if (uiDocument != null)
        {
            phaseWarningOverlay = uiDocument.rootVisualElement.Q<VisualElement>("PhaseWarningOverlay");
            phaseWarningMessage = uiDocument.rootVisualElement.Q<Label>("PhaseWarningMessage");
        }

        bossPhaseManager = FindFirstObjectByType<BossPhaseManager>();
        if (bossPhaseManager != null)
        {
            bossPhaseManager.onPhaseChanged.AddListener(OnPhaseChanged);
        }
    }

    private void OnDisable()
    {
        if (bossPhaseManager != null)
        {
            bossPhaseManager.onPhaseChanged.RemoveListener(OnPhaseChanged);
        }
    }

    private void OnPhaseChanged(int newPhase)
    {
        // Only show warning for phase transitions (not on phase 1 start)
        if (newPhase == 1)
            return;

        string warningText = newPhase switch
        {
            2 => "Phase 2 - Rain + Fan!",
            3 => "Phase 3 - All Patterns!",
            _ => $"Phase {newPhase}"
        };

        if (phaseWarningMessage != null)
        {
            phaseWarningMessage.text = warningText;
        }

        if (phaseWarningOverlay != null)
        {
            phaseWarningOverlay.style.display = DisplayStyle.Flex;
        }

        // Stop previous hide coroutine if running
        if (hideWarningCoroutine != null)
        {
            StopCoroutine(hideWarningCoroutine);
        }

        // Hide warning after 3 seconds
        hideWarningCoroutine = StartCoroutine(HideWarningAfterDelay(3f));
    }

    private IEnumerator HideWarningAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (phaseWarningOverlay != null)
        {
            phaseWarningOverlay.style.display = DisplayStyle.None;
        }
    }
}
