using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static PlateKitchenObject;

public class PlateCompleteVisual : MonoBehaviour
{
    [SerializeField] private PlateKitchenObject plateKitchenObject;

    [Serializable]
    public struct KOGameObjectArray
    {
        public KitchenObjectsSO kitchenObjectsSO;
        public GameObject gameObject;
    }
    

    [SerializeField] private List<KOGameObjectArray> KOgameObjectsArray;
    private void Start()
    {
        plateKitchenObject.MakingProduct += PlateKitchenObject_MakingProduct;
        foreach (KOGameObjectArray kitchenObjectGameObjects in KOgameObjectsArray)
        {
            kitchenObjectGameObjects.gameObject.SetActive(false);
        }
    }
    private void PlateKitchenObject_MakingProduct(object sender, PlateKitchenObject.MakingProductEventArgs e)
    {
        foreach (KOGameObjectArray kitchenObjectGameObjects in KOgameObjectsArray)
        {
            if(kitchenObjectGameObjects.kitchenObjectsSO == e.kitchenObjectsSO )
            {
                kitchenObjectGameObjects.gameObject.SetActive(true);
            }
        }
    }
}
