using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PlayerInput : MonoBehaviourPun {
    public Transform enemyPlayerPosition;

    public enum PlayerState {Idle, Walking, Jumping, FastFall, Attacking, Stunned, Blocking};
    
    [SerializeField] private float moveSpeed = 50;
    [SerializeField] private float jumpSpeed = 50;
    [SerializeField] private float gravityAcceleration = 50;

    [Header("Attacks")]
    [SerializeField] private Attack neutralAttack;
    [SerializeField] private Attack upAttack;
    [SerializeField] private Attack downAttack;
    [SerializeField] private Attack forwardAttack;

    [SerializeField] private Attack fairAttack;
    [SerializeField] private Attack nairAttack;
    [SerializeField] private Attack dairAttack;
    [SerializeField] private Attack uairAttack;

    [HideInInspector] public bool isAttacking;
    [HideInInspector] public bool canMove;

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

        canMove = true;
        isAttacking = false;

        GetEnemyTransform();
    }

    private void FixedUpdate() {
        if (rigidBody.linearVelocity.y != 0 && playerState != PlayerState.FastFall) {
            playerState = PlayerState.Jumping;
        }

        rigidBody.AddForce(Vector3.down * gravityAcceleration, ForceMode.Acceleration);
    }

    private void Update() {
        // Debug.Log(playerState);

        PlayCurrentState();

        FlipPlayer();
    }

    private async void GetEnemyTransform() {
        while (GameManager.instance.player_2 == null || GameManager.instance.player_1 == null) {
            await Awaitable.NextFrameAsync();
        }
        if (photonView.Owner.IsMasterClient) {
            enemyPlayerPosition = GameManager.instance.player_2.transform;
            return;
        }

        enemyPlayerPosition = GameManager.instance.player_1.transform;
    }

    private void FlipPlayer() {
        if (enemyPlayerPosition == null) {
            Debug.Log("null");
            return;
        }

        if (!canMove) {
            Debug.Log("cant move");
            return;
        }

        if (transform.position.x < enemyPlayerPosition.position.x) {
            transform.rotation = Quaternion.Euler(transform.eulerAngles.x, 0, transform.eulerAngles.z);
            return;
        }

        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, 180, transform.eulerAngles.z);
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
        CheckForAttack();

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
        CheckForAttack();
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
        CheckForAirAttack();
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
        CheckForAirAttack();
        MovePlayerHorizontally();

        if (rigidBody.linearVelocity.y == 0) {
            playerState = PlayerState.Idle;
            return;
        }
    }

    private void AttackingState() {
        if (isAttacking) {
            if (canMove) {
                MovePlayerHorizontally();
            }

            return;
        }

        playerState = PlayerState.Idle;
    }

    private void StunnedState() {


    }
    private void BlockingState() {

    }

    private void MovePlayerHorizontally() {
        float horizontalMovement = Input.GetAxis("Horizontal") * moveSpeed;
        rigidBody.linearVelocity = new Vector3(horizontalMovement, rigidBody.linearVelocity.y, 0);
    }

    private void CheckForAttack() {
        if (!Input.GetKeyDown(KeyCode.I)) {
            return;
        }
        
        if (Input.GetAxis("Horizontal") != 0) {
            forwardAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
        }
        else if (Input.GetAxis("Vertical") > 0) {
            upAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
        }
        else if (Input.GetAxis("Vertical") < 0) {
            downAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
        }
        else {
            neutralAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
        }

        playerState = PlayerState.Attacking;
        isAttacking = true;

        return;
    }
    
    private void CheckForAirAttack() {
        if (!Input.GetKeyDown(KeyCode.I)) {
            return;
        }
        
        if (Input.GetAxis("Horizontal") != 0) {
            fairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
            return;
        }
        
        if (Input.GetAxis("Vertical") > 0) {
            uairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
            return;
        }
        
        if (Input.GetAxis("Vertical") < 0) {
            dairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
            return;
        }

        nairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.All, true);
        return;
    }
}
