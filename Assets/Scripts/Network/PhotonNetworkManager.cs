using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;

/// <summary>
/// Conecta con Photon y gestiona entrada al lobby/room.
/// Agregar este script a un GameObject persistente (e.g., NetworkManager) en MainMenu y Lobby.
/// </summary>
public class PhotonNetworkManager : MonoBehaviourPunCallbacks
{
    public static PhotonNetworkManager Instance { get; private set; }
    public string gameVersion = "1.0";
    public byte maxPlayersPerRoom = 10;

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
        PhotonNetwork.AutomaticallySyncScene = true;
    }

    void Start()
    {
        Connect();
    }

    public void Connect()
    {
        if (!PhotonNetwork.IsConnected)
        {
            PhotonNetwork.GameVersion = gameVersion;
            PhotonNetwork.ConnectUsingSettings();
        }
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("[Photon] Connected to Master");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("[Photon] Joined Lobby");
    }

    public void CreateOrJoinRoom(string roomName)
    {
        RoomOptions options = new RoomOptions { MaxPlayers = maxPlayersPerRoom, IsVisible = true, IsOpen = true };
        PhotonNetwork.JoinOrCreateRoom(roomName, options, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("[Photon] Joined Room: " + PhotonNetwork.CurrentRoom.Name);
        // Host/leader will load Dust2 (Photon will sync all clients if Autom. Sync Scene = true)
        if (PhotonNetwork.IsMasterClient)
        {
            // Ensure scene is Dust2 (change as needed)
            PhotonNetwork.LoadLevel("Dust2");
        }
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarning("[Photon] Disconnected: " + cause);
    }
}
