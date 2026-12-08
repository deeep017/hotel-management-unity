using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{
    private const string PlayerPrefsStringBinding = "InputBindings";
    public static GameInput instance { get; private set; }

    public enum Binding
    {
        Move_UP,
        Move_DOWN,
        Move_LEFT,
        Move_RIGHT,
        Interact,
        InteractCut,
        Pause
    }

    private PlayerInputActions playerInputActions;

    public event EventHandler OnInteractActions;
    public event EventHandler CuttingInteractions;
    public event EventHandler OnPauseAction;
    private void Awake()
    {
        instance = this;

        playerInputActions = new PlayerInputActions();
        playerInputActions.player.Enable();

        if (PlayerPrefs.HasKey(PlayerPrefsStringBinding))
        {
            playerInputActions.LoadBindingOverridesFromJson(PlayerPrefs.GetString(PlayerPrefsStringBinding));
        }

        playerInputActions.player.Interact.performed += Interact_performed;
        playerInputActions.player.Cutting.performed += Cutting_performed;
        playerInputActions.player.Pause.performed += Pause_performed;

        

    }


    private void OnDestroy()
    {
        playerInputActions.player.Interact.performed += Interact_performed;
        playerInputActions.player.Cutting.performed += Cutting_performed;
        playerInputActions.player.Pause.performed += Pause_performed;

        playerInputActions.Dispose();
    }
    private void Pause_performed(InputAction.CallbackContext obj)
    {
        OnPauseAction?.Invoke(this,EventArgs.Empty);
    }

    private void Cutting_performed(InputAction.CallbackContext context)
    {
        if (CuttingInteractions != null)
        {
            CuttingInteractions(this, EventArgs.Empty);

        }
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        if(OnInteractActions != null)
        {
            OnInteractActions(this, EventArgs.Empty);

        }
    }

    public Vector2 GetMovementVector_Normalised()
    {
        Vector2 inputVector = playerInputActions.player.Move.ReadValue<Vector2>();


        inputVector = inputVector.normalized;
        return inputVector;
    }

    public string GetBindingText(Binding binding)
    {
        switch (binding)
        {
            default:

            case Binding.Interact:
                return playerInputActions.player.Interact.bindings[0].ToDisplayString();

            case Binding.InteractCut:
                return playerInputActions.player.Cutting.bindings[0].ToDisplayString();

            case Binding.Pause:
                return playerInputActions.player.Pause.bindings[0].ToDisplayString();
            
            case Binding.Move_UP:
                return playerInputActions.player.Move.bindings[1].ToDisplayString();

            case Binding.Move_DOWN:
                return playerInputActions.player.Move.bindings[2].ToDisplayString();

            case Binding.Move_LEFT:
                return playerInputActions.player.Move.bindings[3].ToDisplayString();

            case Binding.Move_RIGHT:
                return playerInputActions.player.Move.bindings[4].ToDisplayString();
        }
    }

    public void Rebinding(Binding binding,Action onActionRebound)
    {
        playerInputActions.player.Disable();

        InputAction inputAction;
        int bindingIndex;
        switch(binding)
        {
            default:
            case Binding.Move_UP:
                inputAction = playerInputActions.player.Move;
                bindingIndex = 1;
                break;

            case Binding.Move_DOWN:
                inputAction = playerInputActions.player.Move;
                bindingIndex = 2;
                break;

            case Binding.Move_LEFT:
                inputAction = playerInputActions.player.Move;
                bindingIndex = 3;
                break;

            case Binding.Move_RIGHT:
                inputAction = playerInputActions.player.Move;
                bindingIndex = 4;
                break;

            case Binding.Interact:
                inputAction = playerInputActions.player.Interact;
                bindingIndex = 0;
                break;

            case Binding.InteractCut:
                inputAction = playerInputActions.player.Cutting;
                bindingIndex = 0;
                break;

            case Binding.Pause:
                inputAction = playerInputActions.player.Pause;
                bindingIndex = 0;
                break;


        }



        inputAction.PerformInteractiveRebinding(bindingIndex).OnComplete(callback =>
        {
            callback.Dispose();
            playerInputActions.player.Enable();
            onActionRebound();
            PlayerPrefs.SetString(PlayerPrefsStringBinding, playerInputActions.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        })
        .Start();
    }
}
