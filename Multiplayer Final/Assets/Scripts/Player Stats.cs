using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour {
    [SerializeField] private float playerMaxHealth = 100;
    [SerializeField] private string playerName;

    private float playerHealth;


    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshPro playerNameText;

    void Start() {
        SetPlayerHealth(playerMaxHealth);
        UpdateNameText();
    }

    private void SetPlayerHealth(float value) {
        playerHealth = value;
        CheckPlayerHealth();
        UpdateHealthbar();
    }

    private void ChangePlayerHealth(float value) {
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

    private float GetPlayerHealth() {
        return playerHealth;
    }

    private void Die() {
        Destroy(this.gameObject);
    }

    private void UpdateHealthbar() {
        healthBar.value = playerHealth / playerMaxHealth;
    }

    private void UpdateNameText() {
        playerNameText.text = playerName;
    }
}
