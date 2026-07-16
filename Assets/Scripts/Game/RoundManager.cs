using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using System.Collections;

/// <summary>
/// Maneja ciclo de rondas: tiempo, reinicio, intercambio de equipos a la mitad.
/// Utiliza Room.CustomProperties para estado global.
/// </summary>
public class RoundManager : MonoBehaviourPun
{
    public int roundTimeSeconds = 120;
    public int totalRounds = 30;
    private int currentRound = 0;
    private Coroutine roundCoroutine;

    void Start()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            // Initialize room props if not present
            if (PhotonNetwork.CurrentRoom.CustomProperties == null || !PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey("round"))
            {
                Hashtable props = new Hashtable { { "round", 0 }, { "phase", "waiting" } };
                PhotonNetwork.CurrentRoom.SetCustomProperties(props);
            }
        }
    }

    [PunRPC]
    public void RPC_StartRound()
    {
        if (roundCoroutine != null) StopCoroutine(roundCoroutine);
        roundCoroutine = StartCoroutine(RoundRoutine());
    }

    IEnumerator RoundRoutine()
    {
        currentRound = (int)PhotonNetwork.CurrentRoom.CustomProperties["round"] + 1;
        Hashtable props = new Hashtable { { "round", currentRound }, { "phase", "playing" } };
        PhotonNetwork.CurrentRoom.SetCustomProperties(props);
        // Reset players, spawn, give money via BuySystem, etc.
        yield return StartCoroutine(Countdown(roundTimeSeconds));
        // Round end (time)
        OnRoundEnd(false, "time");
    }

    IEnumerator Countdown(int seconds)
    {
        int t = seconds;
        while (t > 0)
        {
            // Update a room property for UI (optional)
            PhotonNetwork.CurrentRoom.SetCustomProperties(new Hashtable { { "round_timer", t } });
            yield return new WaitForSeconds(1f);
            t--;
        }
    }

    void OnRoundEnd(bool terroristsWin, string reason)
    {
        Hashtable props = new Hashtable { { "phase", "round_end" } };
        PhotonNetwork.CurrentRoom.SetCustomProperties(props);
        Debug.Log("Round ended: " + reason);
        // Award money, update scoreboard, start next round after short delay
        if (PhotonNetwork.IsMasterClient)
            StartCoroutine(NextRoundDelay());
    }

    IEnumerator NextRoundDelay()
    {
        yield return new WaitForSeconds(8f);
        if (PhotonNetwork.IsMasterClient)
            photonView.RPC("RPC_StartRound", RpcTarget.All);
    }
}
