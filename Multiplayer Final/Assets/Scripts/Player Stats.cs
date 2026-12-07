using Photon.Pun;
using Photon.Realtime;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviourPun {
    [SerializeField] private float playerMaxHealth = 100;
    
    private string playerName;
    private float playerHealth;

    void Start() {
        SetPlayerHealth(playerMaxHealth);

        if (photonView.Owner.IsMasterClient) {
            playerName = photonView.Owner.NickName;
            GameScenePlayerUI.instance.player1Text.text = playerName;

            GameManager.instance.player_1 = this.gameObject;
        }
        else {
            playerName = photonView.Owner.NickName;
            GameScenePlayerUI.instance.player2Text.text = playerName;
            
            GameManager.instance.player_2 = this.gameObject;
        }
    }

    [PunRPC]
    public void SetPlayerHealth(float value) {
        playerHealth = value;
        CheckPlayerHealth();
    }

    [PunRPC]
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

    private void OnDestroy() {
        GameManager.instance.GameOver();
    }

    public float GetHealthPercentage() {
        return playerHealth / playerMaxHealth;
    }

    [PunRPC]
    private void GetKnockBack(Vector3 direction) {
        Rigidbody enemyRigidbody = this.GetComponent<Rigidbody>();

        enemyRigidbody.AddForce(direction, ForceMode.VelocityChange);
    }
}
