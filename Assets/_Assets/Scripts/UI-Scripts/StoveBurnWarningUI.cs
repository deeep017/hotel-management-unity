using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StoveBurnWarningUI : MonoBehaviour
{
    [SerializeField] private Image image;

    [SerializeField] private StoveCounter stoveCounter;

    private void Start()
    {
        stoveCounter.OnProgressChangeStove += StoveCounter_OnProgressChangeStove;
        hide();
    }

    private void StoveCounter_OnProgressChangeStove(object sender, StoveCounter.OnProgressChangeStoveEventArgs e)
    {
        float burnShowProgressAmount = 0.5f;

        bool Show = (stoveCounter.GetStoveCounterState() == StoveCounter.State.cooked) && (e.progress >= burnShowProgressAmount);

        if (Show)
        {
            show();
        }
        else
        {
            hide();
        }    

    }


    private void show()
    {
        gameObject.SetActive(true);
    }
    private void hide()
    {
        gameObject.SetActive(false);

    }
}
