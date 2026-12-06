using Photon.Pun;
using Photon.Realtime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks {
    public static GameManager instance;

    [SerializeField] private GameObject playerCharacterPrefab;

    public GameObject player_1;
    public GameObject player_2;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(this);
        }

        instance = this;
    }

    private void Start() {
        SpawnPlayer();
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

        SceneManager.LoadScene("Menu");
    }

    private void SpawnPlayer() {
        int playerNumber = PhotonNetwork.IsMasterClient ? -1 : 1;
        Vector3 spawnPosition = new Vector3(30 * playerNumber , 4, 0);

        GameObject player = PhotonNetwork.Instantiate(playerCharacterPrefab.name, spawnPosition, Quaternion.identity);
        player.GetComponent<PlayerStats>().playerName = PhotonNetwork.NickName;
    }
}
