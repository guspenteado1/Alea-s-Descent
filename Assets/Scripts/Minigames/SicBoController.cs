using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class SicBoController : MonoBehaviour
{
    [Header("Dice Sprites (1-6)")]
    public List<Sprite> DiceSprites;

    private enum BetType 
    { 
        None, 
        Small, 
        Big, 
        AnyTriple, 
        SpecificTriple1, 
        SpecificTriple2, 
        SpecificTriple3, 
        SpecificTriple4, 
        SpecificTriple5, 
        SpecificTriple6 
    }
    private BetType m_SelectedBet = BetType.None;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;
    private Button m_RollButton;

    private Button m_BetSmall, m_BetBig, m_BetAnyTriple;
    private List<Button> m_SpecificTripleButtons = new List<Button>();
    
    private Label m_SmallOverlay, m_BigOverlay, m_AnyTripleOverlay;
    private List<Label> m_SpecificTripleOverlays = new List<Label>();

    private VisualElement m_Dice1, m_Dice2, m_Dice3;

    private bool m_IsGameActive;
    private bool m_ForceWin = false;
    private Dictionary<BetType, Button> m_BetButtons = new Dictionary<BetType, Button>();
    private Dictionary<BetType, Label> m_BetOverlays = new Dictionary<BetType, Label>();

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("SicBoPanel");
        m_StatusLabel = root.Q<Label>("SicBoStatus");
        m_ResultLabel = root.Q<Label>("SicBoResultLabel");
        m_RollButton = root.Q<Button>("SicBoRollButton");

        m_Dice1 = root.Q<VisualElement>("SicBoDice1");
        m_Dice2 = root.Q<VisualElement>("SicBoDice2");
        m_Dice3 = root.Q<VisualElement>("SicBoDice3");

        m_BetSmall = root.Q<Button>("BetSmall");
        m_BetBig = root.Q<Button>("BetBig");
        m_BetAnyTriple = root.Q<Button>("BetAnyTriple");
        m_SmallOverlay = root.Q<Label>("Small_Overlay");
        m_BigOverlay = root.Q<Label>("Big_Overlay");
        m_AnyTripleOverlay = root.Q<Label>("AnyTriple_Overlay");

        m_BetButtons.Add(BetType.Small, m_BetSmall);
        m_BetButtons.Add(BetType.Big, m_BetBig);
        m_BetButtons.Add(BetType.AnyTriple, m_BetAnyTriple);
        m_BetOverlays.Add(BetType.Small, m_SmallOverlay);
        m_BetOverlays.Add(BetType.Big, m_BigOverlay);
        m_BetOverlays.Add(BetType.AnyTriple, m_AnyTripleOverlay);

        for (int i = 1; i <= 6; i++)
        {
            Button btn = root.Q<Button>($"BetTriple{i}");
            Label overlay = root.Q<Label>($"Triple{i}_Overlay");
            BetType type = (BetType)System.Enum.Parse(typeof(BetType), $"SpecificTriple{i}");
            
            m_SpecificTripleButtons.Add(btn);
            m_SpecificTripleOverlays.Add(overlay);
            m_BetButtons.Add(type, btn);
            m_BetOverlays.Add(type, overlay);
        }

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || m_RollButton == null ||
            m_BetSmall == null || m_BetBig == null || m_BetAnyTriple == null || m_Dice1 == null ||
            m_SpecificTripleButtons.Contains(null))
        {
            Debug.LogError("Sic Bo UI is not set up! Check names in GameUI.uxml.");
            return;
        }

        foreach (var pair in m_BetButtons)
        {
            BetType type = pair.Key;
            pair.Value.clicked += () => SelectBet(type);
        }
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
            m_Dice3.style.backgroundImage = new StyleBackground(DiceSprites[0]);
        }
        
        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void SelectBet(BetType bet)
    {
        if (!m_IsGameActive) return;
        m_SelectedBet = bet;

        foreach(var overlay in m_BetOverlays.Values)
        {
            overlay.style.display = DisplayStyle.None;
        }

        if (m_BetOverlays.ContainsKey(bet))
        {
            m_BetOverlays[bet].style.display = DisplayStyle.Flex;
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
                m_Dice3.style.backgroundImage = new StyleBackground(DiceSprites[Random.Range(0, 6)]);
            }
            yield return new WaitForSeconds(updateInterval);
        }

        int roll1 = Random.Range(1, 7);
        int roll2 = Random.Range(1, 7);
        int roll3 = Random.Range(1, 7);
        
        if (m_ForceWin)
        {
            m_StatusLabel.text = "Lucky roll!";
            switch (m_SelectedBet)
            {
                case BetType.Small: roll1 = 1; roll2 = 3; roll3 = 4; break;
                case BetType.Big: roll1 = 4; roll2 = 5; roll3 = 4; break;
                case BetType.AnyTriple: roll1 = 2; roll2 = 2; roll3 = 2; break;
                case BetType.SpecificTriple1: roll1 = 1; roll2 = 1; roll3 = 1; break;
                case BetType.SpecificTriple2: roll1 = 2; roll2 = 2; roll3 = 2; break;
                case BetType.SpecificTriple3: roll1 = 3; roll2 = 3; roll3 = 3; break;
                case BetType.SpecificTriple4: roll1 = 4; roll2 = 4; roll3 = 4; break;
                case BetType.SpecificTriple5: roll1 = 5; roll2 = 5; roll3 = 5; break;
                case BetType.SpecificTriple6: roll1 = 6; roll2 = 6; roll3 = 6; break;
            }
        }
        
        int total = roll1 + roll2 + roll3;
        bool isTriple = (roll1 == roll2 && roll2 == roll3);

        m_Dice1.style.backgroundImage = new StyleBackground(DiceSprites[roll1 - 1]);
        m_Dice2.style.backgroundImage = new StyleBackground(DiceSprites[roll2 - 1]);
        m_Dice3.style.backgroundImage = new StyleBackground(DiceSprites[roll3 - 1]);

        bool isWin = false;
        int payoutMultiplier = 0;

        if (isTriple)
        {
            if (m_SelectedBet == BetType.AnyTriple) { isWin = true; payoutMultiplier = 30; }
            if (m_SelectedBet == BetType.SpecificTriple1 && roll1 == 1) { isWin = true; payoutMultiplier = 180; }
            if (m_SelectedBet == BetType.SpecificTriple2 && roll1 == 2) { isWin = true; payoutMultiplier = 180; }
            if (m_SelectedBet == BetType.SpecificTriple3 && roll1 == 3) { isWin = true; payoutMultiplier = 180; }
            if (m_SelectedBet == BetType.SpecificTriple4 && roll1 == 4) { isWin = true; payoutMultiplier = 180; }
            if (m_SelectedBet == BetType.SpecificTriple5 && roll1 == 5) { isWin = true; payoutMultiplier = 180; }
            if (m_SelectedBet == BetType.SpecificTriple6 && roll1 == 6) { isWin = true; payoutMultiplier = 180; }
        }
        else
        {
            if (m_SelectedBet == BetType.Small && total >= 4 && total <= 10) { isWin = true; payoutMultiplier = 1; }
            if (m_SelectedBet == BetType.Big && total >= 11 && total <= 17) { isWin = true; payoutMultiplier = 1; }
        }
        
        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";
        
        if (isWin)
        {
            if (!m_ForceWin) m_StatusLabel.text = $"You won! ({roll1}-{roll2}-{roll3})";
            lifeChange = Random.Range(10, 21);
            obsessionChange = -Random.Range(10f, 15f);
            
            moneyChange = Random.Range(20, 41) * payoutMultiplier;
            
            // LIMITADOR MÁXIMO DE 600 MOEDAS
            moneyChange = Mathf.Min(moneyChange, 600);

            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            m_StatusLabel.text = $"You lost! ({roll1}-{roll2}-{roll3})";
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
        yield return new WaitForSeconds(4.5f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndSicBoMinigame(lifeChange, obsessionChange, moneyChange);
    }
    
    private void SetInputsEnabled(bool isEnabled)
    {
        foreach (var btn in m_BetButtons.Values)
        {
            btn.SetEnabled(isEnabled);
        }
        m_RollButton.SetEnabled(isEnabled);
    }
}