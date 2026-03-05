using UnityEngine;
using System.Collections;

public class BossObject : CellObject
{
    private Animator m_Animator;
    private bool m_HasTriggered = false; 
    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    public override void PlayerEntered()
    {
        if (m_HasTriggered) return;
        m_HasTriggered = true;
        
        GameManager.Instance.StartBossSequence(this);
    }

    public override bool PlayerWantsToEnter()
    {
        PlayerEntered();
        return false; 
    }
    
    public void PlayAttackAnimation()
    {
        if(m_Animator != null) m_Animator.SetTrigger("Attack");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() != null || other.CompareTag("Player"))
        {
            Debug.Log("Le joueur a touché la zone du Boss !");
            PlayerEntered();
        }
    }

}