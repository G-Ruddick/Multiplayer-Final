using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameScenePlayerUI : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI player1Text;
    [SerializeField] private TextMeshProUGUI player2Text;
    [SerializeField] private Slider player1HealthBar;
    [SerializeField] private Slider player2HealthBar;

    private void OnGUI() {
        if (GameManager.instance.player_1 != null) {
            player1Text.text = GameManager.instance.player_1.GetComponent<PlayerStats>().playerName;  
            player1HealthBar.value = GameManager.instance.player_1.GetComponent<PlayerStats>().GetHealthPercentage();
        }

        if (GameManager.instance.player_2 != null) {
            player2HealthBar.value = GameManager.instance.player_2.GetComponent<PlayerStats>().GetHealthPercentage();
            player2Text.text = GameManager.instance.player_2.GetComponent<PlayerStats>().playerName;
        }
    }
}