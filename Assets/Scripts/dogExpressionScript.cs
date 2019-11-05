using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dogExpressionScript: MonoBehaviour {

    private SkinnedMeshRenderer smr;
    private Animator anim;
    private NetworkManager_Custom nmc;

    //private GameObject networkObj;
    //private GameObject Head;
    private GameObject lookDownTarget;
    public GameObject lookAtTarget;


    public float blendLim;
    private float happyInit = 40;
    //private float speed;
    //private float headLim;
    private float openLim;
    private float closeLim;
    private float timerOpen;
    private float timerClose;

    private bool isOpen = true;

    private bool toScratch;
    private bool toWink;
    private bool toSmile;
    private bool behaviorChoice;
    //private bool positive;
    //private bool neutral;
    //private bool negative;
    private bool isChange;

    public bool active = false;
    public bool active1 = false;
    public bool active2 = false;


    private int rand;
    private int[] state = { 0, 0, 0, 0 };
    private int[] prevRand = { -1, -1, -1, -1 };
    private bool randBool;

    void Start () {
        smr = GetComponentInChildren<SkinnedMeshRenderer>();
        anim = GetComponentInChildren<Animator>();
        //Head = GameObject.FindWithTag("Head");
        //networkObj = GameObject.FindWithTag("Player");
        lookAtTarget = GameObject.FindWithTag("cam");
    }
    public void resetArrays()
    {
        getNormal();
        for (int i = 0; i < 4; i++)
        {
            state[i] = 0;
            prevRand[i] = -1;
        }
    }
    void Update () {
        if (!lookAtTarget) {
            lookAtTarget = GameObject.FindWithTag("cam");
        }
        if (Input.GetKey(KeyCode.L))
        {
            StartCoroutine(Scratch());
        }

        if (!isChange) {
            smr.SetBlendShapeWeight(1,happyInit);
        }

        // Blinking bit
        if (isOpen)
        {
            timerOpen += Time.deltaTime;
            if (timerOpen>openLim) {
                smr.SetBlendShapeWeight(6, 100);
                timerClose = 0;
                openLim = Random.Range(4,5);
                isOpen = false;
            }
        }
        else
        {
            timerClose += Time.deltaTime;
            if (timerClose>closeLim) {
                smr.SetBlendShapeWeight(6, 0);
                timerOpen = 0;
                closeLim = Random.Range(0.05f,0.08f);
                isOpen = true;
            }
        }
        //***************************************

        //if (behaviorChoice) {
        //    if (positive)
        //    {
        //        smr.SetBlendShapeWeight(1, happyInit);
        //        StartCoroutine(positiveCycle());
        //        behaviorChoice = false;
        //    }
        //    else if (neutral)
        //    {
        //        //StartCoroutine();
        //        behaviorChoice = false;
        //    }
        //    else if (negative) {
        //        //StartCoroutine();
        //        behaviorChoice = false;
        //    }
        //}
    }
    public int getRand()
    {
        do
        {
            rand = Random.Range(0, 4);
            if (prevRand[rand] == rand)
            {
                if (state[0] == 1 && state[1] == 1 && state[2] == 1 && state[3] == 1)
                {
                    for (int i = 0; i < state.Length; i++)
                    {
                        state[i] = 0;
                        prevRand[i] = -1;
                    }
                    prevRand[rand] = rand;
                    randBool = false;
                }
                else
                {
                    state[rand] = 1;
                    randBool = true;
                }
            }
            else
            {
                prevRand[rand] = rand;
                state[rand] = 1;
                randBool = false;
            }
        } while (randBool);
        return rand;
    }


    public IEnumerator behavior()
    {
        while (active)
        {
            yield return new WaitForSeconds(6f);
            if (active1)
            {
                rand = getRand();
                active2 = true;
                active1 = false;
            }
            yield return new WaitForSeconds(6f);
            if (active2)
            {
                setBehavior(rand);
                yield return new WaitForSeconds(6f);
                active1 = true;
                active2 = false;
            }
        }
    }
    public void setBehavior(int num)
    {
        if (rand == 0)
        {
            StartCoroutine(happyEvent());
        }
        else if (rand == 1)
        {
            StartCoroutine(winking());
        }
        else if (rand == 2)
        {
            StartCoroutine(Scratch());
        }
        else if (rand == 3)
        {
            StartCoroutine(toLay());
        }
    }


    public void getNormal() {

        //Head.GetComponent<lookAtScript>().lookAtTarget = lookAtTarget;
        //Head.GetComponent<lookAtScript>().enabled = true;
        smr.SetBlendShapeWeight(0, 0);
        smr.SetBlendShapeWeight(1, happyInit);
        smr.SetBlendShapeWeight(2, 0);
        smr.SetBlendShapeWeight(3, 0);
        smr.SetBlendShapeWeight(4, 0);
        smr.SetBlendShapeWeight(5, 0);
        smr.SetBlendShapeWeight(6, 0);
        anim.SetBool("sit", false);
    }
    IEnumerator getHappy() {
        isChange = true;
        for (int i = (int)happyInit; i<= blendLim; i++) {
            smr.SetBlendShapeWeight(1,i);
            yield return null;
        }
    }
    IEnumerator getUnhappy() {
        for (int i = (int)blendLim; i>= happyInit; i--) {
            smr.SetBlendShapeWeight(1, i);
            yield return null;
        }
    }
    IEnumerator happyEvent()
    {
        StartCoroutine(getHappy());
        yield return new WaitForSeconds(5.0f);
        StartCoroutine(getUnhappy());
        yield return new WaitForSeconds(1.0f);
        isChange = false;
    }
    IEnumerator winking()
    {
        for (int i = 0; i <= blendLim; i++)
        {
            smr.SetBlendShapeWeight(4, i);
        }
        yield return new WaitForSeconds(0.2f);
        for (int i = (int)blendLim; i >= 0; i--)
        {
            smr.SetBlendShapeWeight(4, i);
        }
    }
    IEnumerator Scratch() {
        anim.SetBool("sit", true);
        yield return new WaitForSeconds(3.0f);
        anim.SetTrigger("toScratch");
        yield return new WaitForSeconds(2.0f);
        anim.SetBool("sit", false);
    }

    IEnumerator toLay() {
        anim.SetBool("lay", true);
        yield return new WaitForSeconds(5.0f);
        anim.SetBool("lay", false);

    }

    //IEnumerator positiveCycle()
    //{
    //    while (positive)
    //    {
    //        StartCoroutine(Scratch());
    //        yield return new WaitForSeconds(10.0f);
    //    }
    //}
    /******************* Behaviors below are not used in the current research*/
    IEnumerator getSad()
    {

        for (int i = 0; i <= blendLim; i++)
        {
            smr.SetBlendShapeWeight(2, i);
            yield return null;
        }
    }
    public void sad()
    {
        StartCoroutine(getSad());
        //StartCoroutine(lookDown());
    }

    IEnumerator getAngry()
    {

        for (int i = 0; i <= blendLim; i++)
        {
            smr.SetBlendShapeWeight(0, i);
            yield return null;
        }
    }

    IEnumerator getCurious()
    {

        for (int i = 0; i <= blendLim; i++)
        {
            smr.SetBlendShapeWeight(3, i);
            yield return null;
        }
    }

    IEnumerator getSuspicious()
    {

        for (int i = 0; i <= blendLim; i++)
        {
            smr.SetBlendShapeWeight(5, i);
            yield return null;
        }
    }
    IEnumerator getSleepy()
    {

        for (int i = 0; i <= blendLim; i++)
        {
            smr.SetBlendShapeWeight(6, i);
            yield return null;
        }
    }
    //IEnumerator lookDown() {
    //    for (int i = 0; i < headLim; i++) {
    //        Head.GetComponent<lookAtScript>().enabled = false;
    //        Vector3 newDir = Vector3.RotateTowards(Head.transform.forward, lookDownTarget.transform.position, speed * Time.deltaTime*i, 0.0f);
    //        Head.transform.rotation = Quaternion.LookRotation(newDir);
    //        yield return null;
    //    }

    //}


    //IEnumerator positiveCycle() {
    //    while (positive) {
    //        StartCoroutine(happyEvent());
    //        yield return new WaitForSeconds(7.0f);
    //        anim.SetBool("sit", true);
    //        yield return new WaitForSeconds(1.0f);
    //        anim.SetTrigger("toScratch");
    //        yield return new WaitForSeconds(3.0f);
    //        StartCoroutine(winking());
    //    }
    //}

}
