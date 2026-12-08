using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterVisual : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    [SerializeField] private GameObject StoveOnGameObject;
    [SerializeField] private GameObject particlesGameObject;

    private void Start()
    {
        particlesGameObject.SetActive(false);
        StoveOnGameObject.SetActive(false);
        stoveCounter.OnProgressChangeStove += StoveCounter_OnProgressChangeStove;
        
    }

    private void StoveCounter_OnProgressChangeStove(object sender, StoveCounter.OnProgressChangeStoveEventArgs e)
    {
        e.state = stoveCounter.GetStoveCounterState();
        bool showVisual = (e.state == StoveCounter.State.cooking || e.state == StoveCounter.State.cooked);

        //Debug.Log(showVisual);
        StoveOnGameObject.SetActive(showVisual);
        particlesGameObject.SetActive(showVisual);
    }
}
