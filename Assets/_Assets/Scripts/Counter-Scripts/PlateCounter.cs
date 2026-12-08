using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlateCounter : BaseCounter
{
    public event EventHandler SpawnPlateEvent;
    public event EventHandler RemovePlateEvent;

    
    [SerializeField] private int MaxPlatesOnCounter = 5;
    [SerializeField] private float MaxSpawnTime = 4;
    [SerializeField] private KitchenObjectsSO plateKitchenObjectSO;

    private float SpawnTime;
    private int  PlatesOnCounter ;

    private void Awake()
    {
        SpawnTime = 0 ;
        PlatesOnCounter = 0 ;
    }
    private void Update()
    {
        SpawnTime += Time.deltaTime ;

        if( SpawnTime > MaxSpawnTime )
        {
            SpawnTime = 0 ;
            if(KitchenGameManager.instance.IsGamePlaying() && PlatesOnCounter < MaxPlatesOnCounter )
            {
                PlatesOnCounter += 1;
                SpawnPlateEvent?.Invoke(this,EventArgs.Empty);
            }
        }
    }

    public override void InteractWith(PlayerMovement player)
    {
        if(!player.HasKitchenObjects())
        {
            if(PlatesOnCounter>0)
            {
                PlatesOnCounter--;
                RemovePlateEvent?.Invoke(this, EventArgs.Empty);
                KitchenObjects.SpawnKitchenbjects(plateKitchenObjectSO,player);

            }
        }
        else 
        {
            if(isQualifiedDirectlyOnPlate(player.GetKitchenObjects().KitchenObjectsSO()))
            {
                if (PlatesOnCounter > 0)
                {
                    PlatesOnCounter--;
                    RemovePlateEvent?.Invoke(this, EventArgs.Empty);
                    KitchenObjects.SpawnKitchenbjects(plateKitchenObjectSO, player);

                }
            }
            
        }
    }

    private bool isQualifiedDirectlyOnPlate(KitchenObjectsSO koSO)
    {
        if (koSO.objName == "CheeseSlices" || koSO.objName == "TomatoSlices")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}
