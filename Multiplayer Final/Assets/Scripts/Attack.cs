using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class Attack : MonoBehaviourPun {
    [SerializeField] private float damage;
    [field: SerializeField] public float knockbackPower { get; private set; }
    [field: SerializeField] public Vector3 knockbackDirection { get; private set; }
    [field: SerializeField] public float stunDurration { get; private set; }
    [SerializeField] private float endLag;
    [SerializeField] private bool freezesPlayer;
    [SerializeField] private bool multiHit;

    public PlayerInput player;
    
    [SerializeField] private GameObject hitBox;
    [SerializeField] private Animator attackAnimation;

    private void OnEnable() {
         if (!photonView.IsMine) {
            return;
        }


        attackAnimation.Play(0);
        player.canMove = !freezesPlayer;
        Debug.Log("Attackking");
    }

    private void DisableHitbox() {
        hitBox.SetActive(false);
    }
    private void EnableHitbox() {
        hitBox.SetActive(true);
    }

    public void OnHit() {
        if (!multiHit) {
            hitBox.SetActive(false);
        }
    }

    private async void OnAnimationFinished() {
        await Awaitable.WaitForSecondsAsync(endLag);

        player.SetPlayerAsStunned(false);
        photonView.RPC("SetGameObjectActive", RpcTarget.All, false);
    }

    [PunRPC]
    public void SetGameObjectActive(bool value) {
        this.gameObject.SetActive(value);
    }

    public float GetDamage() {
        return -damage;
    }
}
