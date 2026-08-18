using System.Collections;
using UnityEngine;

public sealed class MenuNavigator : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField] private PanelRegistry registry;
    [SerializeField] private string initialPanelId = "main";

    [Header("Transition")]
    [SerializeField] private float fadeDuration = 0.25f;

    private IMenuPanel _current;
    private ITransition _inTr;
    private ITransition _outTr;
    private Coroutine _switchRoutine;

    private void Awake()
    {
        _inTr = new FadeTransition(fadeDuration);
        _outTr = new FadeTransition(fadeDuration);
    }

    private void Start()
    {
        foreach (var p in registry.All()) p.HideImmediate();
        Open(initialPanelId, instant: true);
    }

    public void Open(string id, bool instant = false)
    {
        if (_switchRoutine != null) StopCoroutine(_switchRoutine);
        _switchRoutine = StartCoroutine(OpenRoutine(id, instant));
    }

    private IEnumerator OpenRoutine(string id, bool instant)
    {
        if (!registry.TryGet(id, out var next))
        {
            Debug.LogError($"[MenuNavigator] Panel '{id}' not found.");
            yield break;
        }
        if (_current == next) yield break;

        var inTr = instant ? (ITransition)new InstantTransition() : _inTr;
        var outTr = instant ? (ITransition)new InstantTransition() : _outTr;

        if (_current != null)
            yield return _current.Hide(outTr);

        _current = next;
        yield return _current.Show(inTr);
    }

    public void Exit()
    {
        Application.Quit();
    }
}
