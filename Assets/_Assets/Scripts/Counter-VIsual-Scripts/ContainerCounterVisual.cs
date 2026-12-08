using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerCounterVisual : MonoBehaviour
{

    private const string OPEN_CLOSE = "OpenClose";
    private Animator animator;
    [SerializeField] private ContainerCounter containerCounter;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        containerCounter.playerObjectHold += ContainerCounter_GrabbedObj;
    }

    private void ContainerCounter_GrabbedObj(object sender,System.EventArgs e)
    {
        animator.SetTrigger(OPEN_CLOSE);

    }

}
