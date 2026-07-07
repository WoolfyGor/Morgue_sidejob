using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

public class GameLogic : MonoBehaviour
{
    public int Energy = 6;

    PartRandomizer partRandomizer;
    OrderRandomizer orderRandomizer;

    [SerializeField]
    List<BodyPart> backpackPart = new();

    [SerializeField]
    List<Body> harvestableBody;

    [SerializeField]
    LevelData currentLevelPool;
    [SerializeField]
    PartDisplayController pdcBackpack, pdcHarvestable, pdcOrdersWindow, pdcOrdersBagWindow;

    [SerializeField]
    ShowHideMenu harvestable, backpack, orders;

    [SerializeField]
    List<Order> levelOrders;

    [SerializeField]
    List<Body> levelBody;

    int levelScore = 0;
    [SerializeField]
    public static bool foodWasPayed;

    OrderController orderController;

    DialoguePlayer dialoguePlayer;
    private ScreenFader screenFader;
    public static List<(string, int, int, int, int)> currentLevelHistory;
    public static int money;

    [SerializeField]
    TMP_Text textmoney;

    [SerializeField]
    RythmGame rythmGame;
    private BodyGenerator bodyGenerator;
    [SerializeField]
    CinemachineCamera rythmCamera,mainCamera,backdoorCamera,basementCamera;

    [SerializeField]
    Button magicButton;
    bool levelLoading;
    [SerializeField]
    EnergyController energy;
    [Inject]
    public void Construct(
        PartRandomizer partRandomizer,
        OrderRandomizer orderRandomizer,
        OrderController o,
        DialoguePlayer dialogue,
        ScreenFader fader,
        RythmGame rythmGame,
        BodyGenerator body)
    {
        this.partRandomizer = partRandomizer;
        this.orderRandomizer = orderRandomizer;
        orderController = o;
        dialoguePlayer = dialogue;
        screenFader = fader;
        this.rythmGame = rythmGame;
        bodyGenerator = body;
        textmoney.text = money.ToString() ;
    }

    private void Awake()
    {
        screenFader.Show(0);
        GoToMain();
        SetupLevelParts();
        if (foodWasPayed)
            Energy = 6;
        else
            Energy = 4;
        foodWasPayed = false;
        FillHUD();
        if (currentLevelHistory != null)
            currentLevelHistory.Clear();
        currentLevelHistory = null;

        //LoadBackpack();
    }

    private void LoadBackpack()
    {
        if (PartDisplayController.BODY_BACKUP == null)
            return;
        var bodies = PartDisplayController.BODY_BACKUP;
        foreach(var b in bodies)
        {
            TryGetBody(b, true);
        }
        PartDisplayController.BODY_BACKUP.Clear();
        PartDisplayController.BODY_BACKUP = null;
    }

    private void Start()
    {

        if (currentLevelPool.starterDialogue != null)
        {
            screenFader.notifyStartHide += PlayDialogue;
        }


        screenFader.Hide(0.75f);
    }

    private void PlayDialogue()
    {
        dialoguePlayer.StartDialogue(currentLevelPool.starterDialogue);
        dialoguePlayer.notify += LevelUnlock;
    }
    private void OnDestroy()
    {
        dialoguePlayer.notify -= LevelUnlock;
        screenFader.notifyStartHide -= PlayDialogue;
        screenFader.notifyEndShow -= SwapLevel;
    }
    public void LevelUnlock()
    {
        Debug.Log("Закончился диалог");
    }
    public void SetupLevelParts()
    {
        List<Body> bodies = new();
        for (int i = 0; i < 3; i++)
        {
            int parts = UnityEngine.Random.Range(1, 4); // 0..4 не-null частей
            Origin bodyOrigin = currentLevelPool.OriginPool[UnityEngine.Random.Range(0,currentLevelPool.OriginPool.Count)];
            var gen = partRandomizer.GenerateByLevel(parts, currentLevelPool,bodyOrigin);

            // Заглушки для четырёх слотов
            BodyPart leftArm = new BodyPart();
            BodyPart rightArm = new BodyPart();
            BodyPart leftFoot = new BodyPart();
            BodyPart rightFoot = new BodyPart();

            leftArm.name = "Леваярука";
            rightArm.name = "Праваярука";
            leftFoot.name = "ЛеваяНога";
            rightFoot.name = "ПраваяНога";
            var variants = new[] { leftArm, rightArm, leftFoot, rightFoot };
            variants.ToList().Shuffle();
            while (gen.Count < 4)
            {
                gen.Add(null);
            }
            gen.Shuffle();

            var shuffled = variants;

            for (int j = 0; j < parts; j++)
                shuffled[j] = gen[j];

            for (int k = parts; k < 4; k++)
                shuffled[k] = null;

            Body b = bodyGenerator.GenerateBody(shuffled[0], shuffled[1], shuffled[2], shuffled[3], bodyOrigin, gen);
            bodies.Add(b);
        }

        harvestableBody = bodies;
        pdcHarvestable.FillBodyVisuals(harvestableBody);
        levelOrders = orderRandomizer.GenerateByLevel(3, currentLevelPool, backpackPart);
        pdcOrdersWindow.FillOrderVisuals(levelOrders);
    }

