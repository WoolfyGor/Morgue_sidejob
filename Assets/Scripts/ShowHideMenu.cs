using DG.Tweening;
using UnityEngine;

public class ShowHideMenu : MonoBehaviour
{
    [SerializeField]
    RectTransform OnPos, OffPost;
    [SerializeField]
    CanvasGroup group;
    [SerializeField]
    RectTransform menu;
    public bool isHidden;
    public bool isPlaying = false;
    [SerializeField]
    public float duration = 1;

    [SerializeField]
    public KeyCode Key = KeyCode.Q;
    public void Hide(float duration)
    {
        if (isPlaying)
            return;
        Sequence seq = DOTween.Sequence();
        isPlaying = true;
        group.blocksRaycasts = group.interactable = false;
        seq.InsertCallback(0,() => menu.DOAnchorPos(OffPost.anchoredPosition, duration));
        seq.Append(group.DOFade(0,duration));
        seq.OnComplete(() => { menu.gameObject.SetActive(false);isPlaying = false; isHidden = true; });
        seq.Play();
        
    }
    public void Show(float duration,bool force = false)
    {
        if (isPlaying)
            return;
        menu.gameObject.SetActive(true);
        Sequence seq = DOTween.Sequence();
        isPlaying = true;
        isHidden = false;
        group.blocksRaycasts = group.interactable = true;
        seq.InsertCallback(0, () => menu.DOAnchorPos(OnPos.anchoredPosition, duration));
        seq.Append(group.DOFade(1, duration ));
        seq.OnComplete(() => {  isPlaying = false; });
        seq.Play();
        if (force)
            seq.Complete();

    }
    private void Awake()
    {
        Hide(0);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    public bool KeyDown()
    {
        return Input.GetKeyDown(Key);
    }
}
