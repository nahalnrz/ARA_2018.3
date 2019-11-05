using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class panelBehavior : MonoBehaviour {

    private SkinnedMeshRenderer smr;
    private Animator anim;


    public GameObject body;
    public bool active = false;
    public bool active1 = false;
    public bool active2 = false;
    private bool serious;

    private int rand;
    private int[] state = { 0, 0, 0, 0 };
    private int[] prevRand = { -1, -1, -1, -1 };
    private bool randBool;
    void Start () {
        smr = body.GetComponent<SkinnedMeshRenderer>();
        anim = GetComponent<Animator>();
	}
	
	
	void Update () {

        if (Input.GetKey(KeyCode.RightControl))
        {
            StartCoroutine(behavior());
        }
        if (Input.GetKey(KeyCode.RightAlt)) {
            getRand();
        }
        //if (state[0] == 1 && state[1] == 1 && state[2] == 1 && state[3] == 1) {
        //    for (int i = 0; i<=state.Length; i++) {
        //        state[i] = 0;
        //        prevRand[i] = -1;
        //    }
        //}
    }

    public int getRand() {
        do {
            rand = Random.Range(0, 4);
            if (prevRand[rand] == rand)
            {
                if (state[0] == 1 && state[1] == 1 && state[2] == 1 && state[3] == 1)
                {
                    for (int i = 0; i <= state.Length; i++)
                    {
                        state[i] = 0;
                        prevRand[i] = -1;
                    }
                    prevRand[rand] = rand;
                    randBool = false;
                }
                else {
                    state[rand] = 1;
                    randBool = true;
                }
            }
            else {
                prevRand[rand] = rand;
                state[rand] = 1;
                randBool = false;
            }
        } while (randBool);
        return rand;
     }
       
    IEnumerator behavior()
    {
        while (active) {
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
    public void setBehavior(int num) {
        if (rand == 0)
        {
            StartCoroutine(getBored());
        }
        else if (rand == 1)
        {
            StartCoroutine(getFidgty());
        }
        else if (rand == 2)
        {
            StartCoroutine(type());
        }
        else if (rand == 3)
        {
            StartCoroutine(getSerious());
        }
    }

    // state[0]
    IEnumerator getBored() {
        if (serious) {
            StartCoroutine(getUnserious());
        }
        state[0] = 1;
        anim.SetBool("bored", true);
        yield return new WaitForSeconds(4.0f);
        anim.SetBool("bored", false);
    }
    // state[1]
    IEnumerator getFidgty() {
        if (serious)
        {
            StartCoroutine(getUnserious());
        }
        state[1] = 1;
        anim.SetBool("fidg", true);
        yield return new WaitForSeconds(4.0f);
        anim.SetBool("fidg", false);
    }
    // state[2]
    IEnumerator type() {
        if (serious)
        {
            StartCoroutine(getUnserious());
        }
        state[2] = 1;
        anim.SetBool("type", true);
        yield return new WaitForSeconds(4.0f);
        anim.SetBool("type", false);
    }
    // state[3]
    IEnumerator getSerious() {
        for (int i = 0; i <=100; i++) {
            serious = true;
            state[3] = 1;
            smr.SetBlendShapeWeight(2,i *2);
            smr.SetBlendShapeWeight(3,i *2);
            smr.SetBlendShapeWeight(13, i/2);
            smr.SetBlendShapeWeight(14, i/2);
            yield return null;
        }
    }

    IEnumerator getUnserious() {
        for (int i = 100; i >= 0; i--)
        {
            smr.SetBlendShapeWeight(2, i * 2);
            smr.SetBlendShapeWeight(3, i * 2);
            smr.SetBlendShapeWeight(13, i / 2);
            smr.SetBlendShapeWeight(14, i / 2);
            yield return null;
        }
        serious = false;
    }
}
