using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearCounter : BaseCounter
{
    //[SerializeField] private KitchenObjectsSO kitchenObjectsSO;

    public override void  InteractWith(PlayerMovement player)
    {
        if(!HasKitchenObjects())
        {
            if(player.HasKitchenObjects())
            {
                player.GetKitchenObjects().SetKitchenObjectsParent(this);
            }
            else
            {

            }

        }
        else
        {
            if(!player.HasKitchenObjects())
            {
                GetKitchenObjects().SetKitchenObjectsParent(player);
            }
            else
            {
                if(player.GetKitchenObjects().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    // player has a plate
                    if(plateKitchenObject.TryAddIngredients(GetKitchenObjects().KitchenObjectsSO()))
                    {
                        GetKitchenObjects().DestroySelf();
                    }
                }
                if(this.GetKitchenObjects().TryGetPlate(out PlateKitchenObject plateKitchenObject2))
                {
                    if(plateKitchenObject2.TryAddIngredients(player.GetKitchenObjects().KitchenObjectsSO()))
                    {
                        player.GetKitchenObjects().DestroySelf();
                    }
                }
            }
        }
    }




}
