using System.Collections;
using UnityEngine;

public sealed class FadeTransition : ITransition
{
    private readonly float _duration;
    public FadeTransition(float duration = 0.25f) => _duration = Mathf.Max(0.001f, duration);

    public IEnumerator In(CanvasGroup cg)
    {
        float t = 0f;
        cg.alpha = 0f;
        while (t < _duration)
        {
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Clamp01(t / _duration);
            yield return null;
        }
        cg.alpha = 1f;
    }

    public IEnumerator Out(CanvasGroup cg)
    {
        float t = 0f;
        float start = cg.alpha;
        while (t < _duration)
        {
            t += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Lerp(start, 0f, t / _duration);
            yield return null;
        }
        cg.alpha = 0f;
    }
}
