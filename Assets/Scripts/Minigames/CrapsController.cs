using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class CrapsController : MonoBehaviour
{
    [Header("Dice Sprites (1-6)")]
    public List<Sprite> DiceSprites;

    private enum BetType { None, Under7, Seven, Over7 }
    private BetType m_SelectedBet = BetType.None;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;
    private Button m_RollButton;

    private Button m_BetUnder7Button;
    private Button m_BetSevenButton;
    private Button m_BetOver7Button;

    private Label m_Under7Overlay;
    private Label m_SevenOverlay;
    private Label m_Over7Overlay;

    private VisualElement m_Dice1;
    private VisualElement m_Dice2;

    private bool m_IsGameActive;
    private bool m_ForceWin = false;

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("CrapsPanel");
        m_StatusLabel = root.Q<Label>("CrapsStatus");
        m_ResultLabel = root.Q<Label>("CrapsResultLabel");
        m_RollButton = root.Q<Button>("CrapsRollButton");

        m_BetUnder7Button = root.Q<Button>("BetUnder7");
        m_BetSevenButton = root.Q<Button>("BetSeven");
        m_BetOver7Button = root.Q<Button>("BetOver7");

        m_Under7Overlay = root.Q<Label>("Under7_Overlay");
        m_SevenOverlay = root.Q<Label>("Seven_Overlay");
        m_Over7Overlay = root.Q<Label>("Over7_Overlay");

        m_Dice1 = root.Q<VisualElement>("Dice1");
        m_Dice2 = root.Q<VisualElement>("Dice2");

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || m_RollButton == null ||
            m_BetUnder7Button == null || m_BetSevenButton == null || m_BetOver7Button == null ||
            m_Under7Overlay == null || m_SevenOverlay == null || m_Over7Overlay == null ||
            m_Dice1 == null || m_Dice2 == null)
        {
            Debug.LogError("Craps UI not configured! Check names in GameUI.uxml.");
            return;
        }

        m_BetUnder7Button.clicked += () => SelectBet(BetType.Under7);
        m_BetSevenButton.clicked += () => SelectBet(BetType.Seven);
        m_BetOver7Button.clicked += () => SelectBet(BetType.Over7);
        m_RollButton.clicked += OnRollClicked;

        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_IsGameActive = true;
        m_ForceWin = forceWin;

        m_StatusLabel.text = "Place your bet!";
        m_ResultLabel.style.display = DisplayStyle.None;
        SetInputsEnabled(true);

        SelectBet(BetType.None);

        if (DiceSprites != null && DiceSprites.Count >= 6)
        {
            m_Dice1.style.backgroundImage = new StyleBackground(DiceSprites[0]);
            m_Dice2.style.backgroundImage = new StyleBackground(DiceSprites[0]);
        }

        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void SelectBet(BetType bet)
    {
        if (!m_IsGameActive) return;
        m_SelectedBet = bet;

        m_Under7Overlay.style.display = DisplayStyle.None;
        m_SevenOverlay.style.display = DisplayStyle.None;
        m_Over7Overlay.style.display = DisplayStyle.None;

        switch (bet)
        {
            case BetType.Under7:
                m_Under7Overlay.style.display = DisplayStyle.Flex;
                break;
            case BetType.Seven:
                m_SevenOverlay.style.display = DisplayStyle.Flex;
                break;
            case BetType.Over7:
                m_Over7Overlay.style.display = DisplayStyle.Flex;
                break;
        }
    }

    private void OnRollClicked()
    {
        if (!m_IsGameActive) return;

        if (m_SelectedBet == BetType.None)
        {
            m_StatusLabel.text = "You must choose a bet!";
            return;
        }

        m_IsGameActive = false;
        SetInputsEnabled(false);
        m_StatusLabel.text = "Rolling the dice...";

        StartCoroutine(RollDice());
    }

    private IEnumerator RollDice()
    {
        float animationDuration = 2.0f;
        float startTime = Time.time;
        float updateInterval = 0.05f;

        while (Time.time - startTime < animationDuration)
        {
            if (DiceSprites != null && DiceSprites.Count >= 6)
            {
                m_Dice1.style.backgroundImage = new StyleBackground(DiceSprites[Random.Range(0, 6)]);
                m_Dice2.style.backgroundImage = new StyleBackground(DiceSprites[Random.Range(0, 6)]);
            }
            yield return new WaitForSeconds(updateInterval);
        }

        int roll1 = Random.Range(1, 7);
        int roll2 = Random.Range(1, 7);

        if (m_ForceWin)
        {
            if (m_SelectedBet == BetType.Under7) { roll1 = 2; roll2 = 3; }
            else if (m_SelectedBet == BetType.Seven) { roll1 = 3; roll2 = 4; }
            else if (m_SelectedBet == BetType.Over7) { roll1 = 5; roll2 = 4; }
            m_StatusLabel.text = "A lucky roll!";
        }

        int total = roll1 + roll2;

        m_Dice1.style.backgroundImage = new StyleBackground(DiceSprites[roll1 - 1]);
        m_Dice2.style.backgroundImage = new StyleBackground(DiceSprites[roll2 - 1]);

        bool isWin = false;
        if (m_SelectedBet == BetType.Under7 && total < 7) isWin = true;
        else if (m_SelectedBet == BetType.Seven && total == 7) isWin = true;
        else if (m_SelectedBet == BetType.Over7 && total > 7) isWin = true;

        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";

        if (isWin)
        {
            if (!m_ForceWin) m_StatusLabel.text = $"You won! Total: {total}";
            lifeChange = Random.Range(10, 21);
            obsessionChange = -Random.Range(10f, 15f);
            moneyChange = Random.Range(30, 61);
            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            m_StatusLabel.text = $"You lost! Total: {total}";
            lifeChange = -Random.Range(10, 16);
            obsessionChange = Random.Range(10f, 15f);
            moneyChange = -Random.Range(15, 31);
            resultMsg = $"Penalty: {lifeChange} Life, +{obsessionChange:F0} Obsession, {moneyChange} Money";
        }

        EndGame(isWin, lifeChange, obsessionChange, moneyChange, resultMsg);
    }

    private void EndGame(bool didWin, int lifeChange, float obsessionChange, int moneyChange, string resultText)
    {
        m_ResultLabel.text = resultText;
        m_ResultLabel.style.display = DisplayStyle.Flex;

        m_ResultLabel.style.color = didWin
            ? new StyleColor(new Color(0.5f, 1f, 0.5f))
            : new StyleColor(new Color(1f, 0.5f, 0.5f));

        StartCoroutine(CloseAfterDelay(lifeChange, obsessionChange, moneyChange));
    }

    private IEnumerator CloseAfterDelay(int lifeChange, float obsessionChange, int moneyChange)
    {
        yield return new WaitForSeconds(4.0f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndCrapsMinigame(lifeChange, obsessionChange, moneyChange);
    }

    private void SetInputsEnabled(bool isEnabled)
    {
        m_BetUnder7Button.SetEnabled(isEnabled);
        m_BetSevenButton.SetEnabled(isEnabled);
        m_BetOver7Button.SetEnabled(isEnabled);
        m_RollButton.SetEnabled(isEnabled);
    }
}