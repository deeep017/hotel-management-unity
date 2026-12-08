using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using static CuttingCounter;

public class StoveCounter : BaseCounter
{
    public event EventHandler<OnProgressChangeStoveEventArgs> OnProgressChangeStove;
    public event EventHandler OnSoundPlay;
    public event EventHandler OnSoundPause;
    public class OnProgressChangeStoveEventArgs : EventArgs
    {
        public State state;
        public float progress;
    }
    public enum State
    {
        idle,
        cooking,
        cooked,
        burnt
    };

    private  State state;
    [SerializeField] private CookingObjectsSO[] CookingObjectsSOArray;

    private float MaxCookTime = 0;
    private CookingObjectsSO cookingObjectsSO;
    private float MaxBurntTime = 0;



    private void Start()
    {
        state = State.idle;
    }
    private void LateUpdate()
    {

        switch(state)
        {
            case State.idle:
                OnSoundPause?.Invoke(this, EventArgs.Empty);
                MaxCookTime = 0;
                MaxBurntTime = 0;
                break;

            case State.cooking:
                if (HasKitchenObjects())
                {
                    MaxCookTime += Time.deltaTime;
                    OnSoundPlay?.Invoke(this, EventArgs.Empty);
                    OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                    {
                        progress = MaxCookTime / cookingObjectsSO.maxCookingTime,
                    }) ;
                    if (MaxCookTime >= cookingObjectsSO.maxCookingTime)
                    {
                        MaxCookTime = 0;
                        GetKitchenObjects().DestroySelf();
                        KitchenObjects.SpawnKitchenbjects(cookingObjectsSO.output, this);
                        cookingObjectsSO = FindTheCookingObjectSO(GetKitchenObjects().KitchenObjectsSO());
                        state = State.cooked;
                        OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                        {
                            state = state,
                            progress = 0,
                        }) ;
                    }
                }


                break;

            case State.cooked:
                if (HasKitchenObjects())
                {
                    MaxBurntTime += Time.deltaTime;
                    OnSoundPlay?.Invoke(this, EventArgs.Empty);

                    OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                    {
                        progress = MaxBurntTime/ cookingObjectsSO.maxCookingTime
                    });
                    if (MaxBurntTime >= cookingObjectsSO.maxCookingTime)
                    {
                        MaxBurntTime = 0;
                        GetKitchenObjects().DestroySelf();
                        KitchenObjects.SpawnKitchenbjects(cookingObjectsSO.output, this);
                        state = State.burnt;
                        Debug.LogError("OOhno  BURNT!!!!!!!");
                        cookingObjectsSO = FindTheCookingObjectSO(GetKitchenObjects().KitchenObjectsSO());
                        OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                        {
                            state = state,
                            progress = 0,
                        }) ;
                    }
                }
                break;

            case State.burnt:
                OnSoundPause?.Invoke(this, EventArgs.Empty);

                break;


        }

        
    }
    public override void InteractWith(PlayerMovement player)
    {
        if (!HasKitchenObjects())
        {
            if (player.HasKitchenObjects())
            {
                if (isCookable(player.GetKitchenObjects().KitchenObjectsSO()))
                {
                    player.GetKitchenObjects().SetKitchenObjectsParent(this);
                    cookingObjectsSO = FindTheCookingObjectSO(GetKitchenObjects().KitchenObjectsSO());

                    state = State.cooking;
                    OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                    {
                        state = state,
                        progress = 0,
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
                state = State.idle;
                OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                {
                    state = state,
                    progress = 0,
                });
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
                    state = State.idle;
                    OnProgressChangeStove?.Invoke(this, new OnProgressChangeStoveEventArgs
                    {
                        state = state,
                        progress = 0,
                    });
                }
            }
            
        }
    }


    private bool isCookable(KitchenObjectsSO inputSO)
    {
        CookingObjectsSO outputSO = FindTheCookingObjectSO(inputSO);
        return outputSO != null;
    }
    private KitchenObjectsSO FindTheOutputGivenInPUT(KitchenObjectsSO inputSO)
    {
        CookingObjectsSO outputSO = FindTheCookingObjectSO(inputSO);
        if (outputSO != null)
        {
            return outputSO.output;
        }
        else
        {
            return null;
        }
    }
    private  CookingObjectsSO FindTheCookingObjectSO(KitchenObjectsSO inputSO)
    {

        foreach (CookingObjectsSO cookingObjectsSO in CookingObjectsSOArray)
        {
            if (inputSO == cookingObjectsSO.input)
            {
                return cookingObjectsSO;
            }
        }
        return null;
    }

    public  State GetStoveCounterState()
    {
        return this.state;
    }
}
