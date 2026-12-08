using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour, IKitchenObjectsParent
{

    public static PlayerMovement Instance {  get; private set; }


    public event EventHandler OnPickSomething;
    public event EventHandler<OnSelectedCounterChangedEventArgs> OnSelectedCounterChanged;
    public class OnSelectedCounterChangedEventArgs : EventArgs
    {
        public BaseCounter selectedCounter;
    }

    [SerializeField]private float moveSpeed = 5f;
    [SerializeField] float rotationalSpeed = 5f;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask CounterlayerMask;

    [SerializeField] private Transform holdObjectPoint;
    private KitchenObjects kitchenObjects;


    private bool isWalking;
    float playerRadius = 0.7f;
    float heightOffset = 2f;
    private float slowDownOffset = 0.6f;
    private Vector3 lastInteractableDir;

    private BaseCounter selectedCounter;
    private void Awake()
    {
        if(Instance != null)
        {
            Debug.LogError("there is more than 1 player instace");      // for only 1 player 
        }
        Instance = this;    
    }
    private void Start()
    {
        gameInput.OnInteractActions += GameInput_OnInteractActions;
        gameInput.CuttingInteractions += GameInput_CuttingInteractions;
    }

    private void GameInput_CuttingInteractions(object sender, EventArgs e)
    {
        if (!KitchenGameManager.instance.IsGamePlaying())
        {
            return;
        }

        if (selectedCounter != null)
        {
            selectedCounter.InteractWithCutting(this);
        }
    }

    private void GameInput_OnInteractActions(object sender, System.EventArgs e)
    {
        if(KitchenGameManager.instance.IsGamePlaying())
        {
            if (selectedCounter != null)
            {
                selectedCounter.InteractWith(this);
            }
        }
        
    }

    void Update()
    {
        HandleMovement();
        HandleInteractions();
    }

    public bool IsWalking()
    {
        return isWalking;
    }

    private void HandleMovement()
    {
        Vector2 inputVec = gameInput.GetMovementVector_Normalised();

        Vector3 moveDir = new Vector3(inputVec.x, 0, inputVec.y);
        float moveDistance = moveSpeed * Time.deltaTime;

        bool canMove =   !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * heightOffset, playerRadius, moveDir, moveDistance);

        if (!canMove)
        {
            //move only in x dir
            Vector3 xdirOnly = new Vector3(moveDir.x, 0, 0);
            canMove = moveDir.x != 0 && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * heightOffset, playerRadius, xdirOnly, moveDistance);
            if (canMove)
            {   //can only move in x
                moveDir = xdirOnly;
            }
            else
            {
                //can only move in z
                Vector3 zDirOnly = new Vector3(0, 0, moveDir.z);
                canMove = moveDir.z != 0 && !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * heightOffset, playerRadius, zDirOnly, moveDistance);
                if (canMove)
                {
                    moveDir = zDirOnly;
                }
            }


        }

        if (canMove)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                transform.position += moveDir * moveDistance * slowDownOffset;
            }
            else
            {
                transform.position += moveDir * moveDistance;
            }

        }


        if (moveDir != Vector3.zero)
        {
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }

        //transform.forward = Vector3.Lerp(transform.forward, moveDir, rotationalSpeed * Time.deltaTime);
        transform.forward = Vector3.Slerp(transform.forward, moveDir, rotationalSpeed * Time.deltaTime);   //slerp for rotation  //lerp for normal position
    }


    private void HandleInteractions()
    {
        Vector2 inputVec = gameInput.GetMovementVector_Normalised();
        Vector3 moveDir = new Vector3(inputVec.x, 0.5f, inputVec.y);  
        
        if(moveDir != new Vector3(0,0.5f,0))
        {
             lastInteractableDir = moveDir;
        }
        float interactibleDis = 1.4f;
        Vector3 updateVecPos = new Vector3(transform.position.x, transform.position.y + 0.5f , transform.position.z);
        Debug.DrawRay(updateVecPos, lastInteractableDir * interactibleDis, Color.black);

        if (Physics.Raycast(transform.position, lastInteractableDir, out RaycastHit raycastHit,interactibleDis, CounterlayerMask))
        {
            if (raycastHit.transform.TryGetComponent(out BaseCounter baseCounter))
            {
                if (baseCounter != selectedCounter)
                {
                    SetSelectedCounter(baseCounter);
                }
                
            }
            else
            {
                SetSelectedCounter(null);
            }
            
        }
        else
        {
            SetSelectedCounter(null);
        }


    }


    private void SetSelectedCounter(BaseCounter selectedCounter)
    {
        this.selectedCounter = selectedCounter;

        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangedEventArgs
        {
            selectedCounter = selectedCounter,
        });

    }

    public Transform GetKitchenObjectFollowTransform()
    {
        return holdObjectPoint;
    }

    public void SetKitchenObject(KitchenObjects kitchenObjects)
    {
        this.kitchenObjects = kitchenObjects;
        if(kitchenObjects != null)
        {
            OnPickSomething?.Invoke(this,EventArgs.Empty);
        }
    }

    public KitchenObjects GetKitchenObjects()
    {
        return kitchenObjects;
    }

    public void ClearKitchenObjects()
    {
        kitchenObjects = null;
    }

    public bool HasKitchenObjects()
    {
        return kitchenObjects != null;
    }



}
