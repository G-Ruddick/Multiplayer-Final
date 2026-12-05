using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ServerRoom : MonoBehaviour {
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI hostNameNext;
    [SerializeField] private TextMeshProUGUI RoomNameNext;

    public void SetRoomDisplay(string room, string player) {
        hostNameNext.text = room;
        RoomNameNext.text = player;
    }

    private void Awake() {
        button.onClick.AddListener(JoinLobby);
    }

    private void JoinLobby() {
        PhotonNetwork.JoinRoom(RoomNameNext.text);
        MenuManager.instance.SetWaitingLobbyScreenActive();
    }
}
