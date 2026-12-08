using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameStartCoutdownUI : MonoBehaviour
{
    private const string TRIGGER_NUMBER_POPUP = "NumberPopup";

    [SerializeField] private TextMeshProUGUI countDowntext;
    private int prev_CountDownNumber = 0 ;
    private Animator animator;

    private void Start()
    {
        KitchenGameManager.instance.OnStateChanged += Instance_OnStateChanged;
        animator = GetComponent<Animator>();
    }

    private void Instance_OnStateChanged(object sender, System.EventArgs e)
    {
        if(KitchenGameManager.instance.IsGameInCountdownToStart())
        {
            show();
        }
        else
        {
            hide();
        }

    }

    private void Update()
    {
        //countDowntext.text = KitchenGameManager.instance.GetCountdownToStartTimer().ToString("F2");//f2 is for only 2points decimal//
        
        int countDownNumber = Mathf.CeilToInt(KitchenGameManager.instance.GetCountdownToStartTimer());
        countDowntext.text = countDownNumber.ToString();
        if(prev_CountDownNumber != countDownNumber)
        {
            prev_CountDownNumber = countDownNumber;
            animator.SetTrigger(TRIGGER_NUMBER_POPUP);
            SoundManager.instance.PlayCountDownSound();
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
