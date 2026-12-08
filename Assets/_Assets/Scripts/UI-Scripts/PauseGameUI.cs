using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseGameUI : MonoBehaviour
{
    public static PauseGameUI instance { get; private set; }
    [SerializeField] private Button ResumeButton;
    [SerializeField] private Button OptionsButton;
    [SerializeField] private Button MainMenuButton;
    private void Awake()
    {
        instance = this;
        ResumeButton.onClick.AddListener(() =>
        {
            KitchenGameManager.instance.TogglePauseGame();
        });
        MainMenuButton.onClick.AddListener(() =>
        {
            Loader.Load(Loader.Scene.GameMenuScene);
        });
        OptionsButton.onClick.AddListener(() =>
        {
            OptionsUI.instance.show();
            hide();
        });
    }
    private void Start()
    {
        KitchenGameManager.instance.OnGamePaused += KitchenGameManager_OnGamePaused;
        KitchenGameManager.instance.OnGameUnpaused += KitchenGameManager_OnGameUnpaused;
        hide();
    }

    private void KitchenGameManager_OnGameUnpaused(object sender, System.EventArgs e)
    {
        hide();
    }

    private void KitchenGameManager_OnGamePaused(object sender, System.EventArgs e)
    {
        show();
        ResumeButton.Select();
    }

    private void Update()
    {
        if(KitchenGameManager.instance.isGamePaused == true)
        {
            show();
        }
        else
        {
            hide();
        }
    }
    public void show()
    {
        gameObject.SetActive(true);
    }
    public void hide()
    {
        gameObject.SetActive(false);
    }

}
