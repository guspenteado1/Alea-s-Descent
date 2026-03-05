using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class PickTheSafeController : MonoBehaviour
{
    [Header("Sprite Configuration")]
    public Sprite SafeClosedSprite;
    public Sprite SafeOpenEmptySprite;
    public Sprite SafeOpenPrizeSprite;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;

    private Button m_SafeButton0;
    private Button m_SafeButton1;
    private Button m_SafeButton2;
    private List<Button> m_SafeButtons = new List<Button>();

    private bool m_IsGameActive;
    private bool m_ForceWin = false;

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("PickTheSafePanel");
        m_StatusLabel = root.Q<Label>("PickTheSafeStatus");
        m_ResultLabel = root.Q<Label>("PickTheSafeResultLabel");

        m_SafeButton0 = root.Q<Button>("PickSafeButton0");
        m_SafeButton1 = root.Q<Button>("PickSafeButton1");
        m_SafeButton2 = root.Q<Button>("PickSafeButton2");
        
        m_SafeButtons.Add(m_SafeButton0);
        m_SafeButtons.Add(m_SafeButton1);
        m_SafeButtons.Add(m_SafeButton2);

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || m_SafeButton0 == null || m_SafeButton1 == null || m_SafeButton2 == null)
        {
            Debug.LogError("PickTheSafe UI not configured! Check names in GameUI.uxml.");
            return;
        }

        m_SafeButton0.clicked += () => OnSafePicked(0);
        m_SafeButton1.clicked += () => OnSafePicked(1);
        m_SafeButton2.clicked += () => OnSafePicked(2);
        
        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_IsGameActive = true;
        m_ForceWin = forceWin;

        m_StatusLabel.text = "Choose a safe...";
        m_ResultLabel.style.display = DisplayStyle.None;
        
        StyleBackground closedBg = new StyleBackground(SafeClosedSprite);
        foreach (var btn in m_SafeButtons)
        {
            btn.style.backgroundImage = closedBg;
            btn.SetEnabled(true);
        }
        
        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void OnSafePicked(int pickedIndex)
    {
        if (!m_IsGameActive) return;
        m_IsGameActive = false;
        m_StatusLabel.text = "Opening the safes...";
        
        foreach (var btn in m_SafeButtons)
        {
            btn.SetEnabled(false);
        }

        StartCoroutine(ShowResult(pickedIndex));
    }

    private IEnumerator ShowResult(int playerChoice)
    {
        int winningSafeIndex;
        if (m_ForceWin)
        {
            winningSafeIndex = playerChoice;
            m_StatusLabel.text = "A lucky guess!";
        }
        else
        {
            winningSafeIndex = Random.Range(0, 3);
        }

        yield return new WaitForSeconds(1.5f);

        bool isWin = (playerChoice == winningSafeIndex);

        for (int i = 0; i < 3; i++)
        {
            if (i == winningSafeIndex)
            {
                m_SafeButtons[i].style.backgroundImage = new StyleBackground(SafeOpenPrizeSprite);
            }
            else
            {
                m_SafeButtons[i].style.backgroundImage = new StyleBackground(SafeOpenEmptySprite);
            }
            yield return new WaitForSeconds(0.5f);
        }

        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";

        if (isWin)
        {
            if(!m_ForceWin) m_StatusLabel.text = "You found the prize!";
            lifeChange = Random.Range(15, 26);
            obsessionChange = -Random.Range(10f, 21f);
            moneyChange = Random.Range(50, 101);
            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            m_StatusLabel.text = "Empty safe! You lost.";
            lifeChange = -Random.Range(5, 11);
            obsessionChange = Random.Range(5f, 11f);
            moneyChange = -Random.Range(10, 21);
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
        GameManager.Instance.EndPickTheSafeMinigame(lifeChange, obsessionChange, moneyChange);
    }
}