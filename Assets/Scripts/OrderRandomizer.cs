using UnityEngine;
using System.Collections.Generic;
public class OrderRandomizer : MonoBehaviour
{
    [SerializeField]
    LevelData currentLevelPool;

    public List<Order> GenerateByLevel(int count, LevelData currentLevelPool, List<BodyPart> backpack)
    {

        List<Order> orders = new List<Order>();
        if (backpack.Count > 0)
        {
            Order DefaultPart = GenerateFromBackpack(backpack);
            count -= 1;
        }

        for (int i = 0; i < count; i++)
        {
            Rarity rarity = currentLevelPool.GetRandomRarity();
            Origin origin = currentLevelPool.GetRandomOrigin();
            Part part = currentLevelPool.GetRandomPart();
            VisualParts visualParts = currentLevelPool.GetRandomVisual();

            orders.Add(new Order(part, origin, rarity, visualParts));
        }

        return orders;
    }

    private Order GenerateFromBackpack(List<BodyPart> backpack)
    {
        BodyPart randpart = backpack[Random.Range(0, backpack.Count)];
        return new Order(randpart._part, randpart._partOrigin, randpart._partRarity, randpart._visualParts[Random.Range(0, randpart._visualParts.Count)]);
    }
}
[System.Serializable]
public class Order 
{
    public string orderName = "";
    public Part preferedPart;
    public Origin preferedOrigin;
    public VisualParts preferedVisuals;
    public Rarity preferedRarity;

    public Order(Part p, Origin o, Rarity r, VisualParts vp)
    {
        preferedOrigin = o;
        preferedVisuals = vp;
        preferedRarity = r;
        preferedPart = p;
    }

    public override bool Equals(object obj)
    {
        Order o = (Order)obj;
        Debug.Log(1);
        return preferedPart == o.preferedPart && preferedVisuals == o.preferedVisuals && preferedRarity == o.preferedRarity && preferedOrigin == o.preferedOrigin;
    
    }
    public override string ToString()
    {
        return "Заказ: "+orderName + preferedOrigin.ToDescriptionString();
    }
}
