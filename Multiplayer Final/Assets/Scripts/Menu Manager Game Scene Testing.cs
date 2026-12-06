using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;  
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEditor;

public class MenuManagerGameSceneTesting : MonoBehaviourPunCallbacks {
    private void Awake() {
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster() {
        CreateLobby();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) {
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2) {
            photonView.RPC("TestingStartGame", RpcTarget.All);
        }
    }

    public void CreateLobby() {
        PhotonNetwork.JoinOrCreateRoom("Test Room", null, null);
    }

    [PunRPC]
    private void TestingStartGame() {
        SceneManager.LoadScene("Game Scene", LoadSceneMode.Single);
        Debug.Log("All Players Connected");
    }
}
