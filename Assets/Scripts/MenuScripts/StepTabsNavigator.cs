using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public struct StepEntry
{
    public string id;
    public BaseMenuPanel panel;  
}

public sealed class StepTabsNavigator : MonoBehaviour
{
    [Header("Steps in order")]
    [SerializeField] private List<StepEntry> steps = new();    
    [SerializeField] private string initialId = "";             
    [SerializeField] private float fadeDuration = 0.25f;

    [Header("Events")]
    public UnityEvent<int,int> onIndexWillChange; 
    public UnityEvent<int, int> onIndexChanged; 

    private ITransition _tr;
    private int _index = -1;
    private IMenuPanel _current;

    // private void OnEnable()
    // {
    //     _tr = new FadeTransition(fadeDuration);
    //     foreach (var s in steps.Where(s=>s.panel!=null))
    //         s.panel.HideImmediate();
    // }

    private void Start()
    {
        _tr = new FadeTransition(fadeDuration);
        foreach (var s in steps.Where(s=>s.panel!=null))
            s.panel.HideImmediate();

        var startIndex = 0;
        if (!string.IsNullOrEmpty(initialId))
        {
            var idx = steps.FindIndex(s => s.id == initialId);
            if (idx >= 0) startIndex = idx;
        }
        OpenByIndex(startIndex, instant: true);
    }

    public bool IsFirst => _index <= 0;
    public bool IsLast  => _index >= steps.Count - 1;
    public int Index => _index;
    public int Count => steps.Count;

    public void Next() => OpenByIndex(Mathf.Clamp(_index + 1, 0, steps.Count - 1));
    public void Prev() => OpenByIndex(Mathf.Clamp(_index - 1, 0, steps.Count - 1));
    public void Open(string id)
    {
        var idx = steps.FindIndex(s => s.id == id);
        if (idx >= 0) OpenByIndex(idx);
        else Debug.LogError($"[StepTabsNavigator] Step '{id}' not found.");
    }

    public void OpenByIndex(int idx, bool instant = false)
    {
        if (idx == _index || idx < 0 || idx >= steps.Count) return;
        StopAllCoroutines();
        StartCoroutine(SwitchRoutine(idx, instant));
    }

    private IEnumerator SwitchRoutine(int nextIndex, bool instant)
    {
        onIndexWillChange?.Invoke(nextIndex, steps.Count);

        var next = steps[nextIndex].panel;
        var tr = instant ? (ITransition)new FadeTransition(0.0001f) : _tr;

        if (_current != null) yield return _current.Hide(tr);
        _current = next;
        if (_current != null) yield return _current.Show(tr);

        _index = nextIndex;
        onIndexChanged?.Invoke(_index, steps.Count);
    }
}
