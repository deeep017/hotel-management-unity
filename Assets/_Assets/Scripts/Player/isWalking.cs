using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class isWalking : MonoBehaviour
{

    public PlayerMovement playerMove;
    private const string IS_WALKING = "IsWalking";
    [SerializeField]private Animator animator;
    private Rigidbody2D rb;

    private void Awake()
    {
        playerMove = GetComponent<PlayerMovement>();
       
        rb = GetComponent<Rigidbody2D>();   
    }
    private void Update()
    {
        animator.SetBool(IS_WALKING , playerMove.IsWalking());

     
    }
    
}
