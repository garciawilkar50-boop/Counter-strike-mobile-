using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon;

/// <summary>
/// Sistema de compra simple que usa CustomProperties para almacenar dinero del jugador.
/// UI en la sala de buy (start of round) deberá llamar BuyWeapon.
/// </summary>
public class BuySystem : MonoBehaviourPun
{
    public int startingMoney = 800;
    public void GiveStartingMoney()
    {
        Hashtable props = new Hashtable() { { "money", startingMoney } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
    }

    public bool CanAfford(int cost)
    {
        if (!PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("money")) return false;
        int money = (int)PhotonNetwork.LocalPlayer.CustomProperties["money"];
        return money >= cost;
    }

    public bool BuyWeapon(string weaponId, int cost)
    {
        if (!CanAfford(cost)) return false;
        int money = (int)PhotonNetwork.LocalPlayer.CustomProperties["money"];
        money -= cost;
        Hashtable props = new Hashtable() { { "money", money } };
        PhotonNetwork.LocalPlayer.SetCustomProperties(props);
        Debug.Log($"Comprado {weaponId}. Dinero restante: {money}");
        // TODO: instanciar/activar arma en WeaponManager del jugador local
        return true;
    }

    public static int GetMoney()
    {
        if (!PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("money")) return 0;
        return (int)PhotonNetwork.LocalPlayer.CustomProperties["money"];
    }
}
