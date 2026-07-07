using DG.Tweening;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StarterScript : MonoBehaviour
{
    public ScreenFader fader;
    public AudioSource source;
    public AudioClip clip;
    public Image FaderImg;
    public Image Disc;
    public Image btn;
    public Animator discAnim;
    public void Start()
    {
        StartCoroutine("StartCor");
    }

    IEnumerator StartCor()
    {
        FaderImg.DOFade(0, 4).SetEase(Ease.Linear);
        yield return new WaitForSeconds(4);
        btn.GetComponent<RectTransform>().DOAnchorPos(new Vector2(551,843), 1).SetEase(Ease.Linear);
        Disc.transform.DOLocalRotate(Disc.transform.localRotation.eulerAngles + new Vector3(0, 0, 360), 1).SetLoops(-1);
        source.clip = clip;
        source.Play();
        discAnim.SetTrigger("GoSpin");
        while (source.isPlaying)
        {
            yield return new WaitForSeconds(0.25f);
        }
        fader.Hide(0.75f);
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("GameScene");
    }

}
