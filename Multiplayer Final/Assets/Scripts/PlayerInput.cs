using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public enum PlayerState {Idle, Walking, Dashing, Jumping, FastFall, Attacking, Arial, Stunned, Blocking, DropShield};

public class PlayerInput : MonoBehaviourPun {
    public Transform enemyPlayerPosition;

    [SerializeField] private PlayerState playerState = PlayerState.Idle;
    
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

    [HideInInspector] public bool canMove;
    [HideInInspector] public bool healthyShield;
    private bool isDashing;


    [Header("Components")]
    [SerializeField] private Rigidbody rigidBody;
    [SerializeField] private GameObject shield;
    [SerializeField] private Material playerMaterial;
    [SerializeField] private Material enemyMaterial;

    private void Start() {
        rigidBody.useGravity = false;

        if (!photonView.IsMine) {
            ChangePlayerMaterial();
            rigidBody.isKinematic = true;
            Destroy(this);
            return;
        }

        canMove = true;
        healthyShield = true;
        isDashing = false;
        shield.SetActive(false);
        playerState = PlayerState.Idle;

        GetEnemyTransform();
    }

    private void FixedUpdate() {
        rigidBody.AddForce(Vector3.down * gravityAcceleration, ForceMode.Acceleration);
    }

    private void Update() {
        // Debug.Log(playerState);

        PlayCurrentState();

        FlipPlayer();
    }

    private void ChangePlayerMaterial() {
        GetComponent<Renderer>().material = enemyMaterial;
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers) {
            Material[] materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++) {
                if (materials[i] == playerMaterial) {
                    materials[i] = enemyMaterial;
                }
            }

