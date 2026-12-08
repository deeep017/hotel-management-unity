using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuttingCounterVisual : MonoBehaviour
{

    private const string CUT = "Cut";
    [SerializeField]private Animator anim;
    [SerializeField] private CuttingCounter cuttingCounter;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        cuttingCounter.cut += CuttingCounter_CutObj;
    }

    private void CuttingCounter_CutObj(object sender,System.EventArgs e)
    {
        anim.SetTrigger(CUT);

    }

}
