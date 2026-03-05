using UnityEngine;

[CreateAssetMenu(menuName = "Character/Data")]
public class CharacterData : ScriptableObject
{
    public string CharacterName = "New character";
    
    [TextArea(3, 5)]
    public string Description = "Bio";

    public RuntimeAnimatorController AnimatorController; 
    public Sprite DefaultSprite;
    
    public Vector3 Scale = new Vector3(1, 1, 1); 

    [Header("Behavior Integration")]

    [Tooltip("The Persona Profile associated with this character.")]

    public PersonaProfile LinkedPersona;
}