using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class KeyRebindingUI : MonoBehaviour
{
    public static KeyRebindingUI instance { get; private set; }


    [SerializeField] private Button MoveUpKey;
    [SerializeField] private Button MoveDownKey;
    [SerializeField] private Button MoveLeftKey;
    [SerializeField] private Button MoveRightKey;
    [SerializeField] private Button InteractKey;
    [SerializeField] private Button InteractCutKey;
    [SerializeField] private Button PauseKey;
    [SerializeField] private Button BackButton;

    [SerializeField] private TextMeshProUGUI MoveUpKeyText;
    [SerializeField] private TextMeshProUGUI MoveDownKeyText;
    [SerializeField] private TextMeshProUGUI MoveLeftKeyText;
    [SerializeField] private TextMeshProUGUI MoveRightKeyText;
    [SerializeField] private TextMeshProUGUI InteractKeyText;
    [SerializeField] private TextMeshProUGUI InteractCutKeyText;
    [SerializeField] private TextMeshProUGUI PauseKeyText;

    [SerializeField] private Transform PressKeyWindow;


    private void Awake()
    {
        instance = this;
        MoveUpKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_UP);

        });
        MoveDownKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_DOWN);
        });
        MoveLeftKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_LEFT);
        });
        MoveRightKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Move_RIGHT);

        });
        InteractKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Interact);
        });
        InteractCutKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.InteractCut);
        });
        PauseKey.onClick.AddListener(() =>
        {
            RebindBinding(GameInput.Binding.Pause);
        });
        BackButton.onClick.AddListener(() =>
        {
            hide();
            OptionsUI.instance.show();
        });

    }

    private void UpdateVisual()
    {
        MoveUpKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_UP);
        MoveDownKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_DOWN);
        MoveLeftKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_LEFT);
        MoveRightKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.Move_RIGHT);
        InteractKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.Interact);
        InteractCutKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.InteractCut);
        PauseKeyText.text = GameInput.instance.GetBindingText(GameInput.Binding.Pause);

    }
    

    public void show()
    {
        this.gameObject.SetActive(true);
    }
    public void hide()
    {
        this.gameObject.SetActive(false);
    }

    private void Start()
    {
        KitchenGameManager.instance.OnGameUnpaused += KitchenGameManager_OnGameUnpaused;
        hide();
        HidePressKeyWindow();
    }

    private void KitchenGameManager_OnGameUnpaused(object sender, System.EventArgs e)
    {
        hide();
    }


    public void ShowPressKeyWindow()
    {
        PressKeyWindow.gameObject.SetActive(true);
    }

    public void HidePressKeyWindow()
    {
        PressKeyWindow.gameObject.SetActive(false);
    }

    private void RebindBinding(GameInput.Binding binding)
    {
        ShowPressKeyWindow();
        GameInput.instance.Rebinding(binding,()=>
        {
            HidePressKeyWindow();
            UpdateVisual();
        });
    }

}
