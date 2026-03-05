using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

public class RouletteController : MonoBehaviour
{
    [Header("Animation Settings")]
    public List<Sprite> AnimationFrames;
    private VisualElement m_AnimationElement;

    private enum SelectedColor { None, Red, Black }
    private enum SelectedDozen { None, First, Second, Third }
    
    private const int FIXED_BET_AMOUNT = 10;

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;
    private Label m_SpinResultLabel;
    private Button m_ColorRedButton;
    private Button m_ColorBlackButton;
    private Button m_SpinButton;

    private Button m_Dozen1Button;
    private Button m_Dozen2Button;
    private Button m_Dozen3Button;

    private Label m_ColorRedOverlay;
    private Label m_ColorBlackOverlay;
    private Label m_Dozen1Overlay;
    private Label m_Dozen2Overlay;
    private Label m_Dozen3Overlay;

    private SelectedColor m_SelectedColor = SelectedColor.None;
    private SelectedDozen m_SelectedDozen = SelectedDozen.None;
    private bool m_IsGameActive;
    private HashSet<int> m_Reds;
    private HashSet<int> m_Blacks;

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("RoulettePanel");
        m_StatusLabel = root.Q<Label>("RouletteStatus");
        m_ResultLabel = root.Q<Label>("RouletteResultLabel");
        m_SpinResultLabel = root.Q<Label>("SpinResultLabel");
        m_ColorRedButton = root.Q<Button>("ColorButtonRed");
        m_ColorBlackButton = root.Q<Button>("ColorButtonBlack");
        m_SpinButton = root.Q<Button>("SpinButton");
        m_Dozen1Button = root.Q<Button>("DozenButton1");
        m_Dozen2Button = root.Q<Button>("DozenButton2");
        m_Dozen3Button = root.Q<Button>("DozenButton3");
        m_ColorRedOverlay = root.Q<Label>("ColorRed_Overlay");
        m_ColorBlackOverlay = root.Q<Label>("ColorBlack_Overlay");
        m_Dozen1Overlay = root.Q<Label>("Dozen1_Overlay");
        m_Dozen2Overlay = root.Q<Label>("Dozen2_Overlay");
        m_Dozen3Overlay = root.Q<Label>("Dozen3_Overlay");

