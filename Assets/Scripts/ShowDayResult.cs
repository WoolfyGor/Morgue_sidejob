using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ShowDayResult : MonoBehaviour
{
    [SerializeField]
    public List<(string, int, int, int, int)> scores = new();

    string text = "{0}\r\nКонечность {1} Происхождение {2}\r\nСвежесть {3} Украшения {4}";

    [SerializeField]
    TMPro.TMP_Text resultText,moneyText;

    [SerializeField]
    Transform resultHolder;

    [SerializeField]
    float resultDelay = 0.5f;
    int newBalance, tempPrice = 0;
    [SerializeField]
    Toggle food, electricity;

    [SerializeField]
    GameObject spendingHolder;
    [SerializeField]
    ScreenFader fader;

    private void Awake()
    {
        newBalance = GameLogic.money;
        moneyText.text = newBalance.ToString();
        spendingHolder.SetActive(true);
    }
    void Start()
    {
        scores = GameLogic.currentLevelHistory;
        StartCoroutine("ShowData");
    }

    IEnumerator ShowData()
    {
        food.interactable = false;
        electricity.interactable = false;
        fader.Hide(0.75f);
        yield return new WaitForSeconds(1);
        for (int i = 0; i < scores.Count; i++)
        {
            var result = scores[i];
            string desc = string.Format(text, result.Item1, result.Item2, result.Item3, result.Item4, result.Item5);
            TMP_Text go = Instantiate(resultText, resultHolder);
            go.SetText(desc);
            int tempScore = result.Item2 + result.Item3 + result.Item4 + result.Item5;
            newBalance += tempScore * 30;
            moneyText.text ="Баланс: "+ newBalance.ToString();
            yield return new WaitForSeconds(resultDelay);
        }
        UpdatePrice();
        UpdateContinueButtonState();
        spendingHolder.SetActive(true);

    }

    public void UpdatePrice()
    {
        string line = "Баланс: " + newBalance.ToString();

        int tempPrice = ((electricity.isOn ? 1 : 0)) * 25;
        tempPrice += 50;
        if (tempPrice != 0) { 
            line = line + $" (-{tempPrice}$)";
           
        }
        this.tempPrice = tempPrice;
        moneyText.text = line;
        UpdateContinueButtonState();
    }
    bool isClicked = false;
    public void StartNextDay()
    {
        if (isClicked)
            return;

        isClicked = true;
        fader.notifyEndShow += SwapLevel;
        fader.Show(0.75f);

        GameLogic.money = newBalance - tempPrice;

    }
    private void SwapLevel()
    {
        if(newBalance >= 500)
        {
            SceneManager.LoadScene("EndingScene");
        }
        else { 
        SceneManager.LoadScene("GameScene");
        }
    }
    private void OnDestroy()
    {
        fader.notifyEndShow -= SwapLevel;
    }
    public void UpdateContinueButtonState()
    {
        if (newBalance - tempPrice - 25 < 0)
        {
            if (!electricity.isOn)
            {
                electricity.interactable = false;
            }
            if (!food.isOn)
                food.interactable = false;
        }
        else
        {
            electricity.interactable = true;
            food.interactable = true;
        }
    }
}
