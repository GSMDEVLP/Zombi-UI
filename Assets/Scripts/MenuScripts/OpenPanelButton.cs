using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class OpenPanelButton : MonoBehaviour
{
    [SerializeField] private MenuNavigator navigator;
    [SerializeField] private string targetPanelId;

    public  void OpenPanel()
    {
        navigator.Open(targetPanelId);
    }
}
