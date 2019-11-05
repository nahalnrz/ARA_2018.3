using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tongueScript : MonoBehaviour {

    private Vector3 startPoint;
    public Vector3 endPoint;

    private Transform initTransform;

    public float t;


	void Start () {
        initTransform = this.gameObject.transform;
        startPoint = initTransform.position;
	}
	
	
	void Update () {

        transform.position = Vector3.Lerp(startPoint, endPoint,t);
	}
}
