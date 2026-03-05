using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class PersonaStatModifiers
{
    [Tooltip("Multiplier for monster aggression (Default 1 = No Change). >1 increases, <1 decreases.")]
    public float MonsterAggression = 1.0f;

    [Tooltip("Multiplier for coin collection rate (Default 1 = No Change).")]
    public float CoinCollection = 1.0f;

    [Tooltip("Multiplier for health pickup threshold (Default 1 = No Change).")]
    public float HealthPickupThreshold = 1.0f;

    [Tooltip("Multiplier for gambling frequency (Default 1 = No Change).")]
    public float GamblingMechanicUsage = 1.0f;

    [Tooltip("Multiplier for risk slider bet amount (Default 1 = No Change).")]
    public float RiskSliderBet = 1.0f;

    [Tooltip("Multiplier for obsession gain from coins (Default 1 = No Change).")]
    public float CoinObsessionGain = 1.0f;
}

[System.Serializable]
public class BatQuestionEntry
{
    [TextArea(3, 5)] 
    public string QuestionText;
    
    [Header("Options Text")]
    public string OptionPositiveText = "Yes";
    public string OptionNegativeText = "No";

    [Space(10)]
    [Header("Consequences if 'YES' is chosen")]
    [Tooltip("Set multipliers for the Persona stats here.")]
    public PersonaStatModifiers PositiveOutcome;

    [Space(10)]
    [Header("Consequences if 'NO' is chosen")]
    [Tooltip("Set multipliers for the Persona stats here.")]
    public PersonaStatModifiers NegativeOutcome;
}

[CreateAssetMenu(fileName = "NewBatQuestions", menuName = "Game/Bat Question Profile")]
public class BatQuestionProfile : ScriptableObject
{
    [Header("Pool of Questions")]
    public List<BatQuestionEntry> Questions;
}