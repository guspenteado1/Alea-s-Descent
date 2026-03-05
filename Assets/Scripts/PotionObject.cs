using UnityEngine;

public class PotionObject : CellObject
{
    public enum PotionType
    {
        DoubleGains,
        TripleGains,
        DoubleObsessionReduction,
        CutLifeHalf,
        CutMoneyHalf,
        CutObsessionHalf,
        ClearEnemies
    }

    public PotionType potionType;

    private void Awake()
    {
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 5; 
        }
    }

    public override void PlayerEntered()
    {
        if (AudioManager.Instance != null) 
        AudioManager.Instance.PlaySFX(AudioManager.Instance.PotionPickup);
        GameManager.Instance.ApplyPotionEffect(potionType);
        
        GameManager.Instance.BoardManager.GetCellData(m_Cell).ContainedObject = null;
        Destroy(gameObject);
    }

    public override bool PlayerWantsToEnter()
    {
        return true;
    }
}