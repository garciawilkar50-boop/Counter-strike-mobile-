using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon;

/// <summary>
/// Vida/armadura simples sincronizadas por RPCs / CustomProperties.
/// </summary>
public class PlayerStats : MonoBehaviourPun
{
    public int maxHealth = 100;
    public int maxArmor = 100;
    [HideInInspector] public int health;
    [HideInInspector] public int armor;

    void Start()
    {
        health = maxHealth;
        armor = 0;
    }

    [PunRPC]
    public void RPC_TakeDamage(int amount, int attackerActor = -1)
    {
        int damageToHP = amount;
        if (armor > 0)
        {
            int absorbed = Mathf.Min(armor, amount / 2);
            armor -= absorbed;
            damageToHP -= absorbed;
        }

        health -= damageToHP;
        if (health <= 0) Die(attackerActor);
    }

    void Die(int attackerActor)
    {
        // respawn logic or ragdoll
        Debug.Log($"{photonView.Owner.NickName} died (by {attackerActor})");
        if (photonView.IsMine)
        {
            // Disable player controls, show respawn UI, notify RoundManager
        }
    }
}
