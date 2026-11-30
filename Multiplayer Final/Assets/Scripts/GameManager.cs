using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
    public static GameManager instance;

    public GameObject player_1;
    public GameObject player_2;

    private void Awake() {
        if (instance != null || instance != this) {
            Destroy(this);
        }

        instance = this;
    }

    public void GameOver() {
        GameObject winningPlayer = null;

        if (player_1 != null) {
            winningPlayer = player_1;
        }

        if (player_2 != null) {
            if (winningPlayer != null) {
                Debug.LogError("Failed to end game. Multiple players still alive");
                return;
            }

            winningPlayer = player_2;
        }

        if (winningPlayer == null) {
            Debug.Log("Tie");
        }

        SceneManager.LoadScene("Menu");
    }
}
