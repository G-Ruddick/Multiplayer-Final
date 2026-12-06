using Photon.Pun;
using Photon.Realtime;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviourPun {
    [SerializeField] private float playerMaxHealth = 100;
    [SerializeField] public string playerName;

    private float playerHealth;

    void Start() {
        SetPlayerHealth(playerMaxHealth);

        if (photonView.Owner.IsMasterClient) {
            GameManager.instance.player_1 = this.gameObject;
        }
        else {
            GameManager.instance.player_2 = this.gameObject;
        }
    }

    public void SetPlayerHealth(float value) {
        playerHealth = value;
        CheckPlayerHealth();
    }

    public void ChangePlayerHealth(float value) {
        playerHealth += value;
        CheckPlayerHealth();
    }

    private void CheckPlayerHealth() {
        if (playerHealth > playerMaxHealth) {
            playerHealth = playerMaxHealth;
            return;
        }

        if (playerHealth <= 0) {
            Die();
        }
    }

    public float GetPlayerHealth() {
        return playerHealth;
    }

    private void Die() {
        Destroy(this.gameObject);
    }

    public float GetHealthPercentage() {
        return playerHealth / playerMaxHealth;
    }
}
