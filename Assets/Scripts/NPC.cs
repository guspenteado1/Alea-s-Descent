using UnityEngine;

public class NPC : CellObject
{
    [Header("NPC Configuration")]
    public NPCDialogueData DialogueData;
    private Animator m_Animator;

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
    }
    
    public override bool PlayerWantsToEnter()
    {
        GameManager.Instance.StartNPCDialogue(this);
        
        return false;
    }
}