    public void TryGetBodyPart(BodyPart p)
    {
        ////TODO: Добавить сохранение партов в скрипте
        Debug.Log($"Пытаюсь добыть кусок {p.ToString()}");
        Energy -= 1;
        FillHUD();
        pdcHarvestable.RemovePart(p);
        pdcBackpack.AddNewPart(p);
        pdcOrdersBagWindow.AddNewPart(p);
        CheckEndEnergy();
    }
    public void TryGetBody(Body b,bool backup = false)
    {
        Debug.Log($"Пытаюсь купить тело {b.name}");
        if (pdcBackpack.helperBody.Count > 2) { 
            Debug.Log("СЛИШКОМ МАЛО МЕСТА");
            return;
        }

        if(!backup)
            Energy -= 1;
        //ПРОВЕРКА ЗАПОЛНЕННОСТИ СКЛАДА

        FillHUD();
        if(pdcHarvestable.onSceneBody.ContainsKey(b))
            pdcBackpack.BuyBody(pdcHarvestable.onSceneBody[b], b);
        if (!backup)
            pdcHarvestable.RemoveBody(b);
        //pdcBackpack.AddNewBody(b);

        levelBody.Add(b);
        //ДОБАВИТЬ ВСЕ ЧАСТИ ЧУВАКА
        //pdcOrdersBagWindow.AddNewBody(b);
        CheckEndEnergy();
    }
    public void PerformOperation()
    {
        Debug.Log("Потратил кусок");
        Energy -= 1;
        CheckEndEnergy();
        FillHUD();
    }

    void CheckEndEnergy()
    {
        if (Energy <= 0)
        {
            if (levelLoading)
                return;
            PartDisplayController.BODY_BACKUP = pdcBackpack.helperBody;
            levelLoading = true;
            currentLevelHistory = orderController.GetScoreHistory();
            screenFader.notifyEndShow += SwapLevel;
            screenFader.Show(0.75f);
        }
    }

    void SwapLevel()
    {
        SceneManager.LoadScene("DayResultScene");
    }

    private void FillHUD()
    {
        energy.UpdateEnergy(Energy);
    }

    public void ShowHarvestable()
    {
        harvestable.Show(harvestable.duration);
        pdcHarvestable.ChangePart(0);
    }
    public void HideHarvestable() => harvestable.Hide(harvestable.duration);

    public void ShowBackpack()
    {
        backpack.Show(backpack.duration);
        pdcBackpack.ChangePart(0);
    }
    public void HideBackpack() => backpack.Hide(backpack.duration);

    public void ShowOrders()
    {
        pdcOrdersBagWindow.ClearPartsVisual();
        pdcOrdersBagWindow.helperParts.Clear();
        pdcOrdersBagWindow.onSceneParts.Clear();
        pdcOrdersBagWindow.totalParts = 0;
        foreach (var b in pdcBackpack.helperBody)
        {
            if (b.LeftArm != null)
                pdcOrdersBagWindow.AddNewPart(b.LeftArm);

            if (b.RightArm != null)
                pdcOrdersBagWindow.AddNewPart(b.RightArm);

            if (b.LeftLeg != null)
                pdcOrdersBagWindow.AddNewPart(b.LeftLeg);

            if (b.RightLeg != null)
                pdcOrdersBagWindow.AddNewPart(b.RightLeg);
        }
        orders.Show(orders.duration);

        pdcOrdersBagWindow.ChangePart(0);
        pdcOrdersWindow.ChangePart(0);
    }
    public void HideOrders() => orders.Hide(orders.duration);

