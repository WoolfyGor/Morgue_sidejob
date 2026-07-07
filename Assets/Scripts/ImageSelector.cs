using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ImageSelector : MonoBehaviour
{
    public TypeSpritesData human;
    public TypeSpritesData vampo;
    public TypeSpritesData fih;
    public TypeSpritesData slime;
    public TypeSpritesData watcher;

    public void SetupSprites(string type, PartInfoDisplayer visual, Body b)
    {
        switch (type)
        {
            case "human": Fill(human, visual, b); break;
            case "vampo": Fill(vampo, visual, b); break;
            case "fish": Fill(fih, visual, b); break;
            case "slime": Fill(slime, visual, b); break;
            case "watcher": Fill(watcher, visual, b); break;
        }
    }
    private void Fill(TypeSpritesData data, PartInfoDisplayer visual, Body b)
    {
        Debug.Log("Filling");
        //Это самое ужастное, что я когда-либо делал в жизни
        var random = new System.Random();

        visual.baseImage.sprite = data.Base;
        visual.baseImage.SetNativeSize();
        int hair = random.Next(data.haircuts.Count);
        //visual.hairImage.sprite = data.haircuts[hair];
        visual.hairImage.enabled = false;
        visual.mediumHair.enabled = false;
        visual.bigHair.enabled = false;
        if(data.haircuts.Count == 3) { 
        switch (hair)
        {
            case 0:
                visual.hairImage.sprite = data.haircuts[hair]; visual.hairImage.enabled = true; break;
            case 1:
                visual.mediumHair.sprite = data.haircuts[hair]; visual.mediumHair.enabled = true; break;
            case 2:
                visual.bigHair.sprite = data.haircuts[hair]; visual.bigHair.enabled = true; break;
        }
        }
        //Спрайты тела
        if (b.RightArm == null || b.RightArm?.name == "DefaultName")
            visual.rightArm.enabled = false;
        else if (b.RightArm?._partRarity == Rarity.Fresh) 
            visual.rightArm.sprite = data.RightArm;
        else if (b.RightArm?._partRarity == Rarity.Bad)
            visual.rightArm.sprite = data.RightArmDamaged;



        if (b.LeftArm == null || b.LeftArm?.name == "DefaultName")
            visual.leftArm.enabled = false;
        else if (b.LeftArm?._partRarity == Rarity.Fresh)
            visual.leftArm.sprite = data.LeftArm;
        else if (b.LeftArm?._partRarity == Rarity.Bad)
            visual.leftArm.sprite = data.LeftArmDamaged;


        if (b.RightLeg == null || b.RightLeg?.name == "DefaultName")
            visual.rightLeg.enabled = false;
        else if (b.RightLeg?._partRarity == Rarity.Fresh)
            visual.rightLeg.sprite = data.RightLeg;
        else if (b.RightLeg?._partRarity == Rarity.Bad)
            visual.rightLeg.sprite = data.RightLegDamaged;


        if (b.LeftLeg == null || b.LeftLeg?.name == "DefaultName")
            visual.leftLeg.enabled = false;
        else if (b.LeftLeg?._partRarity == Rarity.Fresh)
            visual.leftLeg.sprite = data.LeftLeg;
        else if (b.LeftLeg?._partRarity == Rarity.Bad)
            visual.leftLeg.sprite = data.LeftLegDamaged;



        //Визуальные детали

        if ((b.RightArm?._visualParts.Count > 0 && b.RightArm?._visualParts[0] == VisualParts.Clean) || b.RightArm == null || b.RightArm?.name == "DefaultName")
            visual.rightArmVisuals.enabled = false;
        else if (b.RightArm != null && b.RightArm._visualParts.Count > 0)
        {
            if (b.RightArm?._visualParts?[0] == VisualParts.Tatoo)
                visual.rightArmVisuals.sprite = data.rightArmVisuals[0];
            else if (b.RightArm?._visualParts?[0] == VisualParts.Piercing)
                visual.rightArmVisuals.sprite = data.rightArmVisuals[1];
        }
       

        if ((b.LeftArm?._visualParts.Count > 0 && b.LeftArm?._visualParts[0] == VisualParts.Clean) || b.LeftArm == null || b.LeftArm?.name == "DefaultName")
            visual.leftArmVisuals.enabled = false;
        else if(b.LeftArm != null && b.LeftArm._visualParts.Count>0)
        {
            if (b.LeftArm?._visualParts?[0] == VisualParts.Tatoo)
                visual.leftArmVisuals.sprite = data.LeftArmVisuals[0];
            else if (b.LeftArm?._visualParts?[0] == VisualParts.Piercing)
                visual.leftArmVisuals.sprite = data.LeftArmVisuals[1];
        }


        if ((b.RightLeg?._visualParts.Count > 0 && b.RightLeg?._visualParts[0] == VisualParts.Clean) || b.RightLeg == null || b.RightLeg?.name == "DefaultName")
            visual.rightLegVisuals.enabled = false;
        else if (b.RightLeg != null && b.RightLeg._visualParts.Count > 0)
        {
            if (b.RightLeg?._visualParts?[0] == VisualParts.Tatoo)
                visual.rightLegVisuals.sprite = data.rightLegVisuals[0];
            else if (b.RightLeg?._visualParts?[0] == VisualParts.Piercing)
                visual.rightLegVisuals.sprite = data.rightLegVisuals[1];
        }
       


        if ((b.LeftLeg?._visualParts.Count > 0 && b.LeftLeg?._visualParts[0] == VisualParts.Clean) || b.LeftLeg == null || b.LeftLeg?.name == "DefaultName")
            visual.LeftLegVisuals.enabled = false;
        else if (b.LeftLeg != null && b.LeftLeg._visualParts.Count > 0)
        {
            if (b.LeftLeg?._visualParts?[0] == VisualParts.Tatoo)
                visual.LeftLegVisuals.sprite = data.LeftLegVisuals[0];
            else if (b.LeftLeg?._visualParts?[0] == VisualParts.Piercing)
                visual.LeftLegVisuals.sprite = data.LeftLegVisuals[1];
        }
       
    }
}
[System.Serializable]
public class TypeSpritesData
{
    public Sprite Base;
    public List<Sprite> haircuts;

    public Sprite RightArm;
    public Sprite RightArmDamaged;
    public List<Sprite> rightArmVisuals = new();

    public Sprite LeftArm;
    public Sprite LeftArmDamaged;
    public List<Sprite> LeftArmVisuals = new();
    public Sprite LeftLeg;
    public Sprite LeftLegDamaged;
    public List<Sprite> LeftLegVisuals = new();
    public Sprite RightLeg;
    public Sprite RightLegDamaged;
    public List<Sprite> rightLegVisuals = new();
}