using UnityEngine;
using Photon.Pun;
using System.Collections.Generic;

/// <summary>
/// Maneja spawns por equipo. Colocar empty GameObjects en la escena con tags o asignarlos desde editor.
/// </summary>
public class SpawnManager : MonoBehaviour
{
    public Transform[] teamTSpawns;
    public Transform[] teamCTSpawns;

    public Vector3 GetSpawnForTeam(string team)
    {
        Transform[] arr = team == "T" ? teamTSpawns : teamCTSpawns;
        if (arr == null || arr.Length == 0) return Vector3.zero;
        int idx = Random.Range(0, arr.Length);
        return arr[idx].position;
    }

    public void SpawnLocalPlayer(GameObject playerPrefab, string team)
    {
        Vector3 pos = GetSpawnForTeam(team);
        PhotonNetwork.Instantiate(playerPrefab.name, pos, Quaternion.identity);
    }
}
