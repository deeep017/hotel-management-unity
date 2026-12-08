using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCounterVisual : MonoBehaviour
{
    [SerializeField] private PlateCounter plateCounter;
    [SerializeField] private Transform counterTopPoint;
    [SerializeField] private Transform platePrefab;
    [SerializeField] private float plateSpawnOffset = 0.1f;


    private List<GameObject> platesList;

    private void Awake()
    {
        platesList = new List<GameObject>();
    }
    private void Start()
    {
        plateCounter.SpawnPlateEvent += PlateCounter_SpawnPlateEvent;
        plateCounter.RemovePlateEvent += PlateCounter_RemovePlateEvent;
    }

    private void PlateCounter_RemovePlateEvent(object sender, System.EventArgs e)
    {
        GameObject plateGameObject = platesList[platesList.Count - 1];
        platesList.Remove(plateGameObject);
        Destroy(plateGameObject);
    }

    private void PlateCounter_SpawnPlateEvent(object sender, System.EventArgs e)
    {
        Transform plateVisual = Instantiate(platePrefab,counterTopPoint);

        plateVisual.localPosition  = new Vector3(0,plateSpawnOffset * platesList.Count,0); 

        platesList.Add(plateVisual.gameObject);
    }
}
