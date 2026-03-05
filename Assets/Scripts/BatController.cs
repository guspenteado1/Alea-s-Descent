using UnityEngine;
using System.Collections;

public class BatController : MonoBehaviour
{
    private Vector3 m_TargetPosition;
    private float m_Speed = 4.0f;
    
    
    private SpriteRenderer m_SpriteRenderer;
    private Animator m_Animator;

    private enum BatState { Hidden, Approaching, Hovering, Leaving }
    private BatState m_State = BatState.Hidden;

    public void Init()
    {
        m_SpriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (m_SpriteRenderer == null) m_SpriteRenderer = GetComponent<SpriteRenderer>();
        
        m_Animator = GetComponentInChildren<Animator>();
        if (m_Animator == null) m_Animator = GetComponent<Animator>();

        gameObject.SetActive(false);
    }

    public void Spawn(Vector3 startPos, Vector3 targetPos)
    {
        transform.position = startPos;
        m_TargetPosition = targetPos;
        m_State = BatState.Approaching;
        gameObject.SetActive(true);
        
        if (m_Animator != null)
        {
            m_Animator.SetBool("Fly", true);
        }
        
        if (m_SpriteRenderer != null)
        {
            m_SpriteRenderer.flipX = (targetPos.x < startPos.x);
        }
    }

    public void Leave(Vector3 exitPos)
    {
        m_TargetPosition = exitPos;
        m_State = BatState.Leaving;
        
        if (m_SpriteRenderer != null)
        {
            m_SpriteRenderer.flipX = (exitPos.x < transform.position.x);
        }
    }

    void Update()
    {
        if (m_State == BatState.Hidden) return;

        if (m_State == BatState.Approaching)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_TargetPosition, m_Speed * Time.deltaTime);
            
            float wave = Mathf.Sin(Time.time * 5f) * 0.02f;
            transform.position += new Vector3(0, wave, 0);

            if (Vector3.Distance(transform.position, m_TargetPosition) < 0.1f)
            {
                m_State = BatState.Hovering;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.ShowBatDialogue();
                }
            }
        }
        else if (m_State == BatState.Hovering)
        {
            float hoverY = Mathf.Sin(Time.time * 3f) * 0.5f * Time.deltaTime;
            transform.position += new Vector3(0, hoverY, 0);
        }
        else if (m_State == BatState.Leaving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_TargetPosition, m_Speed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, m_TargetPosition) < 0.1f)
            {
                if (m_Animator != null)
                {
                    m_Animator.SetBool("Fly", false);
                }

                gameObject.SetActive(false);
                m_State = BatState.Hidden;
            }
        }
    }
}