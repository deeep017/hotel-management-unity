using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoveCounterSound : MonoBehaviour
{
    [SerializeField] private StoveCounter stoveCounter;
    [SerializeField] private AudioSource audioSource;
    public bool playSound = false;
    public bool PlayWarningSound;

    private float WarningSoundTimer;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

    }

    private void Start()
    {
        stoveCounter.OnSoundPlay += StoveCounter_OnSoundPlay;
        stoveCounter.OnSoundPause += StoveCounter_OnSoundPause;
        stoveCounter.OnProgressChangeStove += StoveCounter_OnProgressChangeStove;
        
    }

    
    private void StoveCounter_OnSoundPause(object sender, System.EventArgs e)
    {
        //audioSource.Pause();
    }

    private void StoveCounter_OnSoundPlay(object sender, System.EventArgs e)
    {
        //Debug.Log("Play");
        //audioSource.Play();
    }

    private void StoveCounter_OnProgressChangeStove(object sender, StoveCounter.OnProgressChangeStoveEventArgs e)
    {
        if(e.progress > 0)
        {
            audioSource.Play();
        }
        else
        {
            audioSource?.Pause();
        }
        /*
        audioSource.Pause();
        
        e.state = stoveCounter.GetStoveCounterState();
        
        playSound = e.state == StoveCounter.State.cooking|| e.state == StoveCounter.State.cooked;

        if (playSound)
        {
            Debug.Log("playSound  "+ playSound);
            audioSource.Play();
        }
        else
        {
            Debug.Log("Pause");
            audioSource.Pause();
        }
        */

        float burnShowProgressAmount = 0.5f;

        PlayWarningSound = (stoveCounter.GetStoveCounterState() == StoveCounter.State.cooked) && (e.progress >= burnShowProgressAmount);
    }


    private void Update()
    {
        if(PlayWarningSound)
        {
            WarningSoundTimer -= Time.deltaTime;
            if (WarningSoundTimer < 0)
            {
                float WarningSoundTimerMax = 0.2f;
                WarningSoundTimer = WarningSoundTimerMax;
                SoundManager.instance.PlayWarningSound(stoveCounter.transform.position);

            }
        }
        
    }






}
