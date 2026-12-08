using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BinCounter : BaseCounter
{
    public static event EventHandler OnTrashed;
    new public static void ResetStaticData()
    {
        OnTrashed = null;
    }
    public override void InteractWith(PlayerMovement player)
    {
        if(player.HasKitchenObjects())
        {
            player.GetKitchenObjects().SetKitchenObjectsParent(this);
            this.GetKitchenObjects().DestroySelf();
            OnTrashed?.Invoke(this,EventArgs.Empty);
        }
    }

}
    