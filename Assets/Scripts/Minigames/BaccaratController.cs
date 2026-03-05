using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class BaccaratController : MonoBehaviour
{
    [Header("Card Sprites")]
    public Sprite CardBackSprite;
    public List<Sprite> CardFaceSprites;

    private enum BetType { None, Player, Banker, Tie }
    private BetType m_SelectedBet = BetType.None;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;

    private Button m_BetPlayerButton;
    private Button m_BetBankerButton;
    private Button m_BetTieButton;
    
    private Label m_PlayerOverlay;
    private Label m_BankerOverlay;
    private Label m_TieOverlay;

    private VisualElement m_PlayerCard1, m_PlayerCard2, m_PlayerCard3;
    private VisualElement m_BankerCard1, m_BankerCard2, m_BankerCard3;
    private Label m_PlayerTotalLabel, m_BankerTotalLabel;

    private bool m_IsGameActive;
    private bool m_ForceWin = false;

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("BaccaratPanel");
        m_StatusLabel = root.Q<Label>("BaccaratStatus");
        m_ResultLabel = root.Q<Label>("BaccaratResultLabel");

        m_BetPlayerButton = root.Q<Button>("BetPlayer");
        m_BetBankerButton = root.Q<Button>("BetBanker");
        m_BetTieButton = root.Q<Button>("BetTie");

        m_PlayerOverlay = root.Q<Label>("Player_Overlay");
        m_BankerOverlay = root.Q<Label>("Banker_Overlay");
        m_TieOverlay = root.Q<Label>("Tie_Overlay");

        m_PlayerCard1 = root.Q<VisualElement>("PlayerCard1");
        m_PlayerCard2 = root.Q<VisualElement>("PlayerCard2");
        m_PlayerCard3 = root.Q<VisualElement>("PlayerCard3");
        m_BankerCard1 = root.Q<VisualElement>("BankerCard1");
        m_BankerCard2 = root.Q<VisualElement>("BankerCard2");
        m_BankerCard3 = root.Q<VisualElement>("BankerCard3");
        
        m_PlayerTotalLabel = root.Q<Label>("PlayerTotalLabel");
        m_BankerTotalLabel = root.Q<Label>("BankerTotalLabel");

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null ||
            m_BetPlayerButton == null || m_BetBankerButton == null || m_BetTieButton == null ||
            m_PlayerOverlay == null || m_BankerOverlay == null || m_TieOverlay == null ||
            m_PlayerCard1 == null || m_PlayerCard2 == null || m_PlayerCard3 == null ||
            m_BankerCard1 == null || m_BankerCard2 == null || m_BankerCard3 == null ||
            m_PlayerTotalLabel == null || m_BankerTotalLabel == null)
        {
            Debug.LogError("Baccarat UI not configured! Check names in GameUI.uxml.");
            return;
        }

        m_BetPlayerButton.clicked += () => OnBetPlaced(BetType.Player);
        m_BetBankerButton.clicked += () => OnBetPlaced(BetType.Banker);
        m_BetTieButton.clicked += () => OnBetPlaced(BetType.Tie);
        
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

        StyleBackground cardBack = new StyleBackground(CardBackSprite);
        m_PlayerCard1.style.backgroundImage = cardBack;
        m_PlayerCard2.style.backgroundImage = cardBack;
        m_PlayerCard3.style.visibility = Visibility.Hidden;
        m_BankerCard1.style.backgroundImage = cardBack;
        m_BankerCard2.style.backgroundImage = cardBack;
        m_BankerCard3.style.visibility = Visibility.Hidden;
        
        m_PlayerTotalLabel.text = "Total: 0";
        m_BankerTotalLabel.text = "Total: 0";
        
        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void SelectBet(BetType bet)
    {
        m_SelectedBet = bet;

        m_PlayerOverlay.style.display = DisplayStyle.None;
        m_BankerOverlay.style.display = DisplayStyle.None;
        m_TieOverlay.style.display = DisplayStyle.None;

        switch (bet)
        {
            case BetType.Player:
                m_PlayerOverlay.style.display = DisplayStyle.Flex;
                break;
            case BetType.Banker:
                m_BankerOverlay.style.display = DisplayStyle.Flex;
                break;
            case BetType.Tie:
                m_TieOverlay.style.display = DisplayStyle.Flex;
                break;
        }
    }

    private void OnBetPlaced(BetType bet)
    {
        if (!m_IsGameActive) return;

        SelectBet(bet);
        m_IsGameActive = false;
        SetInputsEnabled(false);
        m_StatusLabel.text = "Dealing cards...";
        
        StartCoroutine(DealCards());
    }

    private IEnumerator DealCards()
    {
        int pTotal = 0;
        int bTotal = 0;

        yield return new WaitForSeconds(1.0f);

        int pCard1Rank;
        int pCard2Rank;
        int bCard1Rank;
        int bCard2Rank;

        int? pCard3Val = null;
        int pCard3Rank = 0;
        int bCard3Rank = 0;
        
        if (m_ForceWin)
        {
            switch (m_SelectedBet)
            {
                case BetType.Player: 
                    pCard1Rank = 3; pCard2Rank = 3; pCard3Rank = 0; 
                    bCard1Rank = 2; bCard2Rank = 3; bCard3Rank = 0;
                    pTotal = 9; 
                    bTotal = 8; 
                    break;
                case BetType.Banker: 
                    pCard1Rank = 2; pCard2Rank = 3; pCard3Rank = 0;
                    bCard1Rank = 3; bCard2Rank = 3; bCard3Rank = 0; 
                    pTotal = 8; 
                    bTotal = 9; 
                    break;
                case BetType.Tie: 
                    pCard1Rank = 2; pCard2Rank = 3; pCard3Rank = 0;
                    bCard1Rank = 2; bCard2Rank = 3; bCard3Rank = 0; 
                    pTotal = 8; 
                    bTotal = 8; 
                    break;
                default: 
                    pCard1Rank = 0; pCard2Rank = 0; bCard1Rank = 0; bCard2Rank = 0;
                    pTotal = 2; bTotal = 2;
                    break;
            }
            
            m_PlayerCard1.style.backgroundImage = new StyleBackground(CardFaceSprites[pCard1Rank]);
            yield return new WaitForSeconds(0.5f);
            m_BankerCard1.style.backgroundImage = new StyleBackground(CardFaceSprites[bCard1Rank]);
            yield return new WaitForSeconds(0.5f);
            m_PlayerCard2.style.backgroundImage = new StyleBackground(CardFaceSprites[pCard2Rank]);
            yield return new WaitForSeconds(0.5f);
            m_BankerCard2.style.backgroundImage = new StyleBackground(CardFaceSprites[bCard2Rank]);
            yield return new WaitForSeconds(0.5f);
            
            m_PlayerCard3.style.visibility = Visibility.Visible;
            m_PlayerCard3.style.backgroundImage = new StyleBackground(CardFaceSprites[pCard3Rank]);
            yield return new WaitForSeconds(0.5f);
            m_BankerCard3.style.visibility = Visibility.Visible;
            m_BankerCard3.style.backgroundImage = new StyleBackground(CardFaceSprites[bCard3Rank]);
            
            m_PlayerTotalLabel.text = $"Total: {pTotal}";
            m_BankerTotalLabel.text = $"Total: {bTotal}";
            m_StatusLabel.text = "A lucky, forced hand!";
            
            yield return new WaitForSeconds(2.0f);
            DetermineWinner(pTotal, bTotal);
            yield break;
        }

        pCard1Rank = Random.Range(0, 13);
        pCard2Rank = Random.Range(0, 13);
        bCard1Rank = Random.Range(0, 13);
        bCard2Rank = Random.Range(0, 13);

        int pCard1Val = GetCardValue(pCard1Rank);
        int pCard2Val = GetCardValue(pCard2Rank);
        int bCard1Val = GetCardValue(bCard1Rank);
        int bCard2Val = GetCardValue(bCard2Rank);

        m_PlayerCard1.style.backgroundImage = new StyleBackground(CardFaceSprites[pCard1Rank]);
        yield return new WaitForSeconds(0.5f);
        m_BankerCard1.style.backgroundImage = new StyleBackground(CardFaceSprites[bCard1Rank]);
        yield return new WaitForSeconds(0.5f);
        m_PlayerCard2.style.backgroundImage = new StyleBackground(CardFaceSprites[pCard2Rank]);
        yield return new WaitForSeconds(0.5f);
        m_BankerCard2.style.backgroundImage = new StyleBackground(CardFaceSprites[bCard2Rank]);

        pTotal = (pCard1Val + pCard2Val) % 10;
        bTotal = (bCard1Val + bCard2Val) % 10;
        
        m_PlayerTotalLabel.text = $"Total: {pTotal}";
        m_BankerTotalLabel.text = $"Total: {bTotal}";
        yield return new WaitForSeconds(1.5f);

        if (pTotal == 8 || pTotal == 9 || bTotal == 8 || bTotal == 9)
        {
            m_StatusLabel.text = "Natural! Game over.";
            yield return new WaitForSeconds(1.5f);
            DetermineWinner(pTotal, bTotal);
            yield break;
        }

        if (pTotal <= 5)
        {
            m_StatusLabel.text = "Player draws the 3rd card...";
            pCard3Rank = Random.Range(0, 13);
            pCard3Val = GetCardValue(pCard3Rank);
            m_PlayerCard3.style.visibility = Visibility.Visible;
            m_PlayerCard3.style.backgroundImage = new StyleBackground(CardFaceSprites[pCard3Rank]);
            pTotal = (pTotal + pCard3Val.Value) % 10;
            m_PlayerTotalLabel.text = $"Total: {pTotal}";
            yield return new WaitForSeconds(1.5f);
        }
        else
        {
            m_StatusLabel.text = "Player stands.";
            yield return new WaitForSeconds(1.5f);
        }

        bool bankerDraws = false;
        
        if (bTotal <= 2)
        {
            bankerDraws = true;
        }
        else if (bTotal == 3)
        {
            if (pCard3Val == null || (pCard3Val.Value != 8)) bankerDraws = true;
        }
        else if (bTotal == 4)
        {
            if (pCard3Val != null && (pCard3Val.Value >= 2 && pCard3Val.Value <= 7)) bankerDraws = true;
        }
        else if (bTotal == 5)
        {
            if (pCard3Val != null && (pCard3Val.Value >= 4 && pCard3Val.Value <= 7)) bankerDraws = true;
        }
        else if (bTotal == 6)
        {
            if (pCard3Val != null && (pCard3Val.Value == 6 || pCard3Val.Value == 7)) bankerDraws = true;
        }

        if (bankerDraws)
        {
            m_StatusLabel.text = "Banker draws the 3rd card...";
            bCard3Rank = Random.Range(0, 13);
            int bCard3Val = GetCardValue(bCard3Rank);
            m_BankerCard3.style.visibility = Visibility.Visible;
            m_BankerCard3.style.backgroundImage = new StyleBackground(CardFaceSprites[bCard3Rank]);
            bTotal = (bTotal + bCard3Val) % 10;
            m_BankerTotalLabel.text = $"Total: {bTotal}";
            yield return new WaitForSeconds(1.5f);
        }
        else
        {
            m_StatusLabel.text = "Banker stands.";
            yield return new WaitForSeconds(1.5f);
        }

        m_StatusLabel.text = "Final result...";
        yield return new WaitForSeconds(1.0f);
        DetermineWinner(pTotal, bTotal);
    }
    
    private int GetCardValue(int cardRank)
    {
        if (cardRank == 0) return 1;
        
        if (cardRank >= 9) return 0;
        
        return cardRank + 1;
    }

    private void DetermineWinner(int playerTotal, int bankerTotal)
    {
        GameResult result;
        if (playerTotal > bankerTotal) result = GameResult.PlayerWin;
        else if (bankerTotal > playerTotal) result = GameResult.BankerWin;
        else result = GameResult.Tie;

        bool isWin = false;
        if (m_SelectedBet == BetType.Player && result == GameResult.PlayerWin) isWin = true;
        else if (m_SelectedBet == BetType.Banker && result == GameResult.BankerWin) isWin = true;
        else if (m_SelectedBet == BetType.Tie && result == GameResult.Tie) isWin = true;
        
        if (m_ForceWin) isWin = true; 
        
        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";

        if (isWin)
        {
            m_StatusLabel.text = $"You won betting on {m_SelectedBet}!";
            lifeChange = Random.Range(15, 31);
            obsessionChange = -Random.Range(10f, 21f);
            moneyChange = Random.Range(40, 81);
            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            m_StatusLabel.text = $"You lost! (Result: {result})";
            lifeChange = -Random.Range(10, 16);
            obsessionChange = Random.Range(10f, 21f);
            moneyChange = -Random.Range(20, 41);
            resultMsg = $"Penalty: {lifeChange} Life, +{obsessionChange:F0} Obsession, {moneyChange} Money";
        }
        
        EndGame(isWin, lifeChange, obsessionChange, moneyChange, resultMsg);
    }
    
    private enum GameResult { PlayerWin, BankerWin, Tie }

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
        yield return new WaitForSeconds(4.5f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndBaccaratMinigame(lifeChange, obsessionChange, moneyChange);
    }
    
    private void SetInputsEnabled(bool isEnabled)
    {
        m_BetPlayerButton.SetEnabled(isEnabled);
        m_BetBankerButton.SetEnabled(isEnabled);
        m_BetTieButton.SetEnabled(isEnabled);
    }
}