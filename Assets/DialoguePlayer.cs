using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;

public class DialoguePlayer : MonoBehaviour
{
    [SerializeField]
    Dialogue currentDialogue;

    [SerializeField]
    TMP_Text dialogueDisplayer;

    bool wasSkipped;

    [SerializeField]
    CanvasGroup dialogueGroup;

    [SerializeField]
    AudioSource audioPlayer;

    [SerializeField]
    float lettersPerSecond = 1.5f;

    [SerializeField]
    GameObject skipableThingy;

    public delegate void NotifyDialogueEnd();
    public NotifyDialogueEnd notify;
    public void StartDialogue(Dialogue dialogueToPlay)
    {
        currentDialogue = dialogueToPlay;
        StartCoroutine("DialoguePlay");
    }

    public IEnumerator DialoguePlay()
    {
        skipableThingy.SetActive(false);
        dialogueGroup.blocksRaycasts = true;
        if (currentDialogue == null)
            yield break;

        dialogueGroup.alpha = 1.0f;
        float speed = 1 / lettersPerSecond;
        for (int i = 0; i < currentDialogue.lines.Count; i++) 
        {

            string displayedLine = "";

            if (currentDialogue.lines[i].voiceOver != null)
            {
                audioPlayer.clip = currentDialogue.lines[i].voiceOver;
                audioPlayer.Play();
            }

            foreach (char c in currentDialogue.lines[i].lineText)
            {
                if (wasSkipped)
                {   
                   dialogueDisplayer.SetText(currentDialogue.lines[i].lineText);
                    wasSkipped = false;
                    break;

                }
                displayedLine += c;
                dialogueDisplayer.SetText(displayedLine);
                yield return new WaitForSeconds(speed);
            }

            skipableThingy.SetActive(true);

            while (!wasSkipped)
            {
                yield return new WaitForEndOfFrame();
            }
            wasSkipped = false;
            skipableThingy.SetActive(false);
        }
        dialogueGroup.alpha = 0;
        dialogueGroup.blocksRaycasts = false;
        notify.Invoke();
}

private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            wasSkipped = true;
        }
    }
}
