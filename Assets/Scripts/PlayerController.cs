using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private BoardManager m_Board;
    private Vector2Int m_CellPosition;
    public Vector2Int Cell { get { return m_CellPosition; } }

    private bool m_IsGameOver;

    private Animator m_Animator;
    private SpriteRenderer m_SpriteRenderer; 
    private bool m_IsMoving;
    private Vector3 m_MoveTarget;
    public float MoveSpeed = 5f;
    public bool IsMoving { get { return m_IsMoving; } }
    
    [Header("Movement Settings")]
    public float MoveRepeatDelay = 0.1f;
    private float m_MoveTimer = 0f;

    private string m_CharacterName = "";

    public void ApplyCharacterAppearance(CharacterData data)
    {
        m_CharacterName = data.name; 
        
        if (m_Animator != null && data.AnimatorController != null)
        {
            m_Animator.runtimeAnimatorController = data.AnimatorController;
        }
        
        if (m_SpriteRenderer != null)
        {
            transform.localScale = data.Scale; 
            
            m_SpriteRenderer.flipX = false;
            m_SpriteRenderer.flipY = false;
        }
        
        if (m_Animator != null)
        {
            m_Animator.SetBool("Walk", false);
            m_Animator.SetBool("Walk_vertical", false);
        }
    }

    public void PlayTakeDamageAnimation()
    {
        if (m_Animator != null)
        {
            m_Animator.SetTrigger("Damage");
        }
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.PlayerHit);
        }
    }

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_SpriteRenderer = GetComponentInChildren<SpriteRenderer>(); 
    }

    public void Init()
    {
        m_IsGameOver = false;
        m_IsMoving = false;
        m_MoveTimer = 0f;
    }

    public void GameOver()
    {
        m_IsGameOver = true;
        m_IsMoving = false;

        if (m_Animator != null)
        {
            m_Animator.SetTrigger("Death");
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.PlayerDeath);
        }
    }

    public void Spawn(BoardManager boardManager, Vector2Int cell)
    {
        m_Board = boardManager;
        MoveTo(cell, true);
    }

    public void MoveTo(Vector2Int cell, bool immediate)
    {
        m_CellPosition = cell;
        if (immediate)
        {
            m_IsMoving = false;
            transform.position = m_Board.CellToWorld(m_CellPosition);
        }
        else
        {
            m_IsMoving = true;
            m_MoveTarget = m_Board.CellToWorld(m_CellPosition);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.PlayerStep, 0.1f);
            }
        }
    }
    
    private bool IsWarrior()
    {
        return m_CharacterName.Equals("Warrior", System.StringComparison.OrdinalIgnoreCase);
    }

    private void Update()
    {
        if (m_IsGameOver)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }
            return;
        }
        
        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);

            if (transform.position == m_MoveTarget)
            {
                m_IsMoving = false;
                m_Animator.SetBool("Walk", false);
                m_Animator.SetBool("Walk_vertical", false);
                
                if (m_SpriteRenderer != null) m_SpriteRenderer.flipY = false;

                var cellData = m_Board.GetCellData(m_CellPosition);
                if (cellData != null && cellData.ContainedObject != null)
                    cellData.ContainedObject.PlayerEntered();
            }
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.IsMinigameActive)
        {
            m_Animator.SetBool("Walk", false);
            m_Animator.SetBool("Walk_vertical", false);
            if (m_SpriteRenderer != null)
            {
                m_SpriteRenderer.flipX = false;
                m_SpriteRenderer.flipY = false;
            }
            return;
        }

        if (m_MoveTimer > 0)
        {
            m_MoveTimer -= Time.deltaTime;
            return; 
        }
        
        Vector2Int newCellTarget = m_CellPosition;
        bool hasMoved = false;

        if (m_SpriteRenderer != null) m_SpriteRenderer.flipY = false;

        if (Keyboard.current.upArrowKey.isPressed) 
        { 
            newCellTarget.y += 1; 
            hasMoved = true;
            
            if (IsWarrior()) 
            {
                m_Animator.SetBool("Walk_vertical", true);
                m_Animator.SetBool("Walk", false);
            }
            else
            {
                m_Animator.SetBool("Walk", true); 
                m_Animator.SetBool("Walk_vertical", false);
            }
        }
        else if (Keyboard.current.downArrowKey.isPressed) 
        { 
            newCellTarget.y -= 1; 
            hasMoved = true; 
            
            if (IsWarrior())
            {
                m_Animator.SetBool("Walk_vertical", true);
                m_Animator.SetBool("Walk", false);
                if (m_SpriteRenderer != null) m_SpriteRenderer.flipY = true;
            }
            else
            {
                m_Animator.SetBool("Walk", true); 
                m_Animator.SetBool("Walk_vertical", false);
                if (m_SpriteRenderer != null) m_SpriteRenderer.flipX = false; 
            }
        }
        else if (Keyboard.current.rightArrowKey.isPressed) 
        { 
            newCellTarget.x += 1; 
            hasMoved = true;
            m_Animator.SetBool("Walk", true);
            m_Animator.SetBool("Walk_vertical", false);
            if (m_SpriteRenderer != null) m_SpriteRenderer.flipX = false; 
        }
        else if (Keyboard.current.leftArrowKey.isPressed) 
        { 
            newCellTarget.x -= 1; 
            hasMoved = true; 
            m_Animator.SetBool("Walk", true);
            m_Animator.SetBool("Walk_vertical", false);
            if (m_SpriteRenderer != null) m_SpriteRenderer.flipX = true; 
        }

        if (hasMoved)
        {
            m_MoveTimer = MoveRepeatDelay;

            BoardManager.CellData cellData = m_Board.GetCellData(newCellTarget);

            if (cellData != null && cellData.Passable)
            {
                if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
                {
                    GameManager.Instance.TurnManager.Tick();
                }

                if (cellData.ContainedObject == null)
                {
                    MoveTo(newCellTarget, false);
                }
                else if (cellData.ContainedObject.PlayerWantsToEnter())
                {
                    MoveTo(newCellTarget, false);
                }
                else
                {
                    m_Animator.SetTrigger("Attack");
                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlaySFX(AudioManager.Instance.PlayerAttack);
                    
                    m_Animator.SetBool("Walk", false);
                    m_Animator.SetBool("Walk_vertical", false);
                }
            }
            else
            {
                m_Animator.SetTrigger("Attack");
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.PlayerAttack);
                
                m_Animator.SetBool("Walk", false);
                m_Animator.SetBool("Walk_vertical", false);
            }
        }
    }
}