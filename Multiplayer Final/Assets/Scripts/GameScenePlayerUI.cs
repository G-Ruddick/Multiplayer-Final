using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameScenePlayerUI : MonoBehaviour {
    [SerializeField] public TextMeshProUGUI player1Text;
    [SerializeField] public TextMeshProUGUI player2Text;
    [SerializeField] private Slider player1HealthBar;
    [SerializeField] private Slider player2HealthBar;

    public static GameScenePlayerUI instance;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(instance);
            return;
        }

        instance = this;
    }

    private void OnGUI() {
        if (GameManager.instance.player_1 != null) {
            player1HealthBar.value = GameManager.instance.player_1.GetComponent<PlayerStats>().GetHealthPercentage();
        }

        if (GameManager.instance.player_2 != null) {
            player2HealthBar.value = GameManager.instance.player_2.GetComponent<PlayerStats>().GetHealthPercentage();
        }
    }
}