    private void Update()
    {
       /* if (harvestable.KeyDown())
        {
            if (orders.isPlaying)
                return;

            if (harvestable.isHidden)
            {
                harvestable.Show(harvestable.duration);
                pdcHarvestable.LookAtPart(0);
            }
            else
                harvestable.Hide(harvestable.duration);

            if (!orders.isHidden)
                orders.Hide(orders.duration);
        }
       */
       /*
        if (orders.KeyDown())
        {
            if (harvestable.isPlaying)
                return;

            if (orders.isHidden)
            {
                pdcOrdersWindow.ChangePart(0);
                pdcOrdersBagWindow.ChangePart(0);

                orders.Show(orders.duration);
                magicButton.interactable = pdcOrdersBagWindow.helperParts.Count != 0;
            }
            else
                orders.Hide(orders.duration);

            if (!harvestable.isHidden)
                harvestable.Hide(harvestable.duration);
        }*/
    }

    public void PerformOperationEnd(int score, BodyPart part, Order order)
    {
        Debug.Log("Cool");
        pdcOrdersWindow.RemoveOrder(order);
        pdcOrdersWindow.helperOrder.Remove(order);

        pdcOrdersBagWindow.RemovePart(part);
        pdcOrdersBagWindow.helperParts.Remove(part);
        Debug.Log(pdcOrdersBagWindow.helperParts.Contains(part));

        if (pdcBackpack.currentBody.LeftArm == part)
            pdcBackpack.currentBody.LeftArm = null;

        if (pdcBackpack.currentBody.RightArm == part)
            pdcBackpack.currentBody.RightArm = null;

        if (pdcBackpack.currentBody.LeftLeg == part)
            pdcBackpack.currentBody.LeftLeg = null;

        if (pdcBackpack.currentBody.RightLeg == part)
            pdcBackpack.currentBody.RightLeg = null;

        pdcBackpack.onSceneBody[pdcBackpack.currentBody].UpdateBody();
        backpackPart.Remove(part);
        pdcBackpack.RemovePart(part);

        levelScore += score;
        PerformOperation();
    }

    public void StartMiniGame()
    {
        if (orderController.selectedOrder == null || pdcOrdersBagWindow.helperParts.Count == 0)
            return;

        FillHUD();
        orders.Hide(orders.duration);

        rythmCamera.Priority = 1;
        rythmGame.onGameEnd += EndMiniGame;
        rythmGame.Play();
    }

    public void EndMiniGame()
    {
        float completionRate = (float)rythmGame.score / (float)rythmGame.blobs;
        orderController.FinishGame(completionRate);
        rythmCamera.Priority = -1;
        rythmGame.onGameEnd -= EndMiniGame;
        orders.Show(0,true);
        orders.Hide(0);
        /*
        foreach(Body b in pdcBackpack.helperBody)
        {
            if(b.parts.Contains(pdcOrdersBagWindow.currentPart))
            {
                if (b.LeftArm?.name == pdcOrdersBagWindow.currentPart.name)
                    b.LeftArm = null;

                if (b.RightArm?.name == pdcOrdersBagWindow.currentPart.name)
                    b.RightArm = null;

                if (b.LeftLeg?.name == pdcOrdersBagWindow.currentPart.name)
                    b.LeftLeg = null;

                if (b.RightLeg?.name == pdcOrdersBagWindow.currentPart.name)
                    b.RightLeg = null;
            }
        }*/
        Debug.Log("Score:" + completionRate);

    }

    public void GoToBasement()
    {
        rythmCamera.Priority = mainCamera.Priority = backdoorCamera.Priority = basementCamera.Priority = 0;
        basementCamera.Priority = 1;
    }
    public void GoToMain()
    {
        rythmCamera.Priority = mainCamera.Priority = backdoorCamera.Priority = basementCamera.Priority = 0;
        mainCamera.Priority = 1;
    }
    public void GoToBackdoor()
    {
        rythmCamera.Priority = mainCamera.Priority = backdoorCamera.Priority = basementCamera.Priority = 0;
        backdoorCamera.Priority = 1;
    }


    
}
public static class MyListShuffler
{
    private static System.Random rng = new System.Random();
    public static void Shuffle<T>(this IList<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}