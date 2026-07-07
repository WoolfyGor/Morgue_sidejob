using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnergyController : MonoBehaviour
{

    [SerializeField]
    List<Image> lightBlub;
    [SerializeField] Sprite lit, unlit;
    public void UpdateEnergy(int current)
    {
        foreach (var l in lightBlub) {
            l.sprite = unlit;
        }

        for (int i = 0; i < current; i++) {
            lightBlub[i].sprite = lit;
        }
    }
}
