using Photon.Pun;
using Photon.Realtime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks {
    public static GameManager instance;

    [SerializeField] private GameObject playerCharacterPrefab;
    [SerializeField] private GameObject loadingScreen;

    public GameObject player_1;
    public GameObject player_2;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(this);
            return;
        }

        instance = this;

        loadingScreen.SetActive(true);
    }

    private void Start() {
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

        if (winningPlayer == null) {
            Debug.Log("Tie");
        }

        Destroy(player_1);
        Destroy(player_2);
        // PhotonNetwork.LoadLevel("Menu Scene");
    }

    private void SpawnPlayer() {
        int playerNumber = PhotonNetwork.IsMasterClient ? -1 : 1;
        Vector3 spawnPosition = new Vector3(30 * playerNumber , 5, 0);

        GameObject player = PhotonNetwork.Instantiate(playerCharacterPrefab.name, spawnPosition, Quaternion.identity);
        player.name = "My Player";

        player.GetComponent<PlayerInput>().enabled = false;
    }
}
