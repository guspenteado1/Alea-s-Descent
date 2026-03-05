using UnityEngine;

public class CoinObject : CellObject
{
    public int AmountGranted = 1;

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
        AudioManager.Instance.PlaySFX(AudioManager.Instance.CoinPickup);
        GameManager.Instance.ChangeMoney(AmountGranted);
        

        GameManager.Instance.BoardManager.GetCellData(m_Cell).ContainedObject = null;
        Destroy(gameObject);
    }

    public override bool PlayerWantsToEnter()
    {
        return true;
    }
}