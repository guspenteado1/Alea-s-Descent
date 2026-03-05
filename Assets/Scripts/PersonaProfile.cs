using UnityEngine;

[CreateAssetMenu(fileName = "NewPersona", menuName = "EHealth/Persona Profile")]
public class PersonaProfile : ScriptableObject
{
    [Header("Identification")]
    public string personaName = "Default Persona";
    [TextArea(3, 10)]
    public string description = "The behavior profile for this character.";
    
    
    [Header("Core Playstyle Multipliers")]
    
    [Tooltip("Multiplier for monster aggression/enemy count (higher = more enemies). Used in BoardManager.")]
    public float monsterAggressionMultiplier = 1.0f;
    
    [Tooltip("Multiplier for coin collection rate (higher = optimized/greedy). Used in BoardManager.")]
    public float coinCollectionMultiplier = 1.0f;

    [Tooltip("Health percentage below which the player is likely to seek a pickup (lower = high risk). Used in FoodObject.")]
    public float healthPickupThreshold = 0.5f; 

    [Tooltip("Multiplier for the chance/frequency of using the Chest/Gambling mechanic. Used in TreasureObject.")]
    public float gamblingMechanicUsage = 1.0f; 

    [Tooltip("The base multiplier applied to the Bet Amount on the Risk Slider. Used in Minigame Controllers.")]
    public float riskSliderBetMultiplier = 1.0f; 
    

    [Header("Behavioral Flags")]
    [Tooltip("If true, player is likely to save frequently (lower passive Obsession cost per turn). Used in PlayerController.")]
    public bool prefersFrequentSaving = true;

    [Tooltip("If true, player defaults to 'Start With Less Health for More Money'. Used in GameManager.")]
    public bool prefersHighRiskStart = false; 
    
    [Tooltip("Multiplier for Obsession gained when collecting a Coin (Giulia gets a higher penalty). Used in CoinObject.")]
    public float coinObsessionGainMultiplier = 1.0f;
}

