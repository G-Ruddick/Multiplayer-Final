using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : NetworkBehaviour {
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject joinLobbyMenu;
    [SerializeField] private GameObject waitinglobbyMenu;

    [Header("Main Menu")]
    [SerializeField] private Button createLobbyButton;
    [SerializeField] private Button joinLobbyButton;
    [SerializeField] private InputField playerNameInputField;
    
    // [Header("Join Lobby Menu")]
    
    // [Header("Main Menu")]

    void Start() {
        
    }

    void Update() {
        
    }

    private void OnLobbyJoin() {

    }

    public void JoinLobby() {

    }

    public void CreateLobby() {
        
    }
}
