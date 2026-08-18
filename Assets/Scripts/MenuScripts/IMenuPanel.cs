using System.Collections;

public interface IMenuPanel
{
    string Id { get; }
    bool IsVisible { get; }
    void ShowImmediate();
    void HideImmediate();
    IEnumerator Show(ITransition transition);
    IEnumerator Hide(ITransition transition);
}

public interface ITransition
{
    IEnumerator In(UnityEngine.CanvasGroup cg);   
    IEnumerator Out(UnityEngine.CanvasGroup cg);  
}
