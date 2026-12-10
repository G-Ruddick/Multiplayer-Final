using Photon.Pun;
using Photon.Realtime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviourPunCallbacks {
    public static GameManager instance;

    [SerializeField] private GameObject playerCharacterPrefab;
    [SerializeField] private GameObject loadingScreen;
    [SerializeField] private GameObject winScreen;
    [SerializeField] private GameObject rematchButton;
    [SerializeField] private TextMeshProUGUI playerWinText;

    public GameObject player_1;
    public GameObject player_2;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(this);
            return;
        }

        instance = this;

        loadingScreen.SetActive(true);
        winScreen.SetActive(false);

        PhotonNetwork.AutomaticallySyncScene = true;
    }

    private void Start() {
        rematchButton.SetActive(PhotonNetwork.IsMasterClient);

        SpawnPlayer();
        LoadGame();
    }

    private async void LoadGame() {
        while (player_1 == null || player_2 == null) {
            await Awaitable.NextFrameAsync();
        }

        player_1.GetComponent<PlayerInput>().enabled = true;
        player_2.GetComponent<PlayerInput>().enabled = true;
        
        loadingScreen.SetActive(false);
    }

    public void GameOver() {
        GameObject winningPlayer = null;

        if (player_1 == null) {
            winningPlayer = player_2;
        }

        if (player_2 == null) {
            winningPlayer = player_1;
        }
        
        if (winningPlayer != null) {
            playerWinText.text = winningPlayer.GetComponent<PhotonView>().Owner.NickName + " Wins!";

             PlayerInput player = winningPlayer.GetComponent<PlayerInput>();
            if (player != null) {
                player.enabled = false;
            }
        }
        else {
            playerWinText.text = "Tie!";
        }

        winScreen.SetActive(true);
    }

    private void SpawnPlayer() {
        int playerNumber = PhotonNetwork.IsMasterClient ? -1 : 1;
        Vector3 spawnPosition = new Vector3(30 * playerNumber , 5, 0);

        GameObject player = PhotonNetwork.Instantiate(playerCharacterPrefab.name, spawnPosition, Quaternion.identity);
        player.name = "My Player";

        player.GetComponent<PlayerInput>().enabled = false;
    }

    public void OnQuitGameButton() {
        photonView.RPC("QuitGame", RpcTarget.All);
    }

    public void OnRematchButton() {
        if (PhotonNetwork.IsMasterClient) {
            photonView.RPC("RematchButtonAppear", RpcTarget.Others);
            rematchButton.SetActive(false);
            playerWinText.text = "Queued for rematch";
            return;
        }

        photonView.RPC("Rematch", RpcTarget.All);
    }

    public override void OnLeftRoom() {
        QuitGame();
    }

    [PunRPC]
    private void QuitGame() {
        PhotonNetwork.LeaveRoom();
        SceneManager.LoadScene("Menu Scene");
    }
    
    [PunRPC]
    private void RematchButtonAppear() {
        rematchButton.SetActive(true);
    }
   
    [PunRPC]
    private void Rematch() {
        PhotonNetwork.LoadLevel("Game Scene");
    }
}
