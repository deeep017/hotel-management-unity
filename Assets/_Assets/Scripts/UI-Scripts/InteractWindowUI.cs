using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractWindowUI : MonoBehaviour
{
    private void Start()
    {
        KitchenGameManager.instance.OnStateChanged += KitchenGameManager_OnStateChanged;
        show();
    }

    private void KitchenGameManager_OnStateChanged(object sender, System.EventArgs e)
    {
        if(KitchenGameManager.instance.IsGameInCountdownToStart())
        {
            hide();
        }
    }

    public void hide()
    {
        gameObject.SetActive(false);
    }

    private void show()
    {
        gameObject.SetActive(true);
    }
}
