using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class RiskBarController : MonoBehaviour
{
    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;
    private Label m_PayoutLabel;

    private VisualElement m_Bar;
    private VisualElement m_WinZone;

    private Button m_IncreaseBetButton;
    private Button m_DecreaseBetButton;
    private Button m_LockBetButton;
    private Button m_StopButton;
    
    private bool m_IsGameActive;
    private bool m_IsBarMoving;
    private bool m_ForceWin = false;

    private float m_CurrentBarValue = 0f;
    private int m_BarDirection = 1;
    public float BarSpeed = 1.5f;

    private int m_BetLevel = 0;
    private readonly int[] m_PayoutMultipliers = { 2, 5, 10, 25 };
    private readonly float[] m_WinZoneSizes = { 40f, 20f, 10f, 4f };

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("RiskBarPanel");
        m_StatusLabel = root.Q<Label>("RiskBarStatus");
        m_ResultLabel = root.Q<Label>("RiskBarResultLabel");
        m_PayoutLabel = root.Q<Label>("RiskBarPayoutLabel");

        m_Bar = root.Q<VisualElement>("RiskBar");
        m_WinZone = root.Q<VisualElement>("RiskBarWinZone");
        
        m_IncreaseBetButton = root.Q<Button>("RiskIncreaseBet");
        m_DecreaseBetButton = root.Q<Button>("RiskDecreaseBet");
        m_LockBetButton = root.Q<Button>("RiskLockBet");
        m_StopButton = root.Q<Button>("RiskStopButton");

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || m_PayoutLabel == null ||
            m_Bar == null || m_WinZone == null || m_IncreaseBetButton == null ||
            m_DecreaseBetButton == null || m_LockBetButton == null || m_StopButton == null)
        {
            Debug.LogError("RiskBar UI not set up correctly!");
            return;
        }

        m_IncreaseBetButton.clicked += OnIncreaseBet;
        m_DecreaseBetButton.clicked += OnDecreaseBet;
        m_LockBetButton.clicked += OnLockBetClicked;
        m_StopButton.clicked += OnStopClicked;
        
        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_IsGameActive = true;
        m_IsBarMoving = false;
        m_ForceWin = forceWin;
        m_BetLevel = 0;

        m_StatusLabel.text = "Adjust the Risk";
        m_ResultLabel.style.display = DisplayStyle.None;
        
        SetBetInputsEnabled(true);
        m_StopButton.SetEnabled(false);
        m_StopButton.style.display = DisplayStyle.None;
        
        m_CurrentBarValue = 0f;
        m_Bar.style.top = Length.Percent(0);

        UpdateBetUI();
        
        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void OnIncreaseBet()
    {
        if (m_BetLevel < m_PayoutMultipliers.Length - 1)
        {
            m_BetLevel++;
            UpdateBetUI();
        }
    }

    private void OnDecreaseBet()
    {
        if (m_BetLevel > 0)
        {
            m_BetLevel--;
            UpdateBetUI();
        }
    }

    private void UpdateBetUI()
    {
        m_PayoutLabel.text = $"Risk: {m_PayoutMultipliers[m_BetLevel]}x Payout";
        
        float winSize = m_WinZoneSizes[m_BetLevel];
        m_WinZone.style.height = Length.Percent(winSize);
        m_WinZone.style.top = Length.Percent((100f - winSize) / 2f);
    }
    
    private void OnLockBetClicked()
    {
        m_IsBarMoving = true;
        m_IsGameActive = true;
        m_StatusLabel.text = "Press STOP!";
        
        SetBetInputsEnabled(false);
        m_StopButton.SetEnabled(true);
        m_StopButton.style.display = DisplayStyle.Flex;
    }

    void Update()
    {
        if (!m_IsBarMoving) return;

        m_CurrentBarValue += m_BarDirection * BarSpeed * Time.deltaTime;

        if (m_CurrentBarValue >= 1f)
        {
            m_CurrentBarValue = 1f;
            m_BarDirection = -1;
        }
        else if (m_CurrentBarValue <= 0f)
        {
            m_CurrentBarValue = 0f;
            m_BarDirection = 1;
        }
        
        m_Bar.style.top = Length.Percent(m_CurrentBarValue * 100f);
    }

    private void OnStopClicked()
    {
        if (!m_IsGameActive || !m_IsBarMoving) return;

        m_IsBarMoving = false;
        m_IsGameActive = false;
        m_StopButton.SetEnabled(false);

        float barPositionPercent = m_CurrentBarValue * 100f;
        float winSize = m_WinZoneSizes[m_BetLevel];
        float winZoneMin = (100f - winSize) / 2f;
        float winZoneMax = winZoneMin + winSize;

        bool isWin = (barPositionPercent >= winZoneMin && barPositionPercent <= winZoneMax);

        if (m_ForceWin)
        {
            isWin = true;
            m_StatusLabel.text = "A lucky strike!";
        }
        
        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";
        
        int baseMultiplier = m_BetLevel + 1; 

        if (isWin)
        {
            if(!m_ForceWin) m_StatusLabel.text = "IN THE GREEN ZONE!";
            
            lifeChange = Random.Range(5, 11) * baseMultiplier;
            obsessionChange = -Random.Range(5f, 11f) * baseMultiplier;
            
            moneyChange = Random.Range(10, 21) * m_PayoutMultipliers[m_BetLevel];
            
            // LIMITADOR MÁXIMO DE 600 MOEDAS
            moneyChange = Mathf.Min(moneyChange, 600);
            
            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            m_StatusLabel.text = "IN THE RED ZONE!";
            
            lifeChange = -Random.Range(5, 11) * baseMultiplier;
            obsessionChange = Random.Range(5f, 11f) * baseMultiplier;
            moneyChange = -Random.Range(10, 21) * baseMultiplier;
            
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
        GameManager.Instance.EndRiskBarMinigame(lifeChange, obsessionChange, moneyChange);
    }
    
    private void SetBetInputsEnabled(bool isEnabled)
    {
        m_IncreaseBetButton.SetEnabled(isEnabled);
        m_DecreaseBetButton.SetEnabled(isEnabled);
        m_LockBetButton.SetEnabled(isEnabled);
        
        m_IncreaseBetButton.style.display = isEnabled ? DisplayStyle.Flex : DisplayStyle.None;
        m_DecreaseBetButton.style.display = isEnabled ? DisplayStyle.Flex : DisplayStyle.None;
        m_LockBetButton.style.display = isEnabled ? DisplayStyle.Flex : DisplayStyle.None;
    }
}