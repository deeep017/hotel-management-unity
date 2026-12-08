using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAt : MonoBehaviour
{
    private enum Mode
    {
        LookAt,
        LookAtInverted,
        LookAtFwd,
        LookAtBwd,
    }

    [SerializeField] private Mode mode;
    private void LateUpdate()
    {
        switch(mode)
        {
            case Mode.LookAt:
                transform.LookAt(Camera.main.transform);
                break;


            case Mode.LookAtInverted:
                Vector3 dirFromCamera = transform.position -  Camera.main.transform.position;
                transform.LookAt(transform.position + dirFromCamera);
                break;


            case Mode.LookAtFwd:
                transform.forward = Camera.main.transform.forward;
                
                break;

            case Mode.LookAtBwd:
                transform.forward = - Camera.main.transform.forward;

                break;
        }
           
            

    }

}
