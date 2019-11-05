using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VHExpression : MonoBehaviour {

    private SkinnedMeshRenderer smr;
    private IKControl ik;
    private Animator anim;

    public bool isChange;

    public bool active = false;
    public bool active1 = false;
    public bool active2 = false;

    private int rand;
    private int[] state = { 0, 0, 0, 0 };
    private int[] prevRand = { -1, -1, -1, -1 };
    private bool randBool;

    void Start() {
        smr = GameObject.FindWithTag("Stacy").GetComponentInChildren<SkinnedMeshRenderer>();
        ik = GetComponent<IKControl>();
        anim = GetComponent<Animator>();

    }

    void Update() {
        //Set the default expression to be happy
        if (!isChange) {
            smr.SetBlendShapeWeight(2, 30);
            smr.SetBlendShapeWeight(13, 30);
        }
        if (Input.GetKey(KeyCode.RightControl))
        {
            StartCoroutine(behavior());
        }
    }
    public void getNormal(){
        smr.SetBlendShapeWeight(2, 30);
        smr.SetBlendShapeWeight(13, 30);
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
    public IEnumerator behavior() {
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
            StartCoroutine(nodSev());
        }
        else if (rand == 1)
        {
            StartCoroutine(nodSev2());
        }
        else if (rand == 2)
        {
            StartCoroutine(ackn());
        }
        else if (rand == 3)
        {
            StartCoroutine(smileEvent());
        }
    }

    public void resetArrays() {
        getNormal();
        for (int i = 0; i<4; i++) {
            state[i] = 0;
            prevRand[i] = -1;
        }
}
    //state[0]
    IEnumerator nodSev()
    {
        ik.ikActive = false;
        anim.SetTrigger("nodSev");
        yield return new WaitForSeconds(1.0f);
        ik.ikActive = true;
    }
    //state[1]
    IEnumerator nodSev2()
    {
        anim.SetTrigger("nodSev");
        yield return new WaitForSeconds(1.0f);
    }
    //state[2]
    IEnumerator ackn() {
        ik.ikActive = false;
        anim.SetTrigger("ackn");
        yield return new WaitForSeconds(1.0f);
        ik.ikActive = true;
    }
    //state[3]
    IEnumerator smileEvent()
    {
        StartCoroutine(toSmile());
        yield return new WaitForSeconds(5.0f);
        StartCoroutine(toDefault());
        yield return new WaitForSeconds(1.0f);
        isChange = false;
    }
    IEnumerator toSmile() {
        isChange = true;
        for (int i = 30; i <= 60; i++) {
            smr.SetBlendShapeWeight(2,i);
            smr.SetBlendShapeWeight(13,i);
            yield return null;
        }
    }
    IEnumerator toDefault()
    {
        for (int i = 60; i >= 30; i--)
        {
            smr.SetBlendShapeWeight(2, i);
            smr.SetBlendShapeWeight(13, i);
            yield return null;
        }
    }
    IEnumerator bye()
    {
        anim.SetTrigger("bye");
        yield return null;
    }
    IEnumerator nodOnce()
    {
        ik.ikActive = false;
        anim.SetTrigger("nodOne");
        yield return new WaitForSeconds(0.6f);
        ik.ikActive = true;
    }
    //IEnumerator lookDown() {
    //    ik.ikActive = false;
    //    anim.SetTrigger("lookDown");
    //    yield return new WaitForSeconds(1.5f);
    //    ik.ikActive = true;
    //}

}
