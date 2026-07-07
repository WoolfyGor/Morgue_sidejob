using System.Collections.Generic;
using UnityEngine;

public class PartRandomizer : MonoBehaviour
{
    [SerializeField]
    LevelData currentLevelPool;


    [SerializeField]
    List<BodyPart> currentLevelPart;

    [SerializeField]
    int PartsToGenerate = 3;


    public List<BodyPart> GenerateDefault(int count)
    {

        List<BodyPart> parts = new List<BodyPart>();
        for (int i = 0; i < count; i++)
        {
            parts.Add(new BodyPart());
        }

        return parts ; 
    }


    public List<BodyPart> GenerateByLevel(int count, LevelData currentLevelPool,Origin bodyOrigin) 
    {
       
        List<BodyPart> parts = new List<BodyPart>();
        for (int i = 0; i < count; i++)
        {
            Rarity rarity = currentLevelPool.GetRandomRarity();
            Origin origin = bodyOrigin;
            Part part = currentLevelPool.GetRandomPart();
            VisualParts visualParts = currentLevelPool.GetRandomVisual();

            parts.Add(new BodyPart(rarity,origin,part,visualParts));
        }

        return parts;
    }

   
}
