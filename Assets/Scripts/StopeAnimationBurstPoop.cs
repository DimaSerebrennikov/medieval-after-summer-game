using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopeAnimationBurstPoop : MonoBehaviour
{
    public void StopAnimationBurstPoop()
    {
        gameObject.GetComponent<Animator>().Play("Empty");
    }
}
