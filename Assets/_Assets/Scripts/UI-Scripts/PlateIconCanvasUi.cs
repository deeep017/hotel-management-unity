using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlateIconCanvasUi : MonoBehaviour
{
    [SerializeField] private PlateKitchenObject plateKitchenObject;
    [SerializeField] private Transform iconTemplete;

    private void Awake()
    {
        iconTemplete.gameObject.SetActive(false);
    }
    private void Start()
    {
        plateKitchenObject.MakingProduct += PlateKitchenObject_MakingProduct;
    }
    private int i = 0;
    private void PlateKitchenObject_MakingProduct(object sender, PlateKitchenObject.MakingProductEventArgs e)
    {
        i++;
        UpdateVisual(i);
    }

    private void UpdateVisual(int i)
    {

        foreach (Transform child in transform)
        {
            if (child == iconTemplete) continue;
            Destroy(child.gameObject);
            
        }


        foreach (KitchenObjectsSO kitchenObjectsSO in plateKitchenObject.GetKitchenObjectListPlate())
        {
            Instantiate(iconTemplete, transform);
            iconTemplete.gameObject.SetActive(true);
            iconTemplete.GetComponent<PlateIconSingleUI>().SetKitchenObjectSO_UIicontemp(kitchenObjectsSO);
            iconTemplete.name = "iconTemplete" + " " + i;
        }

        foreach (Transform child in transform)
        {
            if(i==1)
            {
                if (child.name == "iconTemplete " + "(Clone)")
                {
                    Destroy(child.gameObject);
                }
            }
            else if (i > 1)
            {
                if (child.name == "iconTemplete " + (i - 1) + "(Clone)")
                {
                    Destroy(child.gameObject);
                }
            }
        }
        
    }
}
