using UnityEngine;
using Photon.Pun;
using System.Collections;

/// <summary>
/// Lógica básica de C4: plantado/desactivado, sincronización via RPC.
/// Colocar como prefab con PhotonView (observed = this script).
/// </summary>
public class Bomb : MonoBehaviourPun
{
    public float explodeDelay = 35f;
    public float defuseTime = 10f;
    private bool planted = false;
    private float plantedAt;

    [PunRPC]
    public void RPC_PlantBomb(Vector3 pos, int ownerActorNumber)
    {
        transform.position = pos;
        planted = true;
        plantedAt = Time.time;
        Debug.Log("Bomb planted by: " + ownerActorNumber);
        StartCoroutine(ExplosionTimer());
    }

    IEnumerator ExplosionTimer()
    {
        float remaining = explodeDelay;
        while (remaining > 0f)
        {
            // Update UI via room props or RPC
            photonView.RPC("RPC_UpdateBombTimer", RpcTarget.All, remaining);
            yield return new WaitForSeconds(1f);
            remaining -= 1f;
        }
        Explode();
    }

    [PunRPC]
    void RPC_UpdateBombTimer(float remaining)
    {
        // Hook to UI
    }

    public void TryDefuse(int playerActorNumber, bool hasKit)
    {
        if (!planted) return;
        StartCoroutine(DefuseRoutine(playerActorNumber, hasKit));
    }

    IEnumerator DefuseRoutine(int playerActorNumber, bool hasKit)
    {
        float time = hasKit ? defuseTime * 0.5f : defuseTime;
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            yield return null;
        }
        // success:
        photonView.RPC("RPC_Defused", RpcTarget.All, playerActorNumber);
    }

    [PunRPC]
    void RPC_Defused(int byActor)
    {
        planted = false;
        Debug.Log("Bomb defused by " + byActor);
        // Stop explosion coroutine if needed
        StopAllCoroutines();
        Destroy(gameObject);
    }

    void Explode()
    {
        Debug.Log("Bomb exploded");
        // Apply explosion damage within radius
        PhotonNetwork.Destroy(photonView);
    }
}
