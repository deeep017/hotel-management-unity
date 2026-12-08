using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{

    public static MusicManager instance { get; private set; }

    [SerializeField] private AudioSource audioSource;
    private const string PlayerPrefString = "MusicVolume";


    public float Volume = 0.3f;

    private void Awake()
    {
        instance = this;
        audioSource = GetComponent < AudioSource >(); 

        Volume = PlayerPrefs.GetFloat(PlayerPrefString, 0.3f);
        audioSource.volume = Volume;
    }

    public void ChangeVolume()
    {
        Volume += 0.1f;
        if (Volume > 1f)
        {
            Volume = 0f;
        }
        audioSource.volume = Volume;
        PlayerPrefs.SetFloat(PlayerPrefString, Volume);
        PlayerPrefs.Save();
    }

    public float GetVolume()
    {
        return Volume;
    }
}
