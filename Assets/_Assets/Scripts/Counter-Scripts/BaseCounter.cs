using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseCounter : MonoBehaviour,IKitchenObjectsParent
{
    public static event EventHandler OnObjectPlaced;
    [SerializeField] private Transform counterTopPoint;
    private KitchenObjects kitchenObjects;

    public static void ResetStaticData()
    {
        OnObjectPlaced = null;
    }

    public virtual void InteractWith(PlayerMovement player)
    {

    }
    
    public virtual void InteractWithCutting(PlayerMovement player)
    {

    }


    public Transform GetKitchenObjectFollowTransform()
    {
        return counterTopPoint;
    }


    public void SetKitchenObject(KitchenObjects kitchenObjects)
    {
        this.kitchenObjects = kitchenObjects;
        if (kitchenObjects != null)
        {
            OnObjectPlaced?.Invoke(this,EventArgs.Empty);
        }
    }

    public KitchenObjects GetKitchenObjects()
    {
        return kitchenObjects;
    }

    public void ClearKitchenObjects()
    {
        kitchenObjects = null;
    }

    public bool HasKitchenObjects()
    {
        return kitchenObjects != null;
    }





}
