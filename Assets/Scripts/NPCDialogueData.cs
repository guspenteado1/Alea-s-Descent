using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NPC_Dialogue", menuName = "Game/NPC Dialogue Data")]
public class NPCDialogueData : ScriptableObject
{
    [Header("NPC Type")]
    public string NpcName = "Default NPC";

    [Header("Level 1 Dialogues (Game Start)")]
    [TextArea(3, 5)]
    public List<string> Level1Dialogues = new List<string>();

    [Header("Good Progress Dialogues (Later Levels)")]
    [TextArea(3, 5)]
    public List<string> GoodProgressDialogues = new List<string>();

    [Header("Bad Progress Dialogues (Later Levels)")]
    [TextArea(3, 5)]
    public List<string> BadProgressDialogues = new List<string>();
    
    [Header("Neutral/Fallback Dialogues")]
    [TextArea(3, 5)]
    public List<string> NeutralProgressDialogues = new List<string>();
    
    [Header("Milestone/Event Dialogues")]

    [Tooltip("Player passed Level 1.")]
    [TextArea(3, 5)]
    public List<string> AfterLevel1Win;

    [Tooltip("Player won a big prize in a minigame (e.g., 5x).")]
    [TextArea(3, 5)]
    public List<string> WonBigPrize;
    
    [Tooltip("Player lost the first minigame of the adventure.")]
    [TextArea(3, 5)]
    public List<string> FirstMinigameLoss;
    
    [Tooltip("Player won a minigame for the second time overall.")]
    [TextArea(3, 5)]
    public List<string> SecondMinigameWin;

    [Tooltip("Player had at least 2 consecutive wins in minigames.")]
    [TextArea(3, 5)]
    public List<string> TwoConsecutiveWins;

    [Tooltip("Player had at least 2 consecutive losses in minigames.")]
    [TextArea(3, 5)]
    public List<string> TwoConsecutiveLosses;

    [Tooltip("Player passed Level 7.")]
    [TextArea(3, 5)]
    public List<string> PassedLevel7;

    [Tooltip("Life and Obsession have been at critical levels (Life < 20 AND Obsession > 80).")]
    [TextArea(3, 5)]
    public List<string> CriticalStatusHit;
    
    [Tooltip("Player purchased the first item in the Workshop.")]
    [TextArea(3, 5)]
    public List<string> PurchasedOneArtifact;

    [Tooltip("Player purchased at least two items in the Workshop.")]
    [TextArea(3, 5)]
    public List<string> PurchasedTwoOrMoreArtifacts;
}