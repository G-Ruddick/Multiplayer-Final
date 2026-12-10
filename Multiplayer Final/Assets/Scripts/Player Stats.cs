using Photon.Pun;
using Photon.Realtime;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviourPun {
    [SerializeField] private float playerMaxHealth = 100;
    [SerializeField] private float maxShieldDurability = 20;
    
    private string playerName;
    private float playerHealth;
    private float shieldDurability;

    [SerializeField] private GameObject shield;

    void Start() {
        SetPlayerHealth(playerMaxHealth);
        HealShieldDurrability();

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
    
    [PunRPC]
    public void ChangeShieldDurability(float value) {
        shieldDurability += value;
        CheckShieldDurrability();
    }

    private async void HealShieldDurrability() {
        while (true) {
            await Awaitable.WaitForSecondsAsync(0.2f);

            if (shieldDurability >= maxShieldDurability) {
                shieldDurability = maxShieldDurability;
                continue;
            }

            shieldDurability++;
        }
    }

    private async void CheckShieldDurrability() {
        if (shieldDurability <= 0) {
            shield.SetActive(false);
            photonView.RPC("SetShieldEnabled", RpcTarget.Others, false);
            GetComponent<PlayerInput>().healthyShield = false;

            await Awaitable.WaitForSecondsAsync(10);

            shieldDurability = maxShieldDurability;
            GetComponent<PlayerInput>().healthyShield = true;
        }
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
        if (photonView.Owner.IsMasterClient) {
            GameManager.instance.player_1 = null;
        }
        else {
            GameManager.instance.player_2 = null;
        }

        PlayerInput player = GetComponent<PlayerInput>();
        if (player != null) {
            player.enabled = false;
        }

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

    [PunRPC]
    private async void ActivateHitStun(float time) {
        var player = GetComponent<PlayerInput>();

        player.SetPlayerAsStunned(true);
        await Awaitable.WaitForSecondsAsync(time);
        player.SetPlayerAsStunned(false);
    }

    [PunRPC]
    public void SetShieldEnabled(bool value) {
        shield.SetActive(value);
    }
}
