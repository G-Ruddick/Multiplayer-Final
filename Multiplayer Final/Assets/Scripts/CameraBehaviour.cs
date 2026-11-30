using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour {
    [SerializeField] private GameObject camera;

    private void Update() {
        MoveCamera();
    }

    private void MoveCamera() {
        Vector3 player_1Position = GameManager.instance.player_1.transform.position;
        Vector3 player_2Position = GameManager.instance.player_2.transform.position;
        
        Vector3 newPosition = (player_1Position + player_2Position) / 2;

        camera.transform.position = new Vector3(newPosition.x, newPosition.y + 6, camera.transform.position.z);
    }
}
