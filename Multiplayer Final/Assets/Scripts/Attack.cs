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
    private bool attacking;
    
    [SerializeField] private GameObject hitBox;
    [SerializeField] private Animator attackAnimation;

    private void OnEnable() {
         if (!photonView.IsMine) {
            Destroy(attackAnimation);
            return;
        }

        if (!attacking) {
            attacking = true;
            attackAnimation.Play(0, 0, 0f);
            attackAnimation.Update(0f);
            player.canMove = !freezesPlayer;
        }
    }

    public void CancelAnimationAndMove() {
        attackAnimation.Rebind();
        
        attacking = false;
        photonView.RPC("SetGameObjectActive", RpcTarget.All, false);
    }

    private void Update() {
        if (player.CheckIfStunned()) {
            CancelAnimationAndMove();
        }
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

        if (!player.CheckIfStunned()) {
            player.SetPlayerAsStunned(false);
        }

        attacking = false;
        player.canMove = true;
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