            renderer.sharedMaterials = materials;
        }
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
        if (enemyPlayerPosition == null || !canMove) {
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

            case PlayerState.Arial:
                ArialState();
                break;

            case PlayerState.Stunned:
                StunnedState();
                break;

            case PlayerState.Blocking:
                BlockingState();
                break;
          
            case PlayerState.Dashing:
                DashingState();
                break;
            
            default:
                break;
        }
    }

    private void IdleState() {
        if (rigidBody.linearVelocity.y != 0) {
            playerState = PlayerState.Jumping;
        }

        CheckForAttack();

        if (Input.GetKeyDown(KeyCode.Space)) {
            rigidBody.linearVelocity += Vector3.up * jumpSpeed;
            playerState = PlayerState.Jumping;
            return;
        }
        if (Input.GetAxis("Horizontal") != 0) {
            playerState = PlayerState.Walking;
            return;
        }
        if (Input.GetKey(KeyCode.P) && healthyShield) {
            shield.SetActive(true);
            photonView.RPC("SetShieldEnabled", RpcTarget.Others, true);
            playerState = PlayerState.Blocking;
            return;
        }

        if (Input.GetKey(KeyCode.O) && !isDashing) {
            playerState = PlayerState.Dashing;
            return;
        }

    }

    private void WalkingState() {
        CheckForAttack();
        MovePlayerHorizontally();
        
        if (Input.GetKeyDown(KeyCode.Space)) {
            rigidBody.linearVelocity += Vector3.up * jumpSpeed;
            playerState = PlayerState.Jumping;
            return;
        }

        if (rigidBody.linearVelocity == Vector3.zero) {
            playerState = PlayerState.Idle;
            return;
        }

        if (Input.GetKey(KeyCode.P) && healthyShield) {
            shield.SetActive(true);
            photonView.RPC("SetShieldEnabled", RpcTarget.Others, true);
            playerState = PlayerState.Blocking;
            return;
        }
        
        if (Input.GetKey(KeyCode.O) && !isDashing) {
            playerState = PlayerState.Dashing;
            return;
        }
    }

    private async void DashingState() {
        if (isDashing) {
            return;
        }

        isDashing = true;
        int direction = Input.GetAxis("Horizontal") >= 0 ? 1 : -1;
        rigidBody.linearVelocity = Vector3.right * direction * moveSpeed * 2.75f;
        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.x, -45 * direction);

        await Awaitable.WaitForSecondsAsync(0.1f);

        if (playerState != PlayerState.Stunned) {
            playerState = PlayerState.Idle;
            transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.x, 0);
        }

        await Awaitable.WaitForSecondsAsync(0.4f);
        isDashing = false;
    }
    
    private void JumpingState() {
        CheckForAirAttack();
        MovePlayerHorizontally();

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.S)) {
            rigidBody.linearVelocity = Vector3.down * jumpSpeed * 1.25f;
            playerState = PlayerState.FastFall;
            return;
        }

        if (Input.GetKey(KeyCode.O) && !isDashing) {
            playerState = PlayerState.Dashing;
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
        if (canMove) {
            MovePlayerHorizontally();
            return;
        }

        rigidBody.linearVelocity = Vector3.up * rigidBody.linearVelocity.y;
    }
    
    private void ArialState() {
        if (rigidBody.linearVelocity.y == 0) {
            if (fairAttack.gameObject.activeSelf) {
                fairAttack.CancelAnimationAndMove();
            }
            
            else if (uairAttack.gameObject.activeSelf) {
                uairAttack.CancelAnimationAndMove();
            }
            
            else if (nairAttack.gameObject.activeSelf) {
                nairAttack.CancelAnimationAndMove();
            }
            
            else if (dairAttack.gameObject.activeSelf) {
                dairAttack.CancelAnimationAndMove();
            }

            playerState = PlayerState.Idle;
            return;
        }

        if (canMove) {
            MovePlayerHorizontally();
            return;
        }

        rigidBody.linearVelocity = Vector3.up * rigidBody.linearVelocity.y;
    }

    private void StunnedState() {
        float horizontalMovement = Input.GetAxis("Horizontal") * moveSpeed / 2;
        rigidBody.linearVelocity = new Vector3(horizontalMovement, rigidBody.linearVelocity.y, 0);
    }

    private void BlockingState() {
        if (!healthyShield) {
            playerState = PlayerState.Idle;
            return;
        }

        rigidBody.linearVelocity = Vector3.zero;

        if (!Input.GetKey(KeyCode.P)) {
            playerState = PlayerState.DropShield;
            DropShield();
        }
    }

    private async void DropShield() {
        shield.SetActive(false);
        photonView.RPC("SetShieldEnabled", RpcTarget.Others, false);

        await Awaitable.WaitForSecondsAsync(0.15f);
        if (playerState != PlayerState.Stunned) {
            playerState = PlayerState.Idle;
        }
    }

    private void MovePlayerHorizontally() {
        float horizontalMovement = Input.GetAxis("Horizontal") * moveSpeed;
        rigidBody.linearVelocity = new Vector3(horizontalMovement, rigidBody.linearVelocity.y, 0);
    }

    private void CheckForAttack() {
        if (!Input.GetKeyDown(KeyCode.I)) {
            return;
        }
        
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)) {
            forwardAttack.SetGameObjectActive(true);
            forwardAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }
        else if (Input.GetKey(KeyCode.W)) {
            upAttack.SetGameObjectActive(true);
            upAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }
        else if (Input.GetKey(KeyCode.S)) {
            downAttack.SetGameObjectActive(true);
            downAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }
        else {
            neutralAttack.SetGameObjectActive(true);
            neutralAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }

        playerState = PlayerState.Attacking;
        return;
    }
    
    private void CheckForAirAttack() {
        if (!Input.GetKeyDown(KeyCode.I)) {
            return;
        }
        
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)) {
            fairAttack.SetGameObjectActive(true);
            fairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }
        else if (Input.GetKey(KeyCode.W)) {
            uairAttack.SetGameObjectActive(true);
            uairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }
        else if (Input.GetKey(KeyCode.S)) {
            dairAttack.SetGameObjectActive(true);
            dairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }
        else {
            nairAttack.SetGameObjectActive(true);
            nairAttack.photonView.RPC("SetGameObjectActive", RpcTarget.Others, true);
        }

        playerState = PlayerState.Attacking;
        return;
    }

    public void SetPlayerAsStunned(bool value) {
        if (value) {
            playerState = PlayerState.Stunned;
            transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.x, 45);
            return;
        }

        playerState = PlayerState.Idle;
        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.x, 0);
    }

    public bool CheckIfStunned() {
        if (playerState == PlayerState.Stunned) {
            return true;
        }

        return false;
    }
}
