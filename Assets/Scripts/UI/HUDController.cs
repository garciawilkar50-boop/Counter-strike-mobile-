using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla elementos del HUD: salud/armadura/munición/dinero.
/// Asociar referencias UI en la escena.
/// </summary>
public class HUDController : MonoBehaviour
{
    public Text healthText;
    public Text armorText;
    public Text ammoText;
    public Text moneyText;

    private PlayerStats stats;
    private Weapon currentWeapon;

    void Start()
    {
        // buscar player local
        var localPlayer = GameObject.FindWithTag("Player");
        if (localPlayer)
        {
            stats = localPlayer.GetComponent<PlayerStats>();
            var wm = localPlayer.GetComponent<WeaponManager>();
            if (wm != null && wm.weapons.Length > 0) currentWeapon = wm.weapons[0];
        }
    }

    void Update()
    {
        if (stats != null)
        {
            healthText.text = stats.health.ToString();
            armorText.text = stats.armor.ToString();
        }
        if (currentWeapon != null)
        {
            ammoText.text = $"{currentWeapon.currentAmmo} / {currentWeapon.ammoReserve}";
        }
        moneyText.text = BuySystem.GetMoney().ToString();
    }
}
