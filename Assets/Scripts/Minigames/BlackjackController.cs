using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class BlackjackController : MonoBehaviour
{
    [Header("Card Sprites")]
    public Sprite CardBackSprite;
    public List<Sprite> CardFaceSprites;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;

    private Button m_HitButton;
    private Button m_StandButton;

    private VisualElement m_PlayerHandContainer;
    private VisualElement m_DealerHandContainer;
    
    private Label m_PlayerScoreLabel;
    private Label m_DealerScoreLabel;

    private List<int> m_PlayerHandRanks = new List<int>();
    private List<int> m_DealerHandRanks = new List<int>();
    private int m_PlayerScore = 0;
    private int m_DealerScore = 0;

    private VisualElement m_DealersHiddenCard;
    private bool m_IsGameActive;
    private bool m_ForceWin = false;

    private enum GameResult { Win, Lose, Push }

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("BlackjackPanel");
        if (m_Panel == null)
        {
            Debug.LogError("Blackjack UI not configured! 'BlackjackPanel' not found.");
            return;
        }

        m_StatusLabel = m_Panel.Q<Label>("BlackjackStatus");
        m_ResultLabel = m_Panel.Q<Label>("BlackjackResultLabel");
        
        m_HitButton = m_Panel.Q<Button>("HitButton");
        m_StandButton = m_Panel.Q<Button>("StandButton");

        m_PlayerHandContainer = m_Panel.Q<VisualElement>("PlayerHand");
        m_DealerHandContainer = m_Panel.Q<VisualElement>("DealerHand");

        m_PlayerScoreLabel = m_Panel.Q<Label>("PlayerScore");
        m_DealerScoreLabel = m_Panel.Q<Label>("DealerScore");

        if (m_StatusLabel == null || m_ResultLabel == null ||
            m_HitButton == null || m_StandButton == null || m_PlayerHandContainer == null ||
            m_DealerHandContainer == null || m_PlayerScoreLabel == null || m_DealerScoreLabel == null)
        {
            Debug.LogError("Blackjack UI not configured! Check element names *inside* BlackjackPanel.");
            return;
        }

        m_HitButton.clicked += OnHitClicked;
        m_StandButton.clicked += OnStandClicked;
        
        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_IsGameActive = true;
        m_ForceWin = forceWin;

        m_StatusLabel.text = "Your turn...";
        m_ResultLabel.style.display = DisplayStyle.None;
        
        // FIX: Disable inputs initially so player cannot click during animation
        SetInputsEnabled(false);
        
        m_PlayerHandRanks.Clear();
        m_DealerHandRanks.Clear();
        m_PlayerHandContainer.Clear();
        m_DealerHandContainer.Clear();
        m_PlayerScore = 0;
        m_DealerScore = 0;
        m_DealersHiddenCard = null;
        
        m_Panel.style.display = DisplayStyle.Flex;
        StartCoroutine(InitialDeal());
    }

    private IEnumerator InitialDeal()
    {
        if (m_ForceWin)
        {
            yield return DealCard(m_PlayerHandRanks, m_PlayerHandContainer, 9);
            yield return new WaitForSeconds(0.3f);
            yield return DealCard(m_PlayerHandRanks, m_PlayerHandContainer, 9);
            yield return new WaitForSeconds(0.3f);
            yield return DealCard(m_DealerHandRanks, m_DealerHandContainer, 9);
            yield return new WaitForSeconds(0.3f);
            yield return DealCard(m_DealerHandRanks, m_DealerHandContainer, 8, true);
        }
        else
        {
            yield return DealCard(m_PlayerHandRanks, m_PlayerHandContainer);
            yield return new WaitForSeconds(0.3f);
            yield return DealCard(m_DealerHandRanks, m_DealerHandContainer);
            yield return new WaitForSeconds(0.3f);
            yield return DealCard(m_PlayerHandRanks, m_PlayerHandContainer);
            yield return new WaitForSeconds(0.3f);
            yield return DealCard(m_DealerHandRanks, m_DealerHandContainer, -1, true);
        }
        
        UpdateScores();
        
        if (m_PlayerScore == 21 || m_DealerScore == 21)
        {
            m_IsGameActive = false;
            SetInputsEnabled(false);
            StartCoroutine(DealerTurn()); 
        }
        else
        {
            // FIX: Enable inputs only after the initial deal is fully complete
            SetInputsEnabled(true);
        }
    }

    private void OnHitClicked()
    {
        if (!m_IsGameActive) return;
        StartCoroutine(HitCard());
    }

    private IEnumerator HitCard()
    {
        SetInputsEnabled(false);
        yield return DealCard(m_PlayerHandRanks, m_PlayerHandContainer);
        UpdateScores();
        
        if (m_PlayerScore > 21)
        {
            m_StatusLabel.text = "You busted!";
            EndGame(GameResult.Lose);
        }
        else
        {
            SetInputsEnabled(true);
        }
    }

    private void OnStandClicked()
    {
        if (!m_IsGameActive) return;
        SetInputsEnabled(false);
        StartCoroutine(DealerTurn());
    }

    private IEnumerator DealerTurn()
    {
        m_IsGameActive = false;
        m_StatusLabel.text = "Dealer's turn...";

        // This line caused the crash because inputs were enabled too early
        if (m_DealersHiddenCard != null)
        {
            m_DealersHiddenCard.style.backgroundImage = new StyleBackground(CardFaceSprites[m_DealerHandRanks[1]]);
            m_DealersHiddenCard = null; 
        }
        
        UpdateScores();
        yield return new WaitForSeconds(1.0f);

        while (m_DealerScore < 17)
        {
            m_StatusLabel.text = "Dealer draws a card...";
            yield return new WaitForSeconds(1.0f);
            yield return DealCard(m_DealerHandRanks, m_DealerHandContainer);
            UpdateScores();
        }

        yield return new WaitForSeconds(1.0f);

        if (m_DealerScore > 21)
        {
            m_StatusLabel.text = "Dealer busted! You win!";
            EndGame(GameResult.Win);
        }
        else if (m_PlayerScore > m_DealerScore)
        {
            m_StatusLabel.text = "You win!";
            EndGame(GameResult.Win);
        }
        else if (m_DealerScore > m_PlayerScore)
        {
            m_StatusLabel.text = "You lose!";
            EndGame(GameResult.Lose);
        }
        else
        {
            m_StatusLabel.text = "Push!";
            EndGame(GameResult.Push);
        }
    }

    private IEnumerator DealCard(List<int> hand, VisualElement handContainer, int specificRank = -1, bool isHidden = false)
    {
        int rank = (specificRank == -1) ? Random.Range(0, 13) : specificRank;
        hand.Add(rank);

        var card = new VisualElement();
        card.AddToClassList("blackjack-card");
        card.style.width = 80;
        card.style.height = 110;
        card.style.marginRight = 5;
        card.style.marginLeft = 5;
        card.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
        card.style.backgroundImage = new StyleBackground(isHidden ? CardBackSprite : CardFaceSprites[rank]);
        card.style.display = DisplayStyle.Flex;
        handContainer.Add(card);

        if (isHidden)
        {
            m_DealersHiddenCard = card;
        }
        
        yield return new WaitForSeconds(0.1f);
    }

    private void UpdateScores()
    {
        m_PlayerScore = CalculateScore(m_PlayerHandRanks);

        if (m_DealersHiddenCard != null && m_DealerHandRanks.Count == 2)
        {
            List<int> visibleHand = new List<int> { m_DealerHandRanks[0] };
            m_DealerScore = CalculateScore(visibleHand);
            
            m_DealerScoreLabel.text = $"Total: {m_DealerScore} + ?";
        }
        else
        {
            m_DealerScore = CalculateScore(m_DealerHandRanks);
            m_DealerScoreLabel.text = $"Total: {m_DealerScore}";
        }
        
        m_PlayerScoreLabel.text = $"Total: {m_PlayerScore}";
    }

    private int CalculateScore(List<int> hand)
    {
        int score = 0;
        int aceCount = 0;

        foreach (int rank in hand)
        {
            if (rank == 0)
            {
                aceCount++;
                score += 11;
            }
            else if (rank >= 9)
            {
                score += 10;
            }
            else
            {
                score += rank + 1;
            }
        }

        while (score > 21 && aceCount > 0)
        {
            score -= 10;
            aceCount--;
        }

        return score;
    }

    private void EndGame(GameResult result)
    {
        m_IsGameActive = false;
        SetInputsEnabled(false);
        
        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";
        bool didWin = false;

        switch (result)
        {
            case GameResult.Win:
                didWin = true;
                lifeChange = Random.Range(15, 26);
                obsessionChange = -Random.Range(10f, 21f);
                moneyChange = Random.Range(25, 51);
                
                moneyChange = Mathf.Min(moneyChange, 600); // Safety limit

                resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
                break;
            case GameResult.Lose:
                lifeChange = -Random.Range(10, 21);
                obsessionChange = Random.Range(10f, 16f);
                moneyChange = -Random.Range(15, 31);
                resultMsg = $"Penalty: {lifeChange} Life, +{obsessionChange:F0} Obsession, {moneyChange} Money";
                break;
            case GameResult.Push:
                resultMsg = "Push! No reward or penalty.";
                break;
        }
        
        m_ResultLabel.text = resultMsg;
        m_ResultLabel.style.display = DisplayStyle.Flex;
        m_ResultLabel.style.color = didWin 
            ? new StyleColor(new Color(0.5f, 1f, 0.5f)) 
            : new StyleColor(new Color(1f, 0.5f, 0.5f));
        if (result == GameResult.Push) m_ResultLabel.style.color = Color.white;
        
        StartCoroutine(CloseAfterDelay(lifeChange, obsessionChange, moneyChange));
    }

    private IEnumerator CloseAfterDelay(int lifeChange, float obsessionChange, int moneyChange)
    {
        yield return new WaitForSeconds(4.5f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndBlackjackMinigame(lifeChange, obsessionChange, moneyChange);
    }
    
    private void SetInputsEnabled(bool isEnabled)
    {
        m_HitButton.SetEnabled(isEnabled);
        m_StandButton.SetEnabled(isEnabled);
    }
}