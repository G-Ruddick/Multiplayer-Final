using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class CameraBehaviour : MonoBehaviour {
    [SerializeField] private GameObject camera;

    private void Update() {
        MoveCamera();
    }

    private void MoveCamera() {
        int numberOfPosiitions = 0;
        Vector3 newPosition = Vector3.zero;

        if (GameManager.instance.player_1  != null) {
            numberOfPosiitions++;
            newPosition += GameManager.instance.player_1.transform.position;
        }

        if (GameManager.instance.player_2  != null) {
            numberOfPosiitions++;
            newPosition += GameManager.instance.player_2.transform.position;
        }

        if (numberOfPosiitions != 0) {
            newPosition /= numberOfPosiitions;
        }

        camera.transform.position = new Vector3(newPosition.x, newPosition.y + 6, camera.transform.position.z);
    }
}
