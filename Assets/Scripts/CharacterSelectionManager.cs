using UnityEngine;

public static class CharacterSelectionManager 
{
    private const string CHARACTER_KEY = "SelectedCharacterName";
    
    public static string SelectedCharacterDataName
    {
        get
        {
            return PlayerPrefs.GetString(CHARACTER_KEY, "Adventurer");
        }
        set
        {
            PlayerPrefs.SetString(CHARACTER_KEY, value);
            PlayerPrefs.Save();
        }
    }
}