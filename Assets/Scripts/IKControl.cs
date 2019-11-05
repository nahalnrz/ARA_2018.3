using UnityEngine;
using System;
using System.Collections;

[RequireComponent(typeof(Animator))]

public class IKControl : MonoBehaviour
{

    protected Animator animator;

    public bool ikActive = false;
    public bool lookAround = false;

    public Transform lookObj = null;
    //private Transform look1;
    //private Transform look2;


    void Start()
    {
        animator = GetComponent<Animator>();
        lookObj = GameObject.FindWithTag("cam").transform;
        //look1 = GameObject.Find("look1").transform;
        //look2 = GameObject.Find("look2").transform;
    }
    private void Update()
    {
        if (!lookObj) {
            lookObj = GameObject.FindWithTag("cam").transform;
        }
    }
    //a callback for calculating IK
    void OnAnimatorIK()
    {
        if (animator)
        {
            if (ikActive)
            {
                if (lookObj != null)
                {
                    //animator.SetLookAtWeight(1);
                    //animator.SetLookAtPosition(lookObj.position);
                    for (int i = 0; i <= 1; i++)
                    {
                        animator.SetLookAtWeight(i);
                        animator.SetLookAtPosition(lookObj.position);
                    }
                }
            }
            else
            {
                for (int i = 1; i <= 0; i--)
                {
                    animator.SetLookAtWeight(i);
                }
                //animator.SetLookAtWeight(0);
            }
            //if (lookAround)
            //{
            //    StartCoroutine(lookAroundAct());
            //}
        }
    }


    //IEnumerator IKActivate() {

    //    if (ikActive)
    //    {
    //        for (w = 0; w <= 1; w++)
    //        {
    //            animator.SetLookAtWeight(w);
    //        }
    //    }
    //    else
    //    {
    //        for (w = 1; w <= 0; w--)
    //        {
    //            animator.SetLookAtWeight(w);
    //        }
    //    }
    //    yield return new WaitForSeconds(0.1f);
    //}

    //IEnumerator lookAroundAct() {
    //    ikActive = false;
    //    for (int i = 0; i <= 1; i++) {
    //        animator.SetLookAtWeight(i);
    //        animator.SetLookAtPosition(look1.position);
    //    }
    //    //animator.SetLookAtWeight(1);
    //    //animator.SetLookAtPosition(look1.position);
    //    yield return new WaitForSeconds(3.0f);
    //    for (int i = 1; i <= 0; i--)
    //    {
    //        animator.SetLookAtWeight(i);
    //        animator.SetLookAtPosition(look2.position);
    //    }
    //    //animator.SetLookAtWeight(0);
    //    //animator.SetLookAtPosition(look2.position);
    //    yield return new WaitForSeconds(3.0f);
    //    ikActive = true;
    //}
}

