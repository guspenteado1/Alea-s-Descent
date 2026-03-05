using UnityEngine;
using UnityEngine.TextCore.Text; 

public class FontPreloader : MonoBehaviour
{

    public FontAsset pressStart2PFontAsset; 

    void Awake()
    {
        if (pressStart2PFontAsset != null)
        {

            var name = pressStart2PFontAsset.name; 
            Debug.Log($"Font Asset '{name}' pre-loaded");
        }
        else
        {
            Debug.LogError("Font Asset not loaded");
        }
    }
}