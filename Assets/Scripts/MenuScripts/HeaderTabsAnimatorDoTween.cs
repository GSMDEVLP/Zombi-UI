using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;


[System.Serializable]
public struct Titles
{
    public RectTransform rt;
    public TextMeshProUGUI tmp;
}
public sealed class HeaderTabsAnimatorDoTween : MonoBehaviour
{
    [Header("Link to step navigator")]
    [SerializeField] private StepTabsNavigator navigator;

    [Header("Steps")]
    [SerializeField] private List<Titles> titles = new();

    [Header("Layout & Animation")]
    [SerializeField] private float spacing = 240f;
    [SerializeField] private float duration = 0.35f;
    [SerializeField] private Ease ease = Ease.OutCubic;

    [Header("Emphasis of centered title")]
    [SerializeField] private float sideScale = 0.9f;
    [SerializeField] private float sideAlpha = 0.6f;


    private readonly List<CanvasGroup> _cgs = new();
    private readonly List<Tween> _runningTweens = new();

    private void Awake()
    {
        _cgs.Clear();
        foreach (var rectTrancform in titles)
        {
            if (!rectTrancform.rt) { _cgs.Add(null); continue; }
            var cg = rectTrancform.rt.GetComponent<CanvasGroup>();
            if (!cg) cg = rectTrancform.rt.gameObject.AddComponent<CanvasGroup>();
            _cgs.Add(cg);
        }

        if (navigator != null)
        {
            navigator.onIndexWillChange.AddListener(OnStepChanged);
        }
    }

    private void Start()
    {
        LayoutInstant(navigator != null ? navigator.Index : 0);
    }

    private void OnDestroy()
    {
        if (navigator != null)
        {
            navigator.onIndexWillChange.RemoveListener(OnStepChanged);
        }
        KillAllTweens();
    }

    private void KillAllTweens()
    {
        foreach (var tw in _runningTweens)
            tw?.Kill(false);
        _runningTweens.Clear();
    }

    private void OnStepChanged(int index, int total)
    {
        AnimateTo(index);
    }

    private void LayoutInstant(int index)
    {
        for (int i = 0; i < titles.Count; i++)
        {
            var rectTrancform = titles[i];
            if (!rectTrancform.rt) continue;

            rectTrancform.rt.anchoredPosition = new Vector2((i - index) * spacing, rectTrancform.rt.anchoredPosition.y);
            bool center = (i == index);
            rectTrancform.rt.localScale = Vector3.one * (center ? 1f : sideScale);

            var cg = _cgs[i];
            if (cg) cg.alpha = center ? 1f : sideAlpha;
        }
    }

    private void AnimateTo(int index)
    {
        KillAllTweens();

        for (int i = 0; i < titles.Count; i++)
        {
            var rectTrancform = titles[i];
            if (!rectTrancform.rt) continue;

            bool center = (i == index);
            float targetX = (i - index) * spacing;

            var t1 = rectTrancform.rt.DOAnchorPosX(targetX, duration)
                       .SetEase(ease)
                       .SetUpdate(true);
            _runningTweens.Add(t1);

            var t2 = rectTrancform.rt.DOScale(center ? 1f : sideScale, duration)
                       .SetEase(ease)
                       .SetUpdate(true);
            _runningTweens.Add(t2);

            var cg = _cgs[i];
            if (cg)
            {
                var t3 = cg.DOFade(center ? 1f : sideAlpha, duration)
                          .SetEase(ease)
                          .SetUpdate(true);
                _runningTweens.Add(t3);
            }

            var t4 = rectTrancform.tmp.DOColor(center ? Color.white : Color.gray, duration)
                                    .SetEase(ease).SetUpdate(true);
            _runningTweens.Add(t4);
        }
    }
}
