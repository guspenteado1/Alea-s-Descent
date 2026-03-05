using UnityEngine;

public class TreasureObject : CellObject
{
    public int CalculatedCost { get; private set; }
    private bool m_CostGenerated = false;

    private void Awake()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 5;
        }
    }

    public override bool PlayerWantsToEnter()
    {
        if (!m_CostGenerated)
        {
            int playerMoney = GameManager.Instance.CurrentMoney;

            if (playerMoney <= 0)
            {
                return false;
            }

            CalculatedCost = Random.Range(1, playerMoney + 1);
            m_CostGenerated = true;
        }

        if (GameManager.Instance.CurrentMoney <= 0)
        {
            return false;
        }

        GameManager.Instance.ShowTreasureConfirmation(CalculatedCost, this);

        return false;
    }

    public void OpenTreasure()
    {
        bool forceWin = GameManager.Instance.CurrentLevel == 1 && GameManager.Instance.TotalGameAttempts <= GameManager.Instance.GuaranteedWinUntil; 

        int minigameIndex = GameManager.Instance.GetRandomMinigameIndex();

        GameManager.Instance.StartMinigameSequence(minigameIndex, forceWin);
        
        GameManager.Instance.BoardManager.GetCellData(m_Cell).ContainedObject = null;

        Destroy(gameObject);
    }
}