using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PlayerInput : MonoBehaviourPun {
    public enum PlayerState {Idle, Walking, Jumping, FastFall, Attacking, Stunned, Blocking};
    
    [SerializeField] private float moveSpeed = 50;
    [SerializeField] private float jumpSpeed = 50;
    [SerializeField] private float gravityAcceleration = 50;

    private PlayerState playerState = PlayerState.Idle;

    [Header("Components")]
    [SerializeField] private Rigidbody rigidBody;

    private void Start() {
        rigidBody.useGravity = false;

        if (!photonView.IsMine) {
            rigidBody.isKinematic = true;
            Destroy(this);
            return;
        }
    }

    private void FixedUpdate() {
        if (rigidBody.linearVelocity.y != 0 && playerState != PlayerState.FastFall) {
            playerState = PlayerState.Jumping;
        }

        rigidBody.AddForce(Vector3.down * gravityAcceleration, ForceMode.Acceleration);
    }

    private void Update() {
        PlayCurrentState();
    }

    private void PlayCurrentState() {
        switch (playerState) {
            case PlayerState.Idle:
                IdleState();
                break;
                
            case PlayerState.Walking:
                WalkingState();
                break;

            case PlayerState.Jumping:
                JumpingState();
                break;

            case PlayerState.FastFall:
                FastFallState();
                break;

            case PlayerState.Attacking:
                AttackingState();
                break;

            case PlayerState.Stunned:
                StunnedState();
                break;

            case PlayerState.Blocking:
                BlockingState();
                break;
        }
    }

    private void IdleState() {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) {
            rigidBody.linearVelocity += Vector3.up * jumpSpeed;
            playerState = PlayerState.Jumping;
            return;
        }
        if (Input.GetAxis("Horizontal") != 0) {
            playerState = PlayerState.Walking;
            return;
        }
    }

    private void WalkingState() {
        MovePlayerHorizontally();
        
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) {
            rigidBody.linearVelocity += Vector3.up * jumpSpeed;
            playerState = PlayerState.Jumping;
            return;
        }

        if (rigidBody.linearVelocity == Vector3.zero) {
            playerState = PlayerState.Idle;
            return;
        }
    }
    
    private void JumpingState() {
        MovePlayerHorizontally();

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.S)) {
            rigidBody.linearVelocity = Vector3.down * jumpSpeed * 1.25f;
            playerState = PlayerState.FastFall;
            return;
        }

        if (rigidBody.linearVelocity.y == 0) {
            playerState = PlayerState.Idle;
            return;
        }
    }

    private void FastFallState() {
        MovePlayerHorizontally();

        if (rigidBody.linearVelocity.y == 0) {
            playerState = PlayerState.Idle;
            return;
        }
    }

    private void AttackingState() {

    }

    private void StunnedState() {


    }
    private void BlockingState() {

    }

    private void MovePlayerHorizontally() {
        float horizontalMovement = Input.GetAxis("Horizontal") * moveSpeed;
        rigidBody.linearVelocity = new Vector3(horizontalMovement, rigidBody.linearVelocity.y, 0);
    }
}
