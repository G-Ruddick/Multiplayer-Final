using Unity.VisualScripting;
using UnityEngine;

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
}
