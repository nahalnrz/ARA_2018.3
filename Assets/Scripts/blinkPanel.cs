using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class blinkPanel : MonoBehaviour
{


    private SkinnedMeshRenderer smr;

    private float closeLim;
    private float openLim;
    private float timerOpen;
    private float timerClose;

    private bool isOpen = true;

    void Start()
    {
        smr = GetComponent<SkinnedMeshRenderer>();
    }


    void Update()
    {

        if (isOpen)
        {
            timerOpen += Time.deltaTime;

            if (timerOpen > openLim)
            {
                smr.SetBlendShapeWeight(0, 100);
                smr.SetBlendShapeWeight(1, 100);
                timerClose = 0;
                openLim = Random.Range(5, 10);
                isOpen = false;
            }
        }
        else
        {
            timerClose += Time.deltaTime;
            if (timerClose > closeLim)
            {
                smr.SetBlendShapeWeight(0, 0);
                smr.SetBlendShapeWeight(1, 0);
                timerOpen = 0;
                closeLim = Random.Range(0.05f, 0.08f);
                isOpen = true;
            }
        }

    }
}
