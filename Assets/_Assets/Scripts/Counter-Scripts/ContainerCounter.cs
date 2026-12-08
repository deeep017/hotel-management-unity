using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerCounter : BaseCounter
{

    public event EventHandler playerObjectHold;
    [SerializeField] private KitchenObjectsSO kitchenObjectsSO;



    public override void InteractWith(PlayerMovement player)
    {
        if (!HasKitchenObjects())
        {
            if(!player.HasKitchenObjects())
            {
                KitchenObjects.SpawnKitchenbjects(kitchenObjectsSO,player);
                playerObjectHold?.Invoke(this, EventArgs.Empty);

            }
            else
            {
                if (player.HasKitchenObjects())
                {

                }
            }
        }

        else
        {
            
        }


    }



}
