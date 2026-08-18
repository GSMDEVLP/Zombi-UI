using UnityEngine;
using UnityEngine.UI;

public sealed class StepTabsButtons : MonoBehaviour
{
    [SerializeField] private StepTabsNavigator navigator;
    [SerializeField] private Button backButton;
    [SerializeField] private Button continueButton;

    [Header("Optional: change labels on last step")]
    [SerializeField] private TMPro.TMP_Text continueLabel;
    [SerializeField] private string continueText = "Continue";
    [SerializeField] private string finishText = "Start";

    // private void Awake()
    // {
    // }

    private void Start()
    {
        if (backButton) backButton.onClick.AddListener(() => navigator.Prev());
        if (continueButton) continueButton.onClick.AddListener(() =>
        {
            if (!navigator.IsLast) navigator.Next();
            else OnFinish(); 
        });
        navigator.onIndexChanged.AddListener(UpdateUI);
        UpdateUI(navigator.Index, navigator.Count);
    }

    private void UpdateUI(int index, int total)
    {
        Debug.Log("UpdateUI");
        if (backButton) backButton.interactable = index > 0;
        if (continueButton) continueButton.interactable = true;

        if (continueLabel)
            continueLabel.text = (index < total - 1) ? continueText : finishText;

    }

    private void OnFinish()
    {
        Debug.Log("[StepTabsButtons] Finish pressed on last step.");
    }
}
