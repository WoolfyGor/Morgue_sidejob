using UnityEngine;
using DG.Tweening;
public class ScreenFader : MonoBehaviour
{
    [SerializeField]
    RectTransform onScreenY,offScrenY;

    [SerializeField]
    GameObject leftCurtain, rightCurtain;
    public delegate void NotifyHider();
    public NotifyHider notifyEndShow; 
    public NotifyHider notifyStartShow; 
    public NotifyHider notifyStartHide;
    public NotifyHider notifyEndHide;

    public void Show(float duration)
    {
        var seq = DOTween.Sequence();
        seq.AppendCallback(()=>leftCurtain.transform.DOLocalMoveY(onScreenY.localPosition.y, duration));
        seq.InsertCallback(duration*0.2f,()=>rightCurtain.transform.DOLocalMoveY(onScreenY.localPosition.y, duration));
        seq.SetEase(Ease.OutBack);
        
        seq.InsertCallback((duration + duration * 0.2f + duration) * 2f, () => notifyEndShow.Invoke());
        if (notifyStartShow != null)
            seq.OnStart(()=>notifyStartShow.Invoke());

        seq.Play();

    }
    public void Hide(float duration)
    {
        var seq = DOTween.Sequence();
        seq.AppendCallback(() => leftCurtain.transform.DOLocalMoveY(offScrenY.localPosition.y, duration));
        seq.InsertCallback(duration * 0.2f, () => rightCurtain.transform.DOLocalMoveY(offScrenY.localPosition.y, duration));
        seq.SetEase(Ease.OutBack);

        seq.InsertCallback((duration + duration * 0.2f + duration) * 2f, () => notifyEndHide.Invoke());
        if (notifyStartHide != null)
            seq.OnStart(() => notifyStartHide.Invoke());

        seq.Play();
    }
}
