using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu()]
public class RecipeMakingSO : ScriptableObject
{
    public List<KitchenObjectsSO> kitchenObjectsSOList;
    public string RecipeName;
}
