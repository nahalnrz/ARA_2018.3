using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ExperimentController : MonoBehaviour {

    //Networking inits
    private GameObject netObject;
    private NetworkManager_Custom nmc;
    private bool isclient;

    public Text netAddress;
    public Text netStatus;
    private Text output;

    public GameObject VH;
    public GameObject VA;

    private dogExpressionScript VAScript;
    private VHExpression VHScript;

    public bool VHMesh = true;
    public bool VAMesh = true;

    private Vector3 posVector;
    private Vector3 rotVector;
    public InputField posText;
    public InputField rotText;
    public GameObject anchorObj;
    private GameObject SF;

    private AudioSource aud;

    public float timer;
    private float timeLim=180;
    public int inputPos;
    public bool metronomeBool;
    public Text timerValue;


    void Start() {

        nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
        isclient = nmc.isClient;
        if (!isclient) {
            netAddress.text = nmc.clientAddress;
            netStatus.text = nmc.str_networkstate;
        }
        netObject = GameObject.FindWithTag("Player");
        VAScript = VA.GetComponent<dogExpressionScript>();
        VHScript = VH.GetComponent<VHExpression>();
        SF = GameObject.FindWithTag("Stacy");
        aud = GameObject.FindWithTag("cam").GetComponent<AudioSource>();
    }


    void Update() {
        if (!nmc) {
            nmc = GameObject.Find("NetworkManager").GetComponent<NetworkManager_Custom>();
            isclient = nmc.isClient;
            if (!isclient) {
                netAddress.text = nmc.clientAddress;
                netStatus.text = nmc.str_networkstate;
            }
        }
        if (!netObject) {
            netObject = GameObject.FindWithTag("Player");
        }
        if (!isclient)
        {
            netAddress.text = nmc.clientAddress;
            netStatus.text = nmc.str_networkstate;
        }
        if (!SF) {
            SF = GameObject.FindWithTag("Stacy");
        }
        if (!aud) {
            aud = GameObject.FindWithTag("cam").GetComponent<AudioSource>();
        }
        //////
        ///Setting Up the Canvas controls
        ///
        if (!isclient) {
            if (!GameObject.Find("VHToggle").GetComponent<Toggle>().isOn)
            {
                VHMesh = false;
                deactivateMesh();
                netObject.GetComponent<NetworkSharedObject>().RpcSendMeshStateVH(VHMesh);
                netObject.SendMessage("MessageToClient", "deactivateMesh");
            }
            else if (GameObject.Find("VHToggle").GetComponent<Toggle>().isOn && !VHMesh)
            {
                VHMesh = true;
                activateMesh();
                netObject.GetComponent<NetworkSharedObject>().RpcSendMeshStateVH(VHMesh);
                netObject.SendMessage("MessageToClient", "activateMesh");
            }

            if (!GameObject.Find("VAToggle").GetComponent<Toggle>().isOn)
            {
                VAMesh = false;
                deactivateMesh();
                netObject.GetComponent<NetworkSharedObject>().RpcSendMeshStateVA(VAMesh);
                netObject.SendMessage("MessageToClient", "deactivateMesh");
            }
            else if (GameObject.Find("VAToggle").GetComponent<Toggle>().isOn && !VAMesh)
            {
                VAMesh = true;
                activateMesh();
                netObject.GetComponent<NetworkSharedObject>().RpcSendMeshStateVA(VAMesh);
                netObject.SendMessage("MessageToClient", "activateMesh");
            }
        }
        if (metronomeBool) {
            timer += Time.deltaTime;
            timerValue.text = timer.ToString();
            if (timer>=timeLim)
            {
                metronomeBool = false;
                timer = 0;
            }
        }
    }

    public void deactivateMesh() {
        if (!VHMesh)
        {
            VH.GetComponentInChildren<SkinnedMeshRenderer>().enabled = false;
        }
        if (!VAMesh)
        {
            VA.GetComponentInChildren<SkinnedMeshRenderer>().enabled = false;
        }
    }
    public void activateMesh() {
        if (VHMesh)
        {
            VH.GetComponentInChildren<SkinnedMeshRenderer>().enabled = true;
        }
        if (VAMesh)
        {
            VA.GetComponentInChildren<SkinnedMeshRenderer>().enabled = true;
        }
    }
    public void VARandomStart() {
        VAScript.active = true;
        VAScript.active1 = true;
        StartCoroutine(VAScript.behavior());
        if (!isclient)
        {
            netObject.SendMessage("MessageToClient", "VARandomStart");
        }
    }
    public void VHRandomStart() {
        VHScript.active = true;
        VHScript.active1 = true;
        StartCoroutine(VHScript.behavior());
        if (!isclient)
        {
            netObject.SendMessage("MessageToClient", "VHRandomStart");
        }
    }

    public void RandomStop() {
        VHScript.active = false;
        VHScript.active1 = false;
        VHScript.active2 = false;
        VHScript.resetArrays();
        VAScript.active = false;
        VAScript.active1 = false;
        VHScript.active2 = false;
        VAScript.resetArrays();
        if (!isclient) {
            netObject.SendMessage("MessageToClient", "RandomStop");
        }
    }
    public void setToAnchorEnabled()
    {
        SF.transform.position = anchorObj.transform.position;
        SF.transform.rotation = anchorObj.transform.rotation;
        if (!isclient)
            netObject.SendMessage("MessageToClient", "setToAnchor");

    }
    public void setToAnchor()
    {
        SF.transform.position = anchorObj.transform.position;
        SF.transform.rotation = anchorObj.transform.rotation;
    }
    public int parseInput(InputField name)
    {
        int inputPos;
        inputPos = int.Parse(name.text);
        return inputPos;
    }
    public int parseVal(InputField name)
    {
        //int inputPos;
        inputPos = int.Parse(name.text);
        return inputPos;
    }
    public void parseValue (InputField name)
    {
        parseVal(name);
    }
    public void ChangePosX()
    {

        if (posText.text != "")
        {
            posVector = new Vector3(parseVal(posText) / 1000f, 0, 0);
            changePos(posVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    public void ChangePosY()
    {

        if (posText.text != "")
        {
            posVector = new Vector3(0, parseVal(posText) / 1000f, 0);
            changePos(posVector);
        }
        else
        {
            Debug.Log("it's empty");
        }
    }

    public void ChangePosZ()
    {

        if (posText.text != "")
        {
            posVector = new Vector3(0, 0, parseVal(posText) / 1000f);
            changePos(posVector);

        }
        else
        {
            Debug.Log("it's empty");
        }
    }


    public void changePos(Vector3 vect)
    {
        vect = posVector;
        anchorObj.transform.Translate(vect);
        if (!isclient)
        {
            netObject.GetComponent<NetworkSharedObject>().RpcChangePosAnchor(posVector);
        }
    }
        public void ChangeRotX()
        {

            if (rotText.text != "")
            {
                rotVector = new Vector3(parseVal(rotText), 0, 0);
                changeRot(rotVector);
            }
            else
            {
                Debug.Log("it's empty");
            }
        }
        public void ChangeRotY()
        {

            if (rotText.text != "")
            {
                rotVector = new Vector3(0, parseVal(rotText), 0);
                changeRot(rotVector);
            }
            else
            {
                Debug.Log("it's empty");
            }
        }

        public void ChangeRotZ()
        {

            if (rotText.text != "")
            {
                rotVector = new Vector3(0, 0, parseVal(rotText));
                changeRot(rotVector);
            }
            else
            {
                Debug.Log("it's empty");
            }
        }

    public void changeRot(Vector3 vect)
    {
        vect = rotVector;
        anchorObj.transform.Rotate(vect);
        if (!isclient)
        {
            netObject.GetComponent<NetworkSharedObject>().RpcChangeRotAnchor(rotVector);
        }
    }
    public void addAnchor()
    {

        if (!isclient)
        {
            netObject.GetComponent<NetworkSharedObject>().RpcAddAnchor();
        }
    }
    public void deleteAnchor()
    {
        if (!isclient)
        {
            netObject.GetComponent<NetworkSharedObject>().RpcRemoveAnchor();
        }
    }

    public void audioStart() {
        StartCoroutine(audioTestStart());
        if (!isclient) {
            netObject.SendMessage("MessageToClient", "audioSart");
        }
    }
    IEnumerator audioTestStart() {
        aud.Play();
        yield return new WaitForSeconds(3.0f);
        aud.Play();
        yield return new WaitForSeconds(3.0f);
        aud.Play();
        yield return new WaitForSeconds(3.0f);
        aud.Play();
        yield return new WaitForSeconds(3.0f);
        aud.Play();
        yield return new WaitForSeconds(3.0f);
        aud.Play();
    }
    public void audioStop() {
        StopAllCoroutines();
        metronomeBool = false;
        timer = 0;
        timerValue.text = 0.ToString();
        if (!isclient)
        {
            netObject.SendMessage("MessageToClient", "audioStop");
        }
    }
    public void startMetronome() {
        timerValue.text = 0.ToString();
        metronomeBool = true;
        StartCoroutine(metronome());
        if (!isclient)
        {
            netObject.SendMessage("MessageToClient", "startMetronome");
        }
    }
    IEnumerator metronome()
    {
        while (metronomeBool) {
            aud.Play();
            yield return new WaitForSeconds(3.0f);
        }
    }
    public void activateIntro() {
        if (GameObject.Find("IntroToggle").GetComponent<Toggle>().isOn)
        {
            if (!isclient)
            {
                netObject.SendMessage("MessageToClient", "SetIntroText");
            }
        }
        else {
            if (!isclient)
            {
                netObject.SendMessage("MessageToClient", "RemoveIntroText");
            }
        }
    }
    public void SetIntroText()
    {
        GameObject.Find("IntroMsg").GetComponent<Text>().enabled = true;
    }
    public void RemoveIntroText()
    {
        GameObject.Find("IntroMsg").GetComponent<Text>().enabled = false;
    }
    public void activateStart()
    {
        if (GameObject.Find("StartToggle").GetComponent<Toggle>().isOn)
        {
            if (!isclient)
            {
                netObject.SendMessage("MessageToClient", "SetStartText");
            }
        }
        else
        {
            if (!isclient)
            {
                netObject.SendMessage("MessageToClient", "RemoveStartText");
            }
        }
    }
    public void SetStartText()
    {
        GameObject.Find("StartMsg").GetComponent<Text>().enabled = true;
    }
    public void RemoveStartText()
    {
        GameObject.Find("StartMsg").GetComponent<Text>().enabled = false;
    }
    public void activateStop()
    {
        if (GameObject.Find("StopToggle").GetComponent<Toggle>().isOn)
        {
            if (!isclient)
            {
                netObject.SendMessage("MessageToClient", "SetStopText");
            }
        }
        else
        {
            if (!isclient)
            {
                netObject.SendMessage("MessageToClient", "RemoveStopText");
            }
        }
    }
    public void SetStopText()
    {
        GameObject.Find("StopMsg").GetComponent<Text>().enabled = true;
    }
    public void RemoveStopText()
    {
        GameObject.Find("StopMsg").GetComponent<Text>().enabled = false;
    }
}
