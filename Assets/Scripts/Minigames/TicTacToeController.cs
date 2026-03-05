using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class TicTacToeController : MonoBehaviour
{
    public enum Player { None, Human, AI }
    public enum GameResult { InProgress, HumanWin, AIWin, Draw }

    private VisualElement m_Panel;
    private Label m_StatusLabel;
    private Label m_ResultLabel;
    private List<Button> m_Buttons;

    private Player[] m_Board;
    private bool m_IsPlayerTurn;
    private bool m_IsGameActive;
    private bool m_ForceWin = false;

    public void Init(VisualElement root)
    {
        m_Panel = root.Q<VisualElement>("TicTacToePanel");
        m_StatusLabel = root.Q<Label>("TicTacToeStatus"); 
        m_ResultLabel = root.Q<Label>("TicTacToeResultLabel");
        
        m_Buttons = new List<Button>();
        for (int i = 0; i < 9; i++)
        {
            Button btn = root.Q<Button>($"TTTButton{i}"); 
            if (btn != null)
            {
                m_Buttons.Add(btn);
                int index = i;
                btn.clicked += () => OnCellClicked(index);
            }
        }
        
        if (m_Panel == null || m_StatusLabel == null || m_ResultLabel == null || m_Buttons.Count != 9)
        {
            Debug.LogError("UI not configured for TicTacToe! Check 'TicTacToePanel', 'TicTacToeStatus', 'TicTacToeResultLabel' and 'TTTButton0-8'.");
            return;
        }
        
        m_Panel.style.display = DisplayStyle.None;
    }

    public void StartGame(bool forceWin = false)
    {
        m_Board = new Player[9];
        for (int i = 0; i < 9; i++)
        {
            m_Board[i] = Player.None;
            m_Buttons[i].text = "";
            m_Buttons[i].SetEnabled(true);
        }
        
        m_IsPlayerTurn = true;
        m_IsGameActive = true;
        m_ForceWin = forceWin;
        m_StatusLabel.text = "Your turn (X)"; 

        m_ResultLabel.text = ""; 
        m_ResultLabel.style.display = DisplayStyle.None; 

        m_Panel.style.display = DisplayStyle.Flex;
    }

    private void OnCellClicked(int index)
    {
        if (!m_IsGameActive || !m_IsPlayerTurn || m_Board[index] != Player.None) return;

        MakeMove(index, Player.Human);

        GameResult result = CheckForWinner();
        if (result != GameResult.InProgress)
        {
            EndGame(result);
            return;
        }

        m_IsPlayerTurn = false;
        m_StatusLabel.text = "Monsters' turn (O)"; 
        Invoke(nameof(AIMove), 0.5f);
    }

    private void MakeMove(int index, Player player)
    {
        m_Board[index] = player;
        m_Buttons[index].text = (player == Player.Human) ? "X" : "O";
        m_Buttons[index].SetEnabled(false);
    }

    private void AIMove()
    {
        if (!m_IsGameActive) return;

        int move = FindBestMove();
        MakeMove(move, Player.AI);
        
        GameResult result = CheckForWinner();
        if (result != GameResult.InProgress)
        {
            EndGame(result);
            return;
        }

        m_IsPlayerTurn = true;
        m_StatusLabel.text = "Your turn (X)";
    }

    private int FindBestMove()
    {
        List<int> available = new List<int>();

        if (m_ForceWin)
        {
            for (int i = 0; i < 9; i++)
            {
                if (m_Board[i] == Player.None) available.Add(i);
            }
            return available[Random.Range(0, available.Count)];
        }
        
        for (int i = 0; i < 9; i++)
        {
            if (m_Board[i] == Player.None)
            {
                m_Board[i] = Player.AI;
                if (CheckForWinner() == GameResult.AIWin) { m_Board[i] = Player.None; return i; }
                m_Board[i] = Player.None;
            }
        }
        
        for (int i = 0; i < 9; i++)
        {
            if (m_Board[i] == Player.None)
            {
                m_Board[i] = Player.Human;
                if (CheckForWinner() == GameResult.HumanWin) { m_Board[i] = Player.None; return i; }
                m_Board[i] = Player.None;
            }
        }

        for (int i = 0; i < 9; i++)
        {
            if (m_Board[i] == Player.None) available.Add(i);
        }
        return available[Random.Range(0, available.Count)];
    }

    private GameResult CheckForWinner()
    {
        int[,] winConditions = new int[,]
        {
            {0, 1, 2}, {3, 4, 5}, {6, 7, 8},
            {0, 3, 6}, {1, 4, 7}, {2, 5, 8},
            {0, 4, 8}, {2, 4, 6}
        };

        for (int i = 0; i < winConditions.GetLength(0); i++)
        {
            Player p = m_Board[winConditions[i, 0]];
            if (p != Player.None && p == m_Board[winConditions[i, 1]] && p == m_Board[winConditions[i, 2]])
            {
                return (p == Player.Human) ? GameResult.HumanWin : GameResult.AIWin;
            }
        }

        bool isDraw = true;
        for (int i = 0; i < 9; i++)
        {
            if (m_Board[i] == Player.None)
            {
                isDraw = false;
                break;
            }
        }
        if (isDraw) return GameResult.Draw;

        return GameResult.InProgress;
    }

    private void EndGame(GameResult result)
    {
        m_IsGameActive = false;
        int lifeChange = 0;
        float obsessionChange = 0;
        int moneyChange = 0;

        switch (result)
        {
            case GameResult.HumanWin: 
                m_StatusLabel.text = "You won!";
                lifeChange = Random.Range(15, 31);
                obsessionChange = -Random.Range(10f, 21f);
                moneyChange = Random.Range(20, 51);
                m_ResultLabel.text = $"Reward: +{lifeChange} Life, {obsessionChange:F0} Obsession, +{moneyChange} Money";
                m_ResultLabel.style.color = new StyleColor(new Color(0.5f, 1f, 0.5f));
                break;
                
            case GameResult.AIWin:
                m_StatusLabel.text = "You lost!";
                lifeChange = -Random.Range(5, 11);
                obsessionChange = Random.Range(10f, 21f);
                moneyChange = -Random.Range(10, 21);
                m_ResultLabel.text = $"Penalty: {lifeChange} Life, +{obsessionChange:F0} Obsession, {moneyChange} Money";
                m_ResultLabel.style.color = new StyleColor(new Color(1f, 0.5f, 0.5f));
                break;
                
            case GameResult.Draw:
                m_StatusLabel.text = "It's a draw!";
                m_ResultLabel.text = "No reward or penalty.";
                m_ResultLabel.style.color = new StyleColor(Color.white);
                break;
        }
        
        m_ResultLabel.style.display = DisplayStyle.Flex;
        StartCoroutine(CloseAfterDelay(lifeChange, obsessionChange, moneyChange));
    }
    
    private System.Collections.IEnumerator CloseAfterDelay(int lifeChange, float obsessionChange, int moneyChange)
    {
        yield return new WaitForSeconds(3.5f);
        m_Panel.style.display = DisplayStyle.None;
        GameManager.Instance.EndTicTacToeMinigame(lifeChange, obsessionChange, moneyChange);
    }
}