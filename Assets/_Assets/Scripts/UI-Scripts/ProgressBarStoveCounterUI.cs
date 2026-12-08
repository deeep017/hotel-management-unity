using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBarStoveCounterUI : MonoBehaviour
{
    [SerializeField] private Image barImage;
    [SerializeField] private StoveCounter stoveCounter;

    private void Start()
    {
        stoveCounter.OnProgressChangeStove += StoveCounter_OnProgressChangeStove; ;
        barImage.fillAmount = 0;
        hide();
    }

    private void StoveCounter_OnProgressChangeStove(object sender, StoveCounter.OnProgressChangeStoveEventArgs e)
    {
        barImage.fillAmount = e.progress;

        if (e.progress == 0f || e.progress == 1f)
        {
            hide();
        }
        else
        {
            show();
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
