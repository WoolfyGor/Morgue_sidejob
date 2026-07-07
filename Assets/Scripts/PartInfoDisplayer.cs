using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine.UI;
using Zenject;

public class PartInfoDisplayer : MonoBehaviour
{

    public TMP_Text title, part, rarity, visualDetails, origin;

    public Button button;
    public BodyPart pObj;
    Order oObj;
    Body body;

    [SerializeField]
    public Image baseImage, hairImage, leftArm, rightArm, leftLeg, rightLeg, LeftLegVisuals, rightLegVisuals, leftArmVisuals, rightArmVisuals;
    public Image mediumHair, bigHair, fishFIX;
    ImageSelector selector;


    public bool isbackpack;
    public void SetupText(BodyPart partObj, GameLogic gl, int counter = 0)
    {
        pObj = partObj;
        title.text = $"Донор: {partObj.name.Split('.')[1]}";
        part.text = $"Часть тела: {partObj._part.ToDescriptionString()}";
        rarity.text = $"Состояние: {partObj._partRarity.ToDescriptionString()}";
        origin.text = $"Происхождение: {partObj._partOrigin.ToDescriptionString()}";
        string desc = "Украшения:\n";
        foreach (var vp in partObj._visualParts)
        {
            desc += vp.ToDescriptionString() + "\n";
        }
        visualDetails.text = desc;



        if (button != null)
            button.onClick.AddListener(() => gl.TryGetBodyPart(pObj));

    }
    public void SetupTextOrder(Order partObj, GameLogic gl, int counter = 0)
    {
        title.text = $"Заказ {partObj.orderName}" ;
        part.text = $"Часть тела: {partObj.preferedPart.ToDescriptionString()}";
        rarity.text = $"Желаемое качетсво: {partObj.preferedRarity.ToDescriptionString()}";
        origin.text = $"Желаемое происхождение {partObj.preferedOrigin.ToDescriptionString()}";
        string desc = "Хочет украшения:\n";

        desc += partObj.preferedVisuals.ToDescriptionString() + "\n";

        visualDetails.text = desc;

        oObj = partObj;

        //if (button != null)
        //button.onClick.AddListener(() => gl.TryGetBodyPart(pObj));

    }
    public void SetupTextBody(Body partObj, GameLogic gl, int counter = 0, PartDisplayController pcdBody = null, ImageSelector s = null)
    {
        title.text = partObj.name;
        part.text = "Возраст: " + partObj.age.ToString();
        rarity.text = partObj.work;
        origin.text = partObj.death_cause;
        visualDetails.text = partObj.bio;
        body = partObj;
        selector = s;
        if (isbackpack && button != null)
        {
            button.onClick.AddListener(() => pcdBody.RemoveBody(body));
        }
        else if (button != null)
            button.onClick.AddListener(() => gl.TryGetBody(body));

        SetupImage();
    }
    public void UpdateBody()
    {
        if (body.LeftArm == null || body.LeftArm?.name == "DefaultName")
        {
            leftArm.enabled = false;
            leftArmVisuals.enabled = false;
        }
        if (body.RightArm == null || body.RightArm?.name == "DefaultName")
        {
            rightArm.enabled = false;
            rightArmVisuals.enabled = false;
        }
        if (body.LeftLeg == null || body.LeftLeg?.name == "DefaultName")
        {
            leftLeg.enabled = false;
            LeftLegVisuals.enabled = false;
        }
        if (body.RightLeg == null || body.RightLeg?.name == "DefaultName")
        {
            rightLeg.enabled = false;
            rightLegVisuals.enabled = false;
        }
    }
    public void SetupImage()
    {
        switch (body.bodyOrigin)
        {
            case Origin.Human:
                selector.SetupSprites("human", this, body); break;

            case Origin.Vampo:
                selector.SetupSprites("vampo", this, body); break;
            case Origin.Slime:
                selector.SetupSprites("slime", this, body); break;
            case Origin.Watcher:
                selector.SetupSprites("watcher", this, body); break;

            case Origin.Fish:
                {
                    selector.SetupSprites("fish", this, body);
                    break;
                }
        }

    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveAllListeners();
    }
}
