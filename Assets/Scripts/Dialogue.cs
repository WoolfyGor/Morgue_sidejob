using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Dialogue_", menuName = "ScriptableObjects/Dialogue", order = 0)]
public class Dialogue : ScriptableObject
{
    public List<DialogueLine> lines;
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    [TextArea()]
    public string lineText;
    public AudioClip voiceOver;

}
