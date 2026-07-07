using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BlobController : MonoBehaviour
{
    [SerializeField]
    RectTransform blobHint;

    [SerializeField]
    float minTime,maxTime;

    public bool clickable;
    Tween t;

    [SerializeField]
    public Button btn;


    public RythmGame rythm;
    private void Start()
    {
        StartCoroutine("DoBlobHint");

        btn.onClick.AddListener(CollectPoint);
    }

    IEnumerator DoBlobHint()
    {
        blobHint.DOScale(3, 0).Complete();
        yield return new WaitForEndOfFrame();

        float time = Random.Range(minTime, maxTime);
        t =  blobHint.DOScale(0, Random.Range(minTime,maxTime));
    }

    private void Update()
    {
        if(blobHint.localScale.x < 1.25f)
        {
            clickable = true;
        }

        if (blobHint.localScale.x < 0.75f)
        {
            DestroyObject();
            rythm.Shake();
        }
    }

    public void CollectPoint()
    {
        rythm.line.positionCount += 1;
        rythm.line.SetPosition(rythm.line.positionCount - 2, transform.position);
        rythm.score += 1;
        DestroyObject();
    }

    public void DestroyObject()
    {
        t.Kill();
        Destroy(gameObject);
    }
}
