using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;  
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEditor;

public class MenuManagerGameSceneTesting : MonoBehaviourPunCallbacks {
    private void Awake() {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster() {
        PhotonNetwork.NickName = "Player #" + Random.Range(1, 10000);
        CreateLobby();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) {
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2) {
            if (PhotonNetwork.IsMasterClient) {
                TestingStartGame();
            }
        }
    }

    public void CreateLobby() {
        PhotonNetwork.JoinOrCreateRoom("Test Room", null, null);
    }

    private void TestingStartGame() {
        PhotonNetwork.LoadLevel("Game Scene");
    }
}
