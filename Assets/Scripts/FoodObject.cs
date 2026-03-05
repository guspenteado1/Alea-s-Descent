using UnityEngine;

public class FoodObject : CellObject
{
   public int AmountGranted = 10;     
   
   public override void PlayerEntered()
   {
       if (AudioManager.Instance != null) 
        AudioManager.Instance.PlaySFX(AudioManager.Instance.MushroomPickup);
       Destroy(gameObject);
       GameManager.Instance.ChangeFood(AmountGranted);
   }
}