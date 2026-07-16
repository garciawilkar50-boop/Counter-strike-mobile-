using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;
using ExitGames.Client.Photon;

/// <summary>
/// Control simple del lobby: crear sala, unirse, seleccionar equipo y marcar listo.
/// Adjuntar a la escena Lobby.
/// </summary>
public class GameLobbyManager : MonoBehaviourPunCallbacks
{
    [Header("UI")]
    public InputField roomInput;
    public Button createButton;
    public Button joinButton;
    public Button readyButton;
    public Text statusText;
    public Button teamTButton;
    public Button teamCTButton;

    private string selectedTeam = "Spectator"; // "T" or "CT"

    void Start()
    {
        createButton.onClick.AddListener(() => CreateRoom());
        joinButton.onClick.AddListener(() => JoinRoom());
        readyButton.onClick.AddListener(() => ToggleReady());
        teamTButton.onClick.AddListener(() => SelectTeam("T"));
        teamCTButton.onClick.AddListener(() => SelectTeam("CT"));
        statusText.text = "Connecting...";
    }

    void Update()
    {
        if (PhotonNetwork.InRoom)
        {
            statusText.text = "In room: " + PhotonNetwork.CurrentRoom.Name + $" ({PhotonNetwork.CurrentRoom.PlayerCount}/{PhotonNetwork.CurrentRoom.MaxPlayers})";
        }
    }

    public void CreateRoom()
    {
        string rn = string.IsNullOrEmpty(roomInput.text) ? "Room" + Random.Range(1000, 9999) : roomInput.text;
        PhotonNetworkManager.Instance.CreateOrJoinRoom(rn);
    }

    public void JoinRoom()
    {
        string rn = string.IsNullOrEmpty(roomInput.text) ? "" : roomInput.text;
        if (!string.IsNullOrEmpty(rn)) PhotonNetworkManager.Instance.CreateOrJoinRoom(rn);
    }

    public void SelectTeam(string team)
    {
        selectedTeam = team;
        Hashtable props = new Hashtable() { { "team", team } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        Debug.Log("Selected team: " + team);
    }

    public void ToggleReady()
    {
        bool isReady = PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("ready") &&
                       (bool)PhotonNetwork.LocalPlayer.CustomProperties["ready"];
        Hashtable props = new Hashtable() { { "ready", !isReady } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
    }
}
