using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "LevelData_", menuName = "ScriptableObjects/LevelData", order = 0)]
public class LevelData : ScriptableObject
{
    public Dialogue starterDialogue;
    public Dialogue endDialogue;

    [SerializeField]
    private int level;
    [SerializeField]
    public int harvestableAtStart;
    [SerializeField]
    List<Part> partPool = new List<Part>();

    [SerializeField]
    List<Origin> originPool = new List<Origin>();


    [SerializeField]
    List<VisualParts> visualsPool = new List<VisualParts>();


    [SerializeField]
    List<Rarity> rarityPool = new List<Rarity>();

    public int Level { get => level; set => level = value; }
    public List<Part> PartPool { get => partPool; set => partPool = value; }
    public List<Origin> OriginPool { get => originPool; set => originPool = value; }
    public List<VisualParts> VisualsPool { get => visualsPool; set => visualsPool = value; }
    public List<Rarity> RarityPool { get => rarityPool; set => rarityPool = value; }

    public Rarity GetRandomRarity()
    {
        return rarityPool[Random.Range(0, rarityPool.Count)];
    }
    public Origin GetRandomOrigin()
    {
        return OriginPool[Random.Range(0, OriginPool.Count)];
    }
    public VisualParts GetRandomVisual()
    {
        return VisualsPool[Random.Range(0, VisualsPool.Count)];
    }
    public Part GetRandomPart()
    {
        return PartPool[Random.Range(0, PartPool.Count)];
    }
}


