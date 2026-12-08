using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryManagerSingleUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI recipeNameText;
    [SerializeField] private Transform IconContainer;
    [SerializeField] private Transform IconTemplete;

    private void Start()
    {
        IconTemplete.gameObject.SetActive(false);
    }
    public void SetRecipeSO(RecipeMakingSO recipeMakingSO)
    {
        recipeNameText.text = recipeMakingSO.RecipeName;

        foreach(Transform child in  IconContainer)
        {
            if(child == IconTemplete)
            {
                continue;
            }
            Destroy(child.gameObject);
        }

        foreach(KitchenObjectsSO kitchenObjectsSO in recipeMakingSO.kitchenObjectsSOList)
        {
            Transform iconTransform = Instantiate(IconTemplete, IconContainer);
            iconTransform.gameObject.SetActive(true);
            iconTransform.GetComponent<Image>().sprite = kitchenObjectsSO.sprite;
        }

    }




}
