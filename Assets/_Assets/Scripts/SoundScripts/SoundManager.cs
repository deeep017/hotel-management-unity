using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    
    public static SoundManager instance { get; private set; }
    [SerializeField] private SoundManagerSO audioClipsSO;

    public float Volume = 1f;
    private const string PlayerPrefString = "SoundEffectsVolume";

    private void Awake()
    {
        instance = this;

        Volume = PlayerPrefs.GetFloat(PlayerPrefString,1f);
    }
    private void Start()
    {
        DeliveryManager.instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
        DeliveryManager.instance.OnRecipeFailed += DeliveryManager_OnRecipeFailed;
        CuttingCounter.OnAnyCut += CuttingCounter_OnAnyCut;
        PlayerMovement.Instance.OnPickSomething += Instance_OnPickSomething;
        BaseCounter.OnObjectPlaced += BaseCounter_OnObjectPlaced;
        BinCounter.OnTrashed += BinCounter_OnTrashed;
    }

    private void BinCounter_OnTrashed(object sender, System.EventArgs e)
    {
        BinCounter binCounter = sender as BinCounter;
        PlaySound(audioClipsSO.trash,binCounter.transform.position);    
    }

    private void BaseCounter_OnObjectPlaced(object sender, System.EventArgs e)
    {
        BaseCounter baseCounter = sender as BaseCounter;
        PlaySound(audioClipsSO.objectDrop,baseCounter.transform.position);
    }

    private void Instance_OnPickSomething(object sender, System.EventArgs e)
    {
        PlaySound(audioClipsSO.obejctPickup, PlayerMovement.Instance.transform.position);
    }

    private void CuttingCounter_OnAnyCut(object sender, System.EventArgs e)
    {
        CuttingCounter cuttingCounter = sender as CuttingCounter;
        PlaySound(audioClipsSO.chop, cuttingCounter.transform.position);
    }

    private void DeliveryManager_OnRecipeFailed(object sender, System.EventArgs e)
    {
        DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
        PlaySound(audioClipsSO.deliveryFail,deliveryCounter.transform.position);
    }

    private void DeliveryManager_OnRecipeSuccess(object sender, System.EventArgs e)
    {
        DeliveryCounter deliveryCounter = DeliveryCounter.Instance;
        PlaySound(audioClipsSO.deliverySuccess, deliveryCounter.transform.position);
    }

    private void PlaySound(AudioClip[] audioClipArray, Vector3 position, float volume = 1f)
    {
        AudioSource.PlayClipAtPoint(audioClipArray[Random.Range(0,audioClipArray.Length)], position, volume);
    }
    private void PlaySound(AudioClip audioClip,Vector3 position,float volumeMultiplier = 1f)
    {
        AudioSource.PlayClipAtPoint(audioClip,position, Volume * volumeMultiplier);
    }


    public void PlayFootstepsSound(Vector3 position,float volumeMultiplier = 1f)
    {
        PlaySound(audioClipsSO.footstep,position, Volume * volumeMultiplier);
    }

    public void PlayCountDownSound()
    {
        PlaySound(audioClipsSO.warning, Vector3.zero);
    }
    public void PlayWarningSound(Vector3 position)
    {
        PlaySound(audioClipsSO.warning, position);
    }
    public void ChangeVolume()
    {
        Volume += 0.1f;
        if(Volume > 1f)
        {
            Volume = 0f;
        }

        PlayerPrefs.SetFloat(PlayerPrefString, Volume);
        PlayerPrefs.Save();
    }

    public float GetVolume()
    {
        return Volume;
    }
}
