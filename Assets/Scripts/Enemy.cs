using UnityEngine;

public class Enemy : CellObject
{
    [Header("Enemy Stats")]
    public int MaxHealth = 3;
    public int AttackDamage = 5;
    public float MoveSpeed = 4f;

    private int m_CurrentHealth;
    private Animator m_Animator;
    private bool m_IsMoving;
    private Vector3 m_MoveTarget;

    private bool m_IsDead = false;
    private readonly Vector3 m_VisualOffset = new Vector3(0.25f, -0.58f, 0f);
    private CellObject m_ObjectUnderMe = null;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
        {
            GameManager.Instance.TurnManager.OnTick += TurnHappened;
        }
    }

    private void Start()
    {
        transform.position += m_VisualOffset;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
        {
            GameManager.Instance.TurnManager.OnTick -= TurnHappened;
        }

        if (!m_IsDead)
        {
            if (m_ObjectUnderMe != null)
            {
                Destroy(m_ObjectUnderMe.gameObject);
                m_ObjectUnderMe = null;
            }
        }
    }

public void Init(Vector2Int cell, int currentLevel)
    {
        base.Init(cell);
        
        m_CurrentHealth = MaxHealth;
        AttackDamage = 2 + (currentLevel / 4);

        m_IsMoving = false;
        m_IsDead = false;
        m_ObjectUnderMe = null;
    }

    public override bool PlayerWantsToEnter()
    {
        if (m_IsDead) return true;

        m_CurrentHealth -= 1;

        if (m_CurrentHealth <= 0)
        {
            m_IsDead = true;
            if (m_Animator != null)
            {
                m_Animator.SetTrigger("Death");
            }

            GameManager.Instance.BoardManager.GetCellData(m_Cell).ContainedObject = m_ObjectUnderMe;

            if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
            {
                GameManager.Instance.TurnManager.OnTick -= TurnHappened;
            }

            Destroy(gameObject, 1f);
            return true;
        }
        else
        {
            if (m_Animator != null)
            {
                m_Animator.SetTrigger("Damage");
            }
            return false;
        }
    }

    private void Update()
    {
        if (m_IsDead) return;

        if (GameManager.Instance.IsMinigameActive)
        {
            if (m_IsMoving)
            {
                m_IsMoving = false;
                if (m_Animator != null)
                {
                    m_Animator.SetBool("Moving", false);
                }
            }
            return;
        }

        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);
            if (transform.position == m_MoveTarget)
            {
                m_IsMoving = false;
                if (m_Animator != null)
                {
                    m_Animator.SetBool("Moving", false);
                }
            }
        }
    }

    void TurnHappened()
    {
        if (m_IsDead || m_IsMoving || GameManager.Instance.PlayerController == null || GameManager.Instance.IsMinigameActive)
            return;

        var playerCell = GameManager.Instance.PlayerController.Cell;

        int xDist = playerCell.x - m_Cell.x;
        int yDist = playerCell.y - m_Cell.y;

        int absXDist = Mathf.Abs(xDist);
        int absYDist = Mathf.Abs(yDist);

        if ((xDist == 0 && absYDist == 1) || (yDist == 0 && absXDist == 1))
        {
            if (m_Animator != null)
            {
                m_Animator.SetTrigger("Attack");
            }
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.EnemyAttack);
            }
            GameManager.Instance.PlayerController.PlayTakeDamageAnimation();
            GameManager.Instance.ChangeFood(-AttackDamage);
        }
        else
        {
            if (absXDist > absYDist)
            {
                if (!TryMoveInX(xDist))
                {
                    TryMoveInY(yDist);
                }
            }
            else
            {
                if (!TryMoveInY(yDist))
                {
                    TryMoveInX(xDist);
                }
            }
        }
    }

    bool TryMoveInX(int xDist)
    {
        Vector2Int direction = (xDist > 0) ? Vector2Int.right : Vector2Int.left;
        return MoveTo(m_Cell + direction);
    }

    bool TryMoveInY(int yDist)
    {
        Vector2Int direction = (yDist > 0) ? Vector2Int.up : Vector2Int.down;
        return MoveTo(m_Cell + direction);
    }

    bool MoveTo(Vector2Int coord)
    {
        var board = GameManager.Instance.BoardManager;
        var targetCell = board.GetCellData(coord);

        if (targetCell == null || !targetCell.Passable)
            return false;

        CellObject objectInTargetCell = targetCell.ContainedObject;
        CellObject objectToLeaveBehind = m_ObjectUnderMe;

        if (objectInTargetCell != null)
        {
            if (objectInTargetCell is FoodObject || objectInTargetCell is CoinObject)
            {
                m_ObjectUnderMe = objectInTargetCell;
            }
            else
            {
                return false;
            }
        }
        else
        {
            m_ObjectUnderMe = null;
        }

        board.GetCellData(m_Cell).ContainedObject = objectToLeaveBehind;
        
        targetCell.ContainedObject = this;
        m_Cell = coord;

        m_MoveTarget = board.CellToWorld(coord) + m_VisualOffset;
        m_IsMoving = true;
        if (m_Animator != null)
        {
            m_Animator.SetBool("Moving", true);
            m_Animator.ResetTrigger("Attack");
        }

        return true;
    }
}