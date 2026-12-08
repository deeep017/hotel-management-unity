using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class OptionsUI : MonoBehaviour
{
    public static OptionsUI instance { get; private set; }

    [SerializeField] private Button SoundEffectsButton;
    [SerializeField] private Button MusicButton;
    [SerializeField] private Button CloseButton;
    [SerializeField] private Button KeyRebindingButton;
    [SerializeField] private Text SoundEffectText;
    [SerializeField] private Text MusicText;

    private void Awake()
    {
        instance = this;
        SoundEffectsButton.onClick.AddListener(() =>
        {
            SoundManager.instance.ChangeVolume();
            UpdateVisual();
        });
        MusicButton.onClick.AddListener(() =>
        {
            MusicManager.instance.ChangeVolume();
            UpdateVisual();
        });
        CloseButton.onClick.AddListener(() =>
        {
            hide();
            PauseGameUI.instance.show();
        });
        KeyRebindingButton.onClick.AddListener(() =>
        {
            hide();
            KeyRebindingUI.instance.show();
        });
    }


    public void UpdateVisual()
    {
        SoundEffectText.text = "Sound Effects : " + Mathf.Round(SoundManager.instance.GetVolume() * 10f) ;
        MusicText.text = "Music :" + Mathf.Round(MusicManager.instance.GetVolume() * 10f);
    }

    public void show()
    {
        this.gameObject.SetActive(true);
    }
    public void hide()
    {
        this .gameObject.SetActive(false);
    }

    private void Start()
    {
        UpdateVisual();
        KitchenGameManager.instance.OnGameUnpaused += KitchenGameManager_OnGameUnpaused;
        hide();
    }

    private void KitchenGameManager_OnGameUnpaused(object sender, System.EventArgs e)
    {
        hide();
    }

}
