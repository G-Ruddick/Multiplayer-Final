using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;  
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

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
        }
        instance = this;

        loadingScreen.SetActive(true);
        mainMenu.SetActive(true);
        createLobbyMenu.SetActive(false);
        joinLobbyMenu.SetActive(false);
        waitinglobbyMenu.SetActive(false);

        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster() {
        base.OnConnectedToMaster();

        loadingScreen.SetActive(false);
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList) {
        lobbyList = new List<RoomInfo>();

        foreach (RoomInfo room in roomList) {
            Debug.Log(room);

            if (!room.CustomProperties.ContainsKey("HostName")) {
                continue;
            }
            Debug.Log("a");

            if (room.PlayerCount == 0 || room.PlayerCount >= room.MaxPlayers) {
                continue;
            }
            Debug.Log("b");

            lobbyList.Add(room);
        }
    }

    public void SetPlayerName(TMP_InputField name) {
        playerName = name.text;
        PhotonNetwork.NickName = name.text;
    }

    public void SetRoomName(TMP_InputField name) {
        roomName = name.text;
    }

    public void SetLobbyPassword(TMP_InputField  password) {
        if (!joinLobbyMenu.activeSelf && !requirePasswordToggle.isOn) {
            lobbyPassword = null;
            return;
        }

        lobbyPassword = password.text;
    }

    public override void OnJoinedRoom() {
        base.OnJoinedRoom();

        if (!PhotonNetwork.IsMasterClient) {
            kickPlayerButton.SetActive(false);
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
        RefreshLobbies();
    }

    public void JoinLobby() {
        PhotonNetwork.JoinRoom(roomName);
        SetWaitingLobbyScreenActive();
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

        PhotonNetwork.JoinLobby();
        while (!PhotonNetwork.InLobby) {
            await Awaitable.NextFrameAsync();
        }

        OnRoomListUpdate(lobbyList);

        foreach (RoomInfo room in lobbyList) {
            if (!string.IsNullOrEmpty((string)room.CustomProperties["Password"])) {
                continue;
            }

            GameObject lobby = Instantiate(lobbyPrefab);
            lobby.transform.SetParent(lobbyBackground.transform);
            lobbies.Add(lobby);

            string roomName = room.Name;
            string hostName = (string)room.CustomProperties["HostName"];

            lobby.GetComponent<ServerRoom>().SetRoomDisplay(roomName, hostName);

            PhotonNetwork.LeaveLobby();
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

        mainMenu.SetActive(true);
        createLobbyMenu.SetActive(false);
        joinLobbyMenu.SetActive(false);
        waitinglobbyMenu.SetActive(false);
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

    public override void OnCreatedRoom() {
        base.OnCreatedRoom();

        roomNameText.text = "Room Name: " + roomName;
        passwordText.text = "Password: " + lobbyPassword;

        waitinglobbyMenu.SetActive(true);
        createLobbyMenu.SetActive(false);
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) {
        base.OnPlayerEnteredRoom(newPlayer);

        SetWaitingRoomUI();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer) {
        SetWaitingRoomUI();
    }

    [PunRPC]
    private void SetWaitingRoomUI() {
        player1Name.text = PhotonNetwork.PlayerList[0].NickName;
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2) {
            player2Name.text = PhotonNetwork.PlayerList[1].NickName;
            
            if (PhotonNetwork.IsMasterClient) {
                kickPlayerButton.SetActive(true);
            }
        }
        else {
            player2Name.text = "Waiting...";
            kickPlayerButton.SetActive(false);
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
        photonView.RPC("StartGameRPC", RpcTarget.All);

    }

    [PunRPC]
    private void StartGameRPC() {
        SceneManager.LoadScene("GameScene", LoadSceneMode.Single);
    }
}
