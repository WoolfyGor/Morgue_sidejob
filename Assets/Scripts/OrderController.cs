using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class OrderController : MonoBehaviour
{
    public Order selectedOrder;
    public BodyPart selectedPart;
    public PartDisplayController ordersSource, partSource;

    GameLogic gameLogic;

    [SerializeField]
    public List<(string,int, int, int, int)> scores = new();

    [SerializeField]
    RythmGame rythmGame;

    [Inject]
    void Construct(GameLogic gl, RythmGame rg)
    {
        gameLogic = gl;
        rythmGame = rg;
    }

    public void StartGame()
    {
        selectedOrder = ordersSource.currentOrder;
        selectedPart = partSource.currentPart;
        gameLogic.StartMiniGame();
    }

    public void FinishGame(float multiplier)
    {
        int score = CalculateScore(selectedOrder,selectedPart);
        score  = (int)(score * (multiplier + 1.5f));
        gameLogic.PerformOperationEnd(score, selectedPart, selectedOrder);
    }

    public int CalculateScore(Order order,BodyPart part)
    {
        int pScore = order.preferedPart == part._part? 1 : 0;
        int oScore = order.preferedOrigin == part._partOrigin? 1 : 0;
        int rScore = order.preferedRarity== part._partRarity? 1 : 0;
        int vsScore = part._visualParts.Contains(order.preferedVisuals) ? 1 : 0;

        scores.Add((order.orderName,pScore,oScore,rScore,vsScore));

        Debug.Log($"Total Score:\n Part: {pScore}\nOrigin:{oScore}\nRarity:{rScore}\nVisuals{vsScore}\n Total:{pScore + oScore + rScore + vsScore}");
        return pScore + oScore + rScore + vsScore;
    }

    public List<(string, int, int, int, int)> GetScoreHistory()
    {
        return scores;
    }
}
