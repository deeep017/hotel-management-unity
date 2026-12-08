using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class CuttingCounter : BaseCounter
{
    public static event EventHandler OnAnyCut;


    new public static void ResetStaticData()
    {
        OnAnyCut = null;
    }

    public event EventHandler <OnProgressChangeEventArgs> OnProgressChange;
    public class OnProgressChangeEventArgs : EventArgs
    {
        public float ProgressNormalized;
    }

    public event EventHandler cut;

    [SerializeField] private CuttingObjectsSO[] CuttingObjectsSOArray;
    //[SerializeField] private KitchenObjectsSO kitchenObjectsSO11;

    private int checkMaxCutTime = 0;

    public override void InteractWith(PlayerMovement player)
    {
        if (!HasKitchenObjects())
        {
            if (player.HasKitchenObjects())
            {
                if(isCuttable(player.GetKitchenObjects().KitchenObjectsSO()))
                {
                    player.GetKitchenObjects().SetKitchenObjectsParent(this);
                    checkMaxCutTime = 0;

                    CuttingObjectsSO outputFrom = FindTheCuttingObjectSO(GetKitchenObjects().KitchenObjectsSO());
                    OnProgressChange?.Invoke(this, new OnProgressChangeEventArgs()
                    {
                        ProgressNormalized = (float)checkMaxCutTime/outputFrom.maxCuttingTime
                    });

                }
                else
                {   
                    Debug.LogError("Cannot put this KitchenObject on CuttingCounter ");
                }
                
            }

        }
        else
        {
            if (!player.HasKitchenObjects())
            {
                GetKitchenObjects().SetKitchenObjectsParent(player);
            }
            else
            {
                if (player.GetKitchenObjects().TryGetPlate(out PlateKitchenObject plateKitchenObject))
                {
                    // player has a plate
                    if (plateKitchenObject.TryAddIngredients(GetKitchenObjects().KitchenObjectsSO()))
                    {
                        GetKitchenObjects().DestroySelf();
                    }
                }
            }
        }
    }

    public override void InteractWithCutting(PlayerMovement player)
    {
        
        if (HasKitchenObjects() && isCuttable(GetKitchenObjects().KitchenObjectsSO())) 
        {
            checkMaxCutTime++;
            CuttingObjectsSO outputFrom = FindTheCuttingObjectSO(GetKitchenObjects().KitchenObjectsSO());
            OnAnyCut?.Invoke(this,EventArgs.Empty);

            OnProgressChange?.Invoke(this, new OnProgressChangeEventArgs()
            {
                ProgressNormalized = (float)checkMaxCutTime / outputFrom.maxCuttingTime
            });
            cut?.Invoke(this,EventArgs.Empty);      

            if (outputFrom.maxCuttingTime <= checkMaxCutTime)
            {
                KitchenObjectsSO kitchenObjectsSO = FindTheOutputGivenInput(GetKitchenObjects().KitchenObjectsSO());

                GetKitchenObjects().DestroySelf();
                KitchenObjects.SpawnKitchenbjects(kitchenObjectsSO, this);
                checkMaxCutTime = 0;
            }
            
        }
    }

    private bool isCuttable(KitchenObjectsSO inputSO)
    {
        CuttingObjectsSO outputSO = FindTheCuttingObjectSO(inputSO);
        return outputSO != null;
    }
    private KitchenObjectsSO FindTheOutputGivenInput(KitchenObjectsSO inputSO)
    {
        CuttingObjectsSO outputSO = FindTheCuttingObjectSO(inputSO);
        if(outputSO!=null)
        {
            return outputSO.output;
        }
        else
        {
            return null;
        }
    }
    private CuttingObjectsSO FindTheCuttingObjectSO(KitchenObjectsSO inputSO)
    {

        foreach (CuttingObjectsSO cuttingObjectsSO in CuttingObjectsSOArray)
        {
            if (inputSO == cuttingObjectsSO.input)
            {
                return cuttingObjectsSO;
            }
        }
        return null;
    }

}
