using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public sealed class BackToMainButton : MonoBehaviour
{
    [SerializeField] private MenuNavigator rootNavigator; 
    [SerializeField] private string targetId = "main";

    public void BackToMainMenu()
    {
        rootNavigator.Open(targetId);
    }
}
