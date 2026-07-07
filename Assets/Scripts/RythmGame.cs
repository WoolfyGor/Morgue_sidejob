using DG.Tweening;
using System.Collections;
using UnityEngine;

public class RythmGame : MonoBehaviour
{
    [SerializeField]
    BlobController randomBlob;

    [SerializeField]
    RectTransform left, right, top, bottom;
    
    [SerializeField]
    public int blobs = 15;

    [SerializeField]
    float blobDelay = 0.5f;

    [SerializeField]
    Transform parent;

    [SerializeField]
    public int score = 0;
    [SerializeField]
    RectTransform rect;

    public delegate void GameEnd();
    public GameEnd onGameEnd;
    [SerializeField]
    public LineRenderer line;

    [SerializeField]
    TMPro.TMP_Text multiplierText;
    [SerializeField]
    Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }
    public void Play()
    {
        
        blobs = Random.Range(10, 15);
        blobDelay = Random.Range(0.45f, 0.75f);
        StartCoroutine("StartGame");
        
    }
    
    IEnumerator StartGame()
    {
        score = 0;
        yield return new WaitForSeconds(1);
        for (int i = 0; i < blobs; i++) 
        {
            BlobController go = Instantiate(randomBlob, parent);
            go.GetComponent<RectTransform>().anchoredPosition = new Vector2(Random.Range(left.anchoredPosition.x, right.anchoredPosition.x), Random.Range(bottom.anchoredPosition.y, top.anchoredPosition.y));
            go.rythm = this;
            yield return new WaitForSeconds(blobDelay);
        }

        yield return new WaitForSeconds(2);
        line.positionCount = 1;
        onGameEnd.Invoke();
    }

    public void Shake()
    {
        rect.DOShakePosition(5, 5);
    }

    void Update()
    {
        float multi = ((float)score / (float)blobs) + 1f;
        multiplierText.SetText($"Множитель: {multi.ToString("0.00")}");
        Vector2 point = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        line.SetPosition(line.positionCount - 1, point);
        
    }

}
