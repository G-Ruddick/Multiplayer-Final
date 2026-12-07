using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;  
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using UnityEditor;

public class MenuManager : MonoBehaviourPunCallbacks {
    private string playerName;
    private string lobbyPassword;
    private string roomName;

    private List<RoomInfo> lobbyList = new List<RoomInfo>();
    private List<GameObject> lobbies = new List<GameObject>();

    [Header("Menus")]
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject createLobbyMenu;
    [SerializeField] private GameObject joinLobbyMenu;
    [SerializeField] private GameObject waitinglobbyMenu;

    
    [Header("Create Lobby Menu")]
    [SerializeField] private Toggle requirePasswordToggle;

    [Header("Join Lobby Menu")]
    [SerializeField] private GameObject lobbyPrefab;
    [SerializeField] private GameObject lobbyBackground;
    
    [Header("Waiting Lobby Menu")]
    [SerializeField] private TextMeshProUGUI player1Name;
    [SerializeField] private TextMeshProUGUI player2Name;
    [SerializeField] private TextMeshProUGUI roomNameText;
    [SerializeField] private TextMeshProUGUI passwordText;
    [SerializeField] private GameObject kickPlayerButton;
    [SerializeField] private Button startGameButton;

    public static MenuManager instance;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(instance);
            return;
        }
        instance = this;

        loadingScreen.SetActive(true);
        mainMenu.SetActive(true);
        createLobbyMenu.SetActive(false);
        joinLobbyMenu.SetActive(false);
        waitinglobbyMenu.SetActive(false);
        startGameButton.gameObject.SetActive(false);

        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster() {
        base.OnConnectedToMaster();

        loadingScreen.SetActive(false);
    }

   public override void OnRoomListUpdate(List<RoomInfo> roomList) {
        foreach (RoomInfo room in roomList) {
            if (room.RemovedFromList) {
                lobbyList.RemoveAll(r => r.Name == room.Name);
                continue;
            }

            int index = lobbyList.FindIndex(r => r.Name == room.Name);

            if (index >= 0) {
                lobbyList[index] = room;
            }
            else {
                lobbyList.Add(room);
            }
        }
    }

    public void SetPlayerName(TMP_InputField name) {
        playerName = name.text;
        PhotonNetwork.NickName = name.text;
    }

    public void SetRoomName(TMP_InputField name) {
        roomName = name.text;
    }

    public override void OnJoinedRoom() {
        base.OnJoinedRoom();

        SetWaitingLobbyScreenActive();

        if (!PhotonNetwork.IsMasterClient) {
            kickPlayerButton.SetActive(false);
            startGameButton.gameObject.SetActive(false);
        }
        else {
            kickPlayerButton.SetActive(true);
        }

        if (!CheckPassword()) {
            Debug.Log("Passowrd Incorrect");
            
            PhotonNetwork.LeaveRoom();
            
            OnBackButton();
            OnJoinLobbyButton();
            return;
        }

        SetWaitingRoomUI();
    }

    public override void OnLeftRoom() {
        base.OnLeftRoom();

        if (PhotonNetwork.IsMasterClient) {
            photonView.RPC("OnBackButton", RpcTarget.Others);
        }
        if (!PhotonNetwork.IsMasterClient) {
            player2Name.text = "";
        }
    }

    public override void OnJoinRoomFailed(short returnCode, string message) {
        Debug.Log("Failed to join room: " + message);
    }

    public override void OnCreatedRoom() {
        base.OnCreatedRoom();

        roomNameText.text = "Room Name: " + roomName;
        passwordText.text = "Password: " + lobbyPassword;

        waitinglobbyMenu.SetActive(true);
        createLobbyMenu.SetActive(false);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) {
        base.OnPlayerEnteredRoom(newPlayer);

        photonView.RPC("SetWaitingRoomUI", RpcTarget.All);
    }

    public override void OnPlayerLeftRoom(Player otherPlayer) {
        SetWaitingRoomUI();
    }

    public void SetLobbyPassword(TMP_InputField  password) {
        if (!joinLobbyMenu.activeSelf && !requirePasswordToggle.isOn) {
            lobbyPassword = null;
            return;
        }

        lobbyPassword = password.text;
    }

    private bool CheckPassword() {
        if ((string)PhotonNetwork.CurrentRoom.CustomProperties["Password"] == null) {
            return true;
        }

        if ((string)PhotonNetwork.CurrentRoom.CustomProperties["Password"] == lobbyPassword) {
            return true;
        }

        return false;
    }

    public void OnJoinLobbyButton() {
        mainMenu.SetActive(false);
        joinLobbyMenu.SetActive(true);
        PhotonNetwork.JoinLobby();
    }

    public void JoinLobby() {
        if (PhotonNetwork.InLobby) {
            PhotonNetwork.LeaveLobby();
        }

        PhotonNetwork.JoinRoom(roomName);
    }

    public void SetWaitingLobbyScreenActive() {
        waitinglobbyMenu.SetActive(true);
        joinLobbyMenu.SetActive(false);
        mainMenu.SetActive(false);
        createLobbyMenu.SetActive(false);
    }

    public void OnCreateLobbyButton() {
        mainMenu.SetActive(false);
        createLobbyMenu.SetActive(true);
    }

    public async void RefreshLobbies() {
        foreach (GameObject lobby in lobbies) {
            Destroy(lobby);
        }
        lobbies.Clear();

        while (!PhotonNetwork.InLobby) {
            await Awaitable.NextFrameAsync();
        }

        foreach (RoomInfo room in lobbyList) {
            if (!string.IsNullOrEmpty((string)room.CustomProperties["Password"])) {
                continue;
            }

            GameObject lobby = Instantiate(lobbyPrefab);
            lobby.transform.SetParent(lobbyBackground.transform, false);

            lobbies.Add(lobby);

            string roomName = room.Name;
            string hostName = (string)room.CustomProperties["HostName"];

            lobby.GetComponent<ServerRoom>().SetRoomDisplay(roomName, hostName);
        }
    }

    [PunRPC]
    public void OnBackButton() {
        if (PhotonNetwork.InRoom) {
            if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount != 1) {
                OnKickPlayerButton();
            }

            PhotonNetwork.LeaveRoom();
        }

        if (PhotonNetwork.InLobby) {
            PhotonNetwork.LeaveLobby();
        }

        mainMenu.SetActive(true);
        createLobbyMenu.SetActive(false);
        joinLobbyMenu.SetActive(false);
        waitinglobbyMenu.SetActive(false);
    }

    public void CreateLobby() {
        if (requirePasswordToggle.isOn && lobbyPassword == null) {
            return;
        }

        if (roomName == null) {
            return;
        }

        foreach (RoomInfo room in lobbyList) {
            if (room.Name == roomName && !room.RemovedFromList) {
                Debug.Log("Room by that name already exists");
                return;
            }
        }

        RoomOptions options = new RoomOptions() {
            MaxPlayers = 2,
            CustomRoomProperties = new Hashtable() {
                { "Password", lobbyPassword },
                { "HostName", PhotonNetwork.NickName }
            },
            CustomRoomPropertiesForLobby = new string[] {
                "HostName",
                "Password"
            }
        };

        PhotonNetwork.CreateRoom(roomName, options);
    }

    [PunRPC]
    private void SetWaitingRoomUI() {
        player1Name.text = PhotonNetwork.PlayerList[0].NickName;

        if (PhotonNetwork.CurrentRoom.PlayerCount == 2) {
            player2Name.text = PhotonNetwork.PlayerList[1].NickName;
            
            if (PhotonNetwork.IsMasterClient) {
                kickPlayerButton.SetActive(true);
                startGameButton.gameObject.SetActive(true);
            }
        }
        else {
            player2Name.text = "Waiting...";
            kickPlayerButton.SetActive(false);
            startGameButton.gameObject.SetActive(false);
        }

        roomNameText.text = "Room Name: " + roomName;
        passwordText.text = "Password: " + lobbyPassword;
    }

    public void OnKickPlayerButton() {
        photonView.RPC("KickPlayer", PhotonNetwork.PlayerList[1]);
    }

    [PunRPC]
    private void KickPlayer() {
        PhotonNetwork.LeaveRoom();
        OnBackButton();
        Debug.Log("Kicking Player");
    }

    public void OnStartGameButton() {
        PhotonNetwork.LoadLevel("Game Scene");
    }

    public void QuitGame() {
        Application.Quit();
    }
}
