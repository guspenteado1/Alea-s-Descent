using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class SlotMachineController : MonoBehaviour
{
    public enum SlotSymbol
    {
        Cherry,
        Coin,
        Bar,
        Seven
    }

    [Header("Symbol Settings")]
    public List<Sprite> SymbolSprites;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;
    private Button m_SpinButton;

    private VisualElement m_Reel1;
    private VisualElement m_Reel2;
    private VisualElement m_Reel3;

    private bool m_IsGameActive;
    private bool m_ForceWin = false;

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("SlotMachinePanel");
        m_StatusLabel = root.Q<Label>("SlotMachineStatus");
        m_ResultLabel = root.Q<Label>("SlotMachineResultLabel");
        m_SpinButton = root.Q<Button>("SlotSpinButton");

        m_Reel1 = root.Q<VisualElement>("SlotReel1");
        m_Reel2 = root.Q<VisualElement>("SlotReel2");
        m_Reel3 = root.Q<VisualElement>("SlotReel3");

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || 
            m_SpinButton == null || m_Reel1 == null || m_Reel2 == null || m_Reel3 == null)
        {
            Debug.LogError("SlotMachine UI not configured!");
            return;
        }

        m_SpinButton.clicked += OnSpinClicked;
        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_IsGameActive = true;
        m_ForceWin = forceWin;

        m_StatusLabel.text = "Pull the lever!";
        m_ResultLabel.style.display = DisplayStyle.None;
        m_SpinButton.SetEnabled(true);

        if (SymbolSprites != null && SymbolSprites.Count > 0)
        {
            StyleBackground defaultSprite = new StyleBackground(SymbolSprites[0]);
            m_Reel1.style.backgroundImage = defaultSprite;
            m_Reel2.style.backgroundImage = defaultSprite;
            m_Reel3.style.backgroundImage = defaultSprite;
        }

        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void OnSpinClicked()
    {
        if (!m_IsGameActive) return;

        m_IsGameActive = false;
        m_SpinButton.SetEnabled(false);
        m_StatusLabel.text = "Spinning...";
        m_ResultLabel.style.display = DisplayStyle.None;
        
        StartCoroutine(SpinReels());
    }

    private IEnumerator SpinReels()
    {
        float animationDuration = 3.0f;
        float startTime = Time.time;
        float updateInterval = 0.05f;

        while (Time.time - startTime < animationDuration)
        {
            if (SymbolSprites != null && SymbolSprites.Count > 0)
            {
                m_Reel1.style.backgroundImage = new StyleBackground(SymbolSprites[Random.Range(0, SymbolSprites.Count)]);
                m_Reel2.style.backgroundImage = new StyleBackground(SymbolSprites[Random.Range(0, SymbolSprites.Count)]);
                m_Reel3.style.backgroundImage = new StyleBackground(SymbolSprites[Random.Range(0, SymbolSprites.Count)]);
            }
            yield return new WaitForSeconds(updateInterval);
        }

        SlotSymbol[] results = new SlotSymbol[3];

        if (m_ForceWin)
        {
            results[0] = SlotSymbol.Seven;
            results[1] = SlotSymbol.Seven;
            results[2] = SlotSymbol.Seven;
        }
        else
        {
            results[0] = (SlotSymbol)Random.Range(0, System.Enum.GetValues(typeof(SlotSymbol)).Length);
            results[1] = (SlotSymbol)Random.Range(0, System.Enum.GetValues(typeof(SlotSymbol)).Length);
            results[2] = (SlotSymbol)Random.Range(0, System.Enum.GetValues(typeof(SlotSymbol)).Length);
        }

        m_Reel1.style.backgroundImage = new StyleBackground(SymbolSprites[(int)results[0]]);
        m_Reel2.style.backgroundImage = new StyleBackground(SymbolSprites[(int)results[1]]);
        m_Reel3.style.backgroundImage = new StyleBackground(SymbolSprites[(int)results[2]]);

        bool isWin = (results[0] == results[1] && results[1] == results[2]);

        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";

        if (isWin)
        {
            m_StatusLabel.text = "JACKPOT!";
            lifeChange = Random.Range(20, 41);
            obsessionChange = -Random.Range(15f, 25f);
            moneyChange = Random.Range(50, 151);
            
            // LIMITADOR MÁXIMO DE 600 MOEDAS
            moneyChange = Mathf.Min(moneyChange, 600);

            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            m_StatusLabel.text = "You lost!";
            lifeChange = -Random.Range(5, 11);
            obsessionChange = Random.Range(10f, 16f);
            moneyChange = -Random.Range(10, 21);
            resultMsg = $"Penalty: {lifeChange} Life, +{obsessionChange:F0} Obsession, {moneyChange} Money";
        }
        
        EndGame(lifeChange, obsessionChange, moneyChange, resultMsg);
    }

    private void EndGame(int lifeChange, float obsessionChange, int moneyChange, string resultText)
    {
        m_ResultLabel.text = resultText;
        m_ResultLabel.style.display = DisplayStyle.Flex;
        
        m_ResultLabel.style.color = (lifeChange > 0)
            ? new StyleColor(new Color(0.5f, 1f, 0.5f)) 
            : new StyleColor(new Color(1f, 0.5f, 0.5f));

        StartCoroutine(CloseAfterDelay(lifeChange, obsessionChange, moneyChange));
    }

    private IEnumerator CloseAfterDelay(int lifeChange, float obsessionChange, int moneyChange)
    {
        yield return new WaitForSeconds(4.0f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndSlotMachineMinigame(lifeChange, obsessionChange, moneyChange);
    }
}