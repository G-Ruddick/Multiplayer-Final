using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ServerRoom : MonoBehaviour {
    private string roomName, hostName;

    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI hostNameNext;
    [SerializeField] private TextMeshProUGUI RoomNameNext;

    public void SetRoomDisplay(string room, string player) {
        roomName = room;
        hostName = player;
        hostNameNext.text = "Host: " + hostName;
        RoomNameNext.text = "Room: " + roomName;
    }

    private void Awake() {
        button.onClick.AddListener(JoinLobby);
    }

    private void JoinLobby() {
        if (PhotonNetwork.InLobby) {
            PhotonNetwork.LeaveLobby();
        }

        PhotonNetwork.JoinRoom(roomName);
        MenuManager.instance.SetWaitingLobbyScreenActive();
    }
}
