using UnityEngine;
using Photon.Pun;

/// <summary>
/// Manager simple que contiene armas del jugador y controla el fire.
/// Se espera que el prefab Player tenga varias armas como hijos.
/// </summary>
public class WeaponManager : MonoBehaviourPun
{
    public Weapon[] weapons;
    private int currentIndex = 0;

    void Start()
    {
        SelectWeapon(0);
    }

    public void SelectWeapon(int index)
    {
        currentIndex = Mathf.Clamp(index, 0, weapons.Length - 1);
        for (int i = 0; i < weapons.Length; i++)
            weapons[i].gameObject.SetActive(i == currentIndex);
    }

    public void NextWeapon() { SelectWeapon((currentIndex + 1) % weapons.Length); }
    public void PrevWeapon() { SelectWeapon((currentIndex - 1 + weapons.Length) % weapons.Length); }

    public void PrimaryFire()
    {
        var w = weapons[currentIndex];
        if (w != null)
        {
            // For networked fire: only local player triggers raycast and calls RPC/damage.
            if (photonView.IsMine)
            {
                w.Fire();
                // Optionally sync muzzle flash via RPC
                photonView.RPC("RPC_PlayMuzzle", RpcTarget.OthersBuffered, currentIndex);
            }
        }
    }

    [PunRPC]
    void RPC_PlayMuzzle(int weaponIndex)
    {
        if (weaponIndex >= 0 && weaponIndex < weapons.Length && weapons[weaponIndex].muzzleFlash != null)
            weapons[weaponIndex].muzzleFlash.Play();
    }
}
