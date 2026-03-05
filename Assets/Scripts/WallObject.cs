using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    public WallProperties[] WallVariations;

    private int m_HealthPoint;
    private Tile m_OriginalTile;
    private WallProperties m_ChosenWall;

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);

        m_OriginalTile = GameManager.Instance.BoardManager.GetCellTile(cell);

        if (WallVariations == null || WallVariations.Length == 0)
        {
            Debug.LogError("Empty WallVariations array");
            Destroy(gameObject); 
            return;
        }

        int randomIndex = Random.Range(0, WallVariations.Length);
        m_ChosenWall = WallVariations[randomIndex];

        m_HealthPoint = m_ChosenWall.MaxHealth;

        if (m_ChosenWall.ObstacleTile != null)
        {
            GameManager.Instance.BoardManager.SetCellTile(cell, m_ChosenWall.ObstacleTile);
        }
        else
        {
            Debug.LogWarning($"Not defined ObstacleTile");
        }
    }

    public override bool PlayerWantsToEnter()
    {
        m_HealthPoint -= 1;

        if (m_HealthPoint > 0)
        {
            return false;
        }
        else
        {
            GameManager.Instance.BoardManager.SetCellTile(m_Cell, m_OriginalTile); 
            Destroy(gameObject); 
            return true;
        }
    }
}