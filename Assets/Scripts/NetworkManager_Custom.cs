using UnityEngine;
using System.Collections;
using UnityEngine.Networking;

public class NetworkManager_Custom : NetworkManager
{
    public bool isClient;

    private bool IsServerConnected = false;
    public string clientAddress;
    public string str_networkstate = "waiting...";
    
    void Awake()
    {
//#if UNITY_EDITOR || UNITY_STANDALONE_WIN
//        isClient = false;
//#elif UNITY_WSA || UNITY_WSA_10_0
//        isClient = true;
//#endif

        if (!isClient)
        {
            StartServer();
        }

        if (isClient) {
            StartClient();
        }
    }

    void Update()
    {
        if (isClient && !IsClientConnected())
        {

        }

        if (NetworkServer.active)
        {
            str_networkstate = "Server: port=" + networkPort;
            
        }

        if (NetworkClient.active)
        {
            str_networkstate = "Client: connect to address =" + networkAddress + " port=" + networkPort;
        }

        if (IsServerConnected)
        {
            str_networkstate = "Connected Client: " + clientAddress;
        }
        else
        {
            str_networkstate = "Waiting for Client...";
            clientAddress = null;
        }
        Debug.Log(str_networkstate);
    }
    public override void OnServerConnect(NetworkConnection conn)
    {
        IsServerConnected = true;
        clientAddress = conn.address;
    }

    public override void OnServerDisconnect(NetworkConnection conn)
    {
        NetworkServer.DestroyPlayersForConnection(conn);
        IsServerConnected = false;
    }
 
    public void ResetClientPlayer()
    {
        ClientScene.RemovePlayer(0);
        if (ClientScene.localPlayers.Count == 0)
        {
            ClientScene.AddPlayer(0);
        }
    }

}
