using UnityEngine;
using UnityEngine.UIElements;


public class ArtifactObject : MonoBehaviour
{
    public enum ArtifactType
    {
    Restore15EachLevel,
    HPPerLevel = Restore15EachLevel,
    MoneyMultiplier1_5,
    MoneyMultiplier2_5,
    DoubleDamage,
    ObsessionReduction2xPerPhase,
    DoubleGainsOnMinigameWin,
    PreventLifeBelowOne,
    BossTalisman,

    LuckyCharm,
    GoldenTouch,
    ObsessionCurse,
    GlassCannon,
    LifeDrainer,
    DiscountCard
    }

    [Header("Identification (CRUCIAL)")]
    public ArtifactType artifactType;
    [Tooltip("Unique ID for the save (eg: 'Item_01', 'Item_Luck').")]
    public string artifactID; 

    [Header("Mystery Settings")]
    public bool isMysteryItem = false;
    
    [Header("Display Info (Before Purchase)")]
    public string visibleName = "Unknown Artifact"; 
    [TextArea] public string unknownDescription = "A strange object. Its effects are unclear.";
    
    [Header("True Info (After Purchase / If Known)")]
    public string trueName = "Real Name"; 
    [TextArea] public string trueDescription = "The real effect of the item.";

    [Header("Economy")]
    public int cost = 100;

    [Header("Visuals")]
    public Sprite spriteTexture;
}