using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliveryManager : MonoBehaviour
{
    public event EventHandler OnRecipeSpawned;
    public event EventHandler OnRecipeCompleted;
    public event EventHandler OnRecipeSuccess;
    public event EventHandler OnRecipeFailed;
    public static DeliveryManager instance { get; private set; }

    [SerializeField] private RecipeListSO recipeListSO;
    private List<RecipeMakingSO> waitingListRecipe;
    private float SpawnRecipeTimer;
    private float MaxSpawnRecipeTimer = 4f;
    private int waitingRecipeMax = 4;
    private int SuccessfulRecipeDelivered = 0;

    private void Awake()
    {
        instance = this;    
        waitingListRecipe = new List<RecipeMakingSO>();
    }

    private void Update()
    {
        SpawnRecipeTimer -= Time.deltaTime;
        if(SpawnRecipeTimer <= 0f)
        {
            SpawnRecipeTimer = MaxSpawnRecipeTimer;

            if(KitchenGameManager.instance.IsGamePlaying() && waitingListRecipe.Count < waitingRecipeMax)
            {
                RecipeMakingSO waitingRecipe = recipeListSO.recipeMakinglist[UnityEngine.Random.Range(0, recipeListSO.recipeMakinglist.Count)];
                waitingListRecipe.Add(waitingRecipe);
                OnRecipeSpawned?.Invoke(this, EventArgs.Empty);
            }
        }

    }

    public void DeliverRecipe(PlateKitchenObject plateKitchenObject)
    {
        for(int i = 0; i < waitingListRecipe.Count; i++)
        {
            RecipeMakingSO recipeList = waitingListRecipe[i];

            if(recipeList.kitchenObjectsSOList.Count == plateKitchenObject.GetKitchenObjectListPlate().Count)
            {
                bool platesContentMatch = true; 
                foreach(KitchenObjectsSO recipekitchenObjectsSO in recipeList.kitchenObjectsSOList)
                {
                    bool ingrediantFound = false;
                    foreach (KitchenObjectsSO plateKitchenObjectSO in plateKitchenObject.GetKitchenObjectListPlate())
                    {
                        if(plateKitchenObjectSO == recipekitchenObjectsSO)
                        {
                            ingrediantFound = true;
                            break;
                        }
                    }   

                    if(!ingrediantFound)
                    {
                        platesContentMatch = false;
                    }

                }

                if (platesContentMatch)
                {
                    Debug.Log("Delivered");
                    waitingListRecipe.RemoveAt(i);
                    SuccessfulRecipeDelivered++;
                    OnRecipeCompleted?.Invoke(this, EventArgs.Empty);
                    OnRecipeSuccess?.Invoke(this, EventArgs.Empty);
                    return;
                }

            }

        }
        OnRecipeFailed?.Invoke(this, EventArgs.Empty);
        Debug.Log("Couldn't get Delivered");


    }

    public List<RecipeMakingSO> GetWaitingRecipeSOList()
    {
        return waitingListRecipe;
    }

    public int GetSuccessfulRecipeDelivered()
    {
        return SuccessfulRecipeDelivered;
    }
}
