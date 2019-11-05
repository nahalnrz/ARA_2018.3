using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class NetworkSharedObject : NetworkBehaviour {



    private void FixedUpdate() {

        if (!GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>().isClient) {

            Transform VHObject = GameObject.FindWithTag("Stacy").GetComponent<Transform>();
            //Transform VAObject = GameObject.FindWithTag("Dog").GetComponent<Transform>();
            RpcSendVHPose(VHObject.position, VHObject.rotation);
            //RpcSendVAPose(VAObject.position, VAObject.rotation);
            return;
        }
        else {
            if (Camera.main) {
                CmdSendClientPose(Camera.main.transform.position, Camera.main.transform.rotation);
            }
        }

    }

    public void MessageToClient(String _msg) {
        RpcMessageCarrier(_msg);
    }
    public void MessagefromClient(String _msg) {
        CmdMessageCarrier(_msg);
    }

    [ClientRpc]
    public void RpcMessageCarrier(String methodName) {
        GameObject UIManager = GameObject.FindGameObjectWithTag("Manager");
        UIManager.SendMessage(methodName);
    }
    [Command]
    public void CmdMessageCarrier(String methodName) {
        GameObject UIManager = GameObject.FindGameObjectWithTag("Manager");
        UIManager.SendMessage(methodName);
    }

    [ClientRpc]
    public void RpcSendVHPose(Vector3 pos, Quaternion rot) {
        GameObject.FindWithTag("Stacy").transform.position = pos;
        GameObject.FindWithTag("Stacy").transform.rotation = rot;
    }
    //[ClientRpc]
    //public void RpcSendVAPose(Vector3 pos, Quaternion rot)
    //{
    //    GameObject.FindWithTag("Dog").transform.position = pos;
    //    GameObject.FindWithTag("Dog").transform.rotation = rot;
    //}

    [Command]
    public void CmdSendClientPose(Vector3 pos, Quaternion rot)
    {
        GameObject.Find("UsersHead").transform.position = pos;
        GameObject.Find("UsersHead").transform.rotation = rot;
    }
    [ClientRpc]
    public void RpcSendMeshStateVA(bool state) {
        GameObject.FindWithTag("Manager").GetComponent<ExperimentController>().VAMesh = state;
    }
    [ClientRpc]
    public void RpcSendMeshStateVH(bool state) {
        GameObject.FindWithTag("Manager").GetComponent<ExperimentController>().VHMesh = state;
    }
    [ClientRpc]
    public void RpcChangePosAnchor(Vector3 vect)
    {
        Transform anchorTransform = GameObject.Find("anchorObj").transform;
        anchorTransform.Translate(vect);

    }
    [ClientRpc]
    public void RpcChangeRotAnchor(Vector3 vect)
    {
        Transform anchorTransform = GameObject.Find("anchorObj").transform;
        anchorTransform.Rotate(vect);
    }
    [ClientRpc]
    public void RpcAddAnchor()
    {
        GameObject anchorObj = GameObject.Find("anchorObj");
        if (anchorObj.GetComponent<PersistoMaticReplicate>().Placing)
        {
            anchorObj.GetComponent<PersistoMaticReplicate>().TogglePlacing();

        }
    }

    [ClientRpc]
    public void RpcRemoveAnchor()
    {
        GameObject anchorObj = GameObject.Find("anchorObj");
        if (!anchorObj.GetComponent<PersistoMaticReplicate>().Placing)
        {
            anchorObj.GetComponent<PersistoMaticReplicate>().TogglePlacing();

        }
    }
}



