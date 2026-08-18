// BaseMenuPanel.cs
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public sealed class BaseMenuPanel : MonoBehaviour, IMenuPanel
{
    [SerializeField] private string id;    
    public string Id => id;

    private CanvasGroup _cg;
    public bool IsVisible => _cg != null && _cg.alpha >= 0.99f && _cg.interactable;

    private void Awake()
    {
        _cg = GetComponent<CanvasGroup>();
        HideImmediate(); 
    }

    public void ShowImmediate()
    {
        gameObject.SetActive(true);
        _cg.alpha = 1f;
        _cg.interactable = true;
        _cg.blocksRaycasts = true;
    }

    public void HideImmediate()
    {
        _cg.alpha = 0f;
        _cg.interactable = false;
        _cg.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    public IEnumerator Show(ITransition transition)
    {
        gameObject.SetActive(true);
        yield return transition.In(_cg);
        _cg.interactable = true;
        _cg.blocksRaycasts = true;
    }

    public IEnumerator Hide(ITransition transition)
    {
        _cg.interactable = false;
        _cg.blocksRaycasts = false;
        yield return transition.Out(_cg);
        gameObject.SetActive(false);
    }
}