        m_AnimationElement = root.Q<VisualElement>("RouletteAnimation");

        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || m_SpinResultLabel == null ||
            m_ColorRedButton == null || m_ColorBlackButton == null ||
            m_SpinButton == null || m_ColorRedOverlay == null || m_ColorBlackOverlay == null ||
            m_Dozen1Button == null || m_Dozen2Button == null || m_Dozen3Button == null || 
            m_Dozen1Overlay == null || m_Dozen2Overlay == null || m_Dozen3Overlay == null ||
            m_AnimationElement == null)
        {
            Debug.LogError("UI not configured for Roulette!");
            return;
        }

        m_ColorRedButton.clicked += () => SelectColor(SelectedColor.Red);
        m_ColorBlackButton.clicked += () => SelectColor(SelectedColor.Black);
        
        m_Dozen1Button.clicked += () => SelectDozen(SelectedDozen.First);
        m_Dozen2Button.clicked += () => SelectDozen(SelectedDozen.Second);
        m_Dozen3Button.clicked += () => SelectDozen(SelectedDozen.Third);

        m_SpinButton.clicked += OnSpinClicked;

        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_Reds = new HashSet<int> { 2, 4, 6, 8, 10, 12, 14, 16, 18, 20, 22, 24, 26, 28, 30, 32, 34, 36 };
        m_Blacks = new HashSet<int> { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19, 21, 23, 25, 27, 29, 31, 33, 35 };

        m_IsGameActive = true;
        m_StatusLabel.text = "Select a color and dozen"; 
        m_SpinResultLabel.text = "...";
        m_ResultLabel.text = "";
        m_ResultLabel.style.display = DisplayStyle.None;

        SelectColor(SelectedColor.None);
        SelectDozen(SelectedDozen.None);

        if (AnimationFrames != null && AnimationFrames.Count > 0)
        {
            m_AnimationElement.style.backgroundImage = new StyleBackground(AnimationFrames[0]);
        }
        
        SetInputsEnabled(true);
        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void SelectColor(SelectedColor color)
    {
        if (!m_IsGameActive) return;
        m_SelectedColor = color;
        
        m_ColorRedOverlay.style.display = DisplayStyle.None;
        m_ColorBlackOverlay.style.display = DisplayStyle.None;

        if (color == SelectedColor.Red)
            m_ColorRedOverlay.style.display = DisplayStyle.Flex;
        else if (color == SelectedColor.Black)
            m_ColorBlackOverlay.style.display = DisplayStyle.Flex;
    }

    private void SelectDozen(SelectedDozen dozen)
    {
        if (!m_IsGameActive) return;
        m_SelectedDozen = dozen;

        m_Dozen1Overlay.style.display = DisplayStyle.None;
        m_Dozen2Overlay.style.display = DisplayStyle.None;
        m_Dozen3Overlay.style.display = DisplayStyle.None;

        if (dozen == SelectedDozen.First)
            m_Dozen1Overlay.style.display = DisplayStyle.Flex;
        else if (dozen == SelectedDozen.Second)
            m_Dozen2Overlay.style.display = DisplayStyle.Flex;
        else if (dozen == SelectedDozen.Third)
            m_Dozen3Overlay.style.display = DisplayStyle.Flex;
    }

    private void OnSpinClicked()
    {
        if (!m_IsGameActive) return;

        int betAmount = FIXED_BET_AMOUNT; 

        if (m_SelectedColor == SelectedColor.None || m_SelectedDozen == SelectedDozen.None) 
        {
            m_StatusLabel.text = "Must select a color AND dozen!"; 
            return;
        }
        
        if (betAmount > GameManager.Instance.CurrentLife) 
        {
            m_StatusLabel.text = "Not enough life to bet!";
            return;
        }

        m_IsGameActive = false;
        SetInputsEnabled(false);
        m_StatusLabel.text = "Spinning...";

        StartCoroutine(SpinWheel(betAmount));
    }

    private IEnumerator SpinWheel(int betAmount)
    {
        float animationDuration = 6.5f;
        float startTime = Time.time;
        float updateInterval = 0.1f;

        while (Time.time - startTime < animationDuration)
        {
            int animRoll = Random.Range(1, 37);
            string animColor = GetColor(animRoll);
            m_SpinResultLabel.text = $"Landed on {animRoll} ({animColor})";

            if (animColor == "Red")
                m_SpinResultLabel.style.color = new StyleColor(new Color(1f, 0.5f, 0.5f));
            else if (animColor == "Black")
                m_SpinResultLabel.style.color = new StyleColor(new Color(0.7f, 0.7f, 0.7f));

            if (AnimationFrames != null && AnimationFrames.Count > 0)
            {
                int frameIndex = Random.Range(0, AnimationFrames.Count);
                m_AnimationElement.style.backgroundImage = new StyleBackground(AnimationFrames[frameIndex]);
            }

            yield return new WaitForSeconds(updateInterval);
        }

        m_SpinResultLabel.style.color = new StyleColor(new Color(1f, 1f, 0f));

        int rollValue = Random.Range(0, 37);

        if (rollValue == 0)
        {
            m_SpinResultLabel.text = "Landed on 0 (Green)!";
            m_StatusLabel.text = "Spinning again...";
            yield return new WaitForSeconds(2.0f);
            StartCoroutine(SpinWheel(betAmount));
            yield break;
        }

        string spunColor = GetColor(rollValue);
        m_SpinResultLabel.text = $"Landed on {rollValue} ({spunColor})";

        bool colorMatch = (m_SelectedColor == SelectedColor.Red && spunColor == "Red") || 
                            (m_SelectedColor == SelectedColor.Black && spunColor == "Black");
        
        SelectedDozen spunDozen = SelectedDozen.None;
        if (rollValue >= 1 && rollValue <= 12) spunDozen = SelectedDozen.First;
        else if (rollValue >= 13 && rollValue <= 24) spunDozen = SelectedDozen.Second;
        else if (rollValue >= 25 && rollValue <= 36) spunDozen = SelectedDozen.Third;
        
        bool dozenMatch = (m_SelectedDozen == spunDozen);

        bool isWin = colorMatch && dozenMatch;

        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;
        string resultMsg = "";

        if (isWin)
        {
            lifeChange = betAmount * 5;
            obsessionChange = -Random.Range(5f, 11f);
            moneyChange = Random.Range(betAmount, betAmount * 3);
            resultMsg = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
        }
        else
        {
            lifeChange = -betAmount;
            obsessionChange = Random.Range(5f, 11f);
            moneyChange = -Random.Range(10, betAmount + 11);
            resultMsg = $"Penalty: {lifeChange} Life, +{obsessionChange:F0} Obsession, {moneyChange} Money";
        }

        EndGame(isWin, lifeChange, obsessionChange, moneyChange, resultMsg);
    }

    private void EndGame(bool didWin, int lifeChange, float obsessionChange, int moneyChange, string resultText)
    {
        m_StatusLabel.text = didWin ? "You won!" : "You lost!";
        m_ResultLabel.text = resultText;
        
        m_ResultLabel.style.color = didWin 
            ? new StyleColor(new Color(0.5f, 1f, 0.5f)) 
            : new StyleColor(new Color(1f, 0.5f, 0.5f));
            
        m_ResultLabel.style.display = DisplayStyle.Flex;
        StartCoroutine(CloseAfterDelay(lifeChange, obsessionChange, moneyChange));
    }

    private IEnumerator CloseAfterDelay(int lifeChange, float obsessionChange, int moneyChange)
    {
        yield return new WaitForSeconds(3.5f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndRouletteMinigame(lifeChange, obsessionChange, moneyChange);
    }

    private string GetColor(int number)
    {
        if (m_Reds.Contains(number)) return "Red";
        if (m_Blacks.Contains(number)) return "Black";
        return "Green";
    }

    private void SetInputsEnabled(bool isEnabled)
    {
        m_ColorRedButton.SetEnabled(isEnabled);
        m_ColorBlackButton.SetEnabled(isEnabled);
        m_SpinButton.SetEnabled(isEnabled);
        m_Dozen1Button.SetEnabled(isEnabled);
        m_Dozen2Button.SetEnabled(isEnabled);
        m_Dozen3Button.SetEnabled(isEnabled);
    }
}