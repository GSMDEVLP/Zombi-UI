using System.Collections;
using UnityEngine;

public sealed class InstantTransition : ITransition
{
    public IEnumerator In(CanvasGroup cg)  { cg.alpha = 1f; yield break; }
    public IEnumerator Out(CanvasGroup cg) { cg.alpha = 0f; yield break; }
}
