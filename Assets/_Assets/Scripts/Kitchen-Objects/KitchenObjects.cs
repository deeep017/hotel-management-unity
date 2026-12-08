using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class KitchenObjects : MonoBehaviour
{
    [SerializeField]public  KitchenObjectsSO kitchenObjectsSO;
    

    private IKitchenObjectsParent kitchenObjectParent;


    public KitchenObjectsSO KitchenObjectsSO()
    {
        return kitchenObjectsSO;
    }

    private void Start()
    {
        //SetCuttingTime();
    }
    public void SetKitchenObjectsParent(IKitchenObjectsParent kitchenObjectParent)
    {
        if(kitchenObjectParent != null)
        {
            if (this.kitchenObjectParent != null)
            {
                this.kitchenObjectParent.ClearKitchenObjects();
            }

            this.kitchenObjectParent = kitchenObjectParent;
            if (kitchenObjectParent.HasKitchenObjects())
            {
                //Debug.LogError("IKitchenObjectsParent Already has a kitchen Object");
            }
            kitchenObjectParent.SetKitchenObject(this);

            transform.parent = kitchenObjectParent.GetKitchenObjectFollowTransform();
            transform.localPosition = Vector3.zero;
        }
        
        
    }

    public IKitchenObjectsParent GetClearCounter()
    {
        return kitchenObjectParent;
    }

    public void DestroySelf()
    {
        kitchenObjectParent.ClearKitchenObjects();
        Destroy(gameObject);
        
    }
    private int exampleIntValue;
    private void  SetCuttingTime()
    {

        if (kitchenObjectsSO.objName == "Tomato" || kitchenObjectsSO.objName == "Cheese Block")
        {
            exampleIntValue = 3;
        }
        else if(kitchenObjectsSO.objName == "Cabbage")
        {
            exampleIntValue = 5;
        }
        else
        {
            exampleIntValue = 4;
        }
        kitchenObjectsSO.MaxCuttingTime = exampleIntValue;
        
    }

    public int GetCuttingTime()
    {
        return this.kitchenObjectsSO.MaxCuttingTime;
    }

    public bool TryGetPlate(out PlateKitchenObject plateKitchenObject)
    {
        if(this is null)
        {
            Debug.Log("omg");
            plateKitchenObject = null;
            return false;
        }
        else
        if(this is  PlateKitchenObject)
        {
            plateKitchenObject = this as PlateKitchenObject;
            return true;
        }
        else
        {
            plateKitchenObject = null;
            return false;
        }
    }

    public static KitchenObjects SpawnKitchenbjects(KitchenObjectsSO kitchenObjectSO,IKitchenObjectsParent kitchenObjectsParent)
    {
        Transform kitchenObjectsTransform = Instantiate(kitchenObjectSO.prefab);
        KitchenObjects kitchenObject = kitchenObjectsTransform.GetComponent<KitchenObjects>();
        kitchenObject.SetKitchenObjectsParent(kitchenObjectsParent);
        kitchenObject.kitchenObjectsSO = kitchenObjectSO;
        return kitchenObject;
    }
}
