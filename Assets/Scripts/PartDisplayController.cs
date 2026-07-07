using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PartDisplayController : MonoBehaviour
{
    [SerializeField]
    Transform partHolder;
    [SerializeField]
    PartInfoDisplayer partPrefab;

    public int DisplayedPart = 0;
    [SerializeField]
    GridLayoutGroup partLayout;
    public int totalParts;

    public GameLogic gameLogic;
    private OrderController orderController;

    public Dictionary<BodyPart, PartInfoDisplayer> onSceneParts = new();
    public List<BodyPart> helperParts = new();

    Dictionary<Order, PartInfoDisplayer> onSceneOrders = new();
    public List<Order> helperOrder = new();

    public Dictionary<Body, PartInfoDisplayer> onSceneBody= new();
    public List<Body> helperBody = new();

    public Order currentOrder;
    public  BodyPart currentPart;
    public  Body currentBody;
    int part_counter = 1;

    [SerializeField]
    bool isPart,notify,isBody;

    public static List<Body> BODY_BACKUP;
    private ImageSelector selector;

    [Inject]
    public void Construct(GameLogic gl, OrderController oc, ImageSelector s)
    {
        this.gameLogic = gl;
        this.orderController = oc;
        selector = s;
    }

    public void LookAtPart(int partId)
    {
        RectOffset tempPadding = new RectOffset(
        partLayout.padding.left,
        partLayout.padding.right,
        partLayout.padding.top,
        partLayout.padding.bottom);
        tempPadding.bottom = (int)(partLayout.cellSize.y * 2 + partLayout.spacing.y * 2) * partId;

        partLayout.padding = tempPadding;
    }

    public void ChangePart(int amount)
    {
        if(totalParts == 0) return;

        DisplayedPart += amount;
        DisplayedPart = Mathf.Clamp(DisplayedPart, 0, totalParts - 1);
        LookAtPart(DisplayedPart);
        if (notify && isPart)
        {
            currentPart = helperParts[DisplayedPart];
            orderController.selectedPart = currentPart;
            Debug.Log(currentPart);
        }
        else if (notify)
        {
            currentOrder = helperOrder[DisplayedPart];
            orderController.selectedOrder = currentOrder;
            Debug.Log(currentOrder);
        }
        else if (isBody && notify) {
            currentBody = helperBody[DisplayedPart];
            //orderController.selectedBody = currentBody ;
            
            //NOTIFY BODY TO ORDER CONTROLLER
            Debug.Log(currentBody);
        }
    }

    
    public void ClearPartsVisual()
    {
        for (int i = 0; i < partHolder.childCount; i++)
        {
            Destroy(partHolder.GetChild(0).gameObject);
        }
    }


    public void FillPartVisuals(List<BodyPart> parts)
    {
        ClearPartsVisual();
        foreach (BodyPart part in parts)
        {
            AddNewPart(part);
        }

        totalParts = parts.Count;
    }
    public void FillBodyVisuals(List<Body> parts)
    {
        ClearPartsVisual();
        foreach (Body part in parts)
        {
            AddNewBody(part);
        }

        totalParts = parts.Count;
    }

    public void FillOrderVisuals(List<Order> parts)
    {
        ClearPartsVisual();
        foreach (Order part in parts)
        {
            AddNewOrder(part);
        }

        totalParts = parts.Count;
    }

    public bool RemovePart(BodyPart part)
    {
        if (onSceneParts.ContainsKey(part))
        {
            Destroy(onSceneParts[part].gameObject);
            onSceneParts.Remove(part);
            helperParts.Remove(part);
            totalParts -= 1; 
            ChangePart(-1);
            return true;
        }

        return false;
    }
    public bool RemoveOrder(Order order)
    {
        if (onSceneOrders.ContainsKey(order))
        {
            Destroy(onSceneOrders[order].gameObject);
            onSceneOrders.Remove(order);
            helperOrder.Remove(order);
            totalParts -= 1;
            ChangePart(-1);
            return true;
        }

        return false;
    }

    public bool RemoveBody(Body body)
    {
        if (onSceneBody.ContainsKey(body))
        {
            Destroy(onSceneBody[body].gameObject);
            onSceneBody.Remove(body);
            helperBody.Remove(body);
            totalParts -= 1;
            ChangePart(-1);
            return true;
        }

        return false;
    }
    public bool AddNewPart(BodyPart part)
    {
        if (part.name == "DefaultName")
            return false;
        print($"Adding {part.name} with part{part._part}");
        PartInfoDisplayer go = Instantiate(partPrefab, partHolder);
        go.pObj = part;
        go.SetupText(part, gameLogic, part_counter);
        Debug.Log("Добавляю парт " + part.name);
        onSceneParts.Add(part, go);
        helperParts.Add(part);
        totalParts += 1;
        part_counter += 1;
        return true;
    }
    public bool AddNewBody(Body part)
    {
//!!!!!!!!!!!!!!!!!!!!!!!!
        PartInfoDisplayer go = Instantiate(partPrefab, partHolder);
        go.SetupTextBody(part, gameLogic, part_counter,this,selector);
        onSceneBody.Add(part, go);
        helperBody.Add(part);
        totalParts += 1;
        currentBody = part;
        part_counter += 1;
        return true;
    }

    public bool BuyBody(PartInfoDisplayer goNew, Body part )
    {
        PartInfoDisplayer go = Instantiate(goNew, partHolder);
        go.isbackpack = true;
        go.button.GetComponentInChildren<TMPro.TMP_Text>().text = "Сжечь";
        go.button.GetComponent<Image>().color = new Color(1, 0.25f, 0.25f);
        go.SetupTextBody(part, gameLogic, part_counter, this, selector);
        onSceneBody.Add(part, go);
        helperBody.Add(part);
        totalParts += 1;
        currentBody = part;
        part_counter += 1;
        return true;
    }
    public bool AddNewOrder(Order order)
    {

        PartInfoDisplayer go = Instantiate(partPrefab, partHolder);
        go.SetupTextOrder(order, gameLogic, part_counter);
        onSceneOrders.Add(order, go);
        helperOrder.Add(order);
        totalParts += 1;
        part_counter += 1;
        return true;
    }
}
