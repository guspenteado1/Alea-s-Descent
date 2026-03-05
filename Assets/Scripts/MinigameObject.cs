using UnityEngine;

public class MinigameObject : CellObject
{
    public enum MinigameType
    { 
        TicTacToe,
        Roulette,
        SlotMachine,
        Craps,
        Baccarat,
        Blackjack,
        SicBo
    }

    public MinigameType TypeToStart;

    public override void PlayerEntered()
    {
        switch (TypeToStart)
        {
            case MinigameType.TicTacToe:
                GameManager.Instance.StartTicTacToeMinigame();
                break;
            case MinigameType.Roulette:
                GameManager.Instance.StartRouletteMinigame();
                break;
            case MinigameType.SlotMachine:
                GameManager.Instance.StartSlotMachineMinigame();
                break;
            case MinigameType.Craps:
                GameManager.Instance.StartCrapsMinigame();
                break;
            case MinigameType.Baccarat:
                GameManager.Instance.StartBaccaratMinigame();
                break;
            case MinigameType.Blackjack:
                GameManager.Instance.StartBlackjackMinigame();
                break;
            case MinigameType.SicBo:
                GameManager.Instance.StartSicBoMinigame();
                break;
        }
        
        GameManager.Instance.BoardManager.GetCellData(m_Cell).ContainedObject = null;
        Destroy(gameObject);
    }

    public override bool PlayerWantsToEnter()
    {
        return true;
    }
}
