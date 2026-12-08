using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlateKitchenObject : KitchenObjects
{
    public event EventHandler <MakingProductEventArgs> MakingProduct;

    public class MakingProductEventArgs : EventArgs
    {
        public KitchenObjectsSO kitchenObjectsSO; 
    }

    private List<KitchenObjectsSO> KitchenObjectSOList;
    [SerializeField] private List<KitchenObjectsSO> MaxKitchenObjectSOList;

    private void Awake()
    {
        KitchenObjectSOList = new List<KitchenObjectsSO>();
    }
    public  bool TryAddIngredients(KitchenObjectsSO kitchenObjectsSO)
    {
        if (!MaxKitchenObjectSOList.Contains(kitchenObjectsSO))
        {
            return false;
        }

        if(KitchenObjectSOList.Contains(kitchenObjectsSO))
        {
            //already there cannot readd
            return false;
        }
        else
        {
            KitchenObjectSOList.Add(kitchenObjectsSO);
            MakingProduct?.Invoke(this, new MakingProductEventArgs
            {
                kitchenObjectsSO = kitchenObjectsSO
            }) ;
            return true;
        }
    }

    public List<KitchenObjectsSO> GetKitchenObjectListPlate()
    {
        return KitchenObjectSOList;
    }
}
    
