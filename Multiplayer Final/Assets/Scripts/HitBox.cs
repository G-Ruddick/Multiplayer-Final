using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class HitBox : MonoBehaviourPun {
    private Attack parentAttack;

    private void OnEnable() {
        if (!photonView.IsMine) {
            Destroy(this);
            return;
        }

        if (parentAttack == null) {
            parentAttack = GetComponentInParent<Attack>();
        }
    }

    private void OnTriggerEnter(Collider other) {
        PlayerStats otherPlayer = other.GetComponent<PlayerStats>();

         if (otherPlayer == null) {
            otherPlayer = other.GetComponentInParent<PlayerStats>();
            
            if (otherPlayer == null) {
                return;
            }
        }

        if (otherPlayer == parentAttack.GetComponentInParent<PlayerStats>()) {
            return;
        }

        PhotonView playerID = otherPlayer.GetComponent<PhotonView>();
        
        otherPlayer.ChangePlayerHealth(parentAttack.GetDamage());
        otherPlayer.photonView.RPC("ChangePlayerHealth", playerID.Owner, parentAttack.GetDamage());

        if (parentAttack.knockbackPower != 0) {
            otherPlayer.photonView.RPC("GetKnockBack", playerID.Owner, GetDirection(otherPlayer));
        }
        
        parentAttack.OnHit();
    }

    private Vector3 GetDirection(PlayerStats otherPlayer) {
        GameObject attacker = parentAttack.GetComponentInParent<PlayerStats>().gameObject;
        float magnitude_X = otherPlayer.transform.position.x - attacker.transform.position.x;

        Vector3 direction = parentAttack.knockbackDirection.normalized * parentAttack.knockbackPower;
        direction.x *= magnitude_X >= 0 ? 1 : -1;

        return direction;
    }
}