using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lookAtScript : MonoBehaviour {

    public GameObject lookAtTarget;

	void Start () {
        lookAtTarget = GameObject.FindWithTag("cam");
	}
	

	void Update () {
        if (!lookAtTarget) {
            lookAtTarget = GameObject.FindWithTag("cam");
        }
        transform.LookAt(lookAtTarget.transform.position);
	}
}
