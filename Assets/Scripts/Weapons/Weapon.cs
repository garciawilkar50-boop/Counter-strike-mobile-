using UnityEngine;
using Photon.Pun;

/// <summary>
/// Datos y lógica de un arma hitscan simple.
/// Configurar como ScriptableObject para múltiples armas (opcional).
/// </summary>
public class Weapon : MonoBehaviour
{
    [Header("Stats")]
    public string weaponName = "Rifle";
    public int damage = 30;
    public float fireRate = 0.12f;
    public int magazineSize = 30;
    public int ammoReserve = 90;
    public float range = 200f;
    public float recoil = 1f;
    public LayerMask hitMask;

    [Header("References")]
    public Transform muzzle;
    public ParticleSystem muzzleFlash;
    public GameObject impactPrefab;

    [HideInInspector] public int currentAmmo;
    private float lastFireTime = 0f;

    void Awake()
    {
        currentAmmo = magazineSize;
    }

    public bool CanFire()
    {
        return Time.time - lastFireTime >= fireRate && currentAmmo > 0;
    }

    public void Fire()
    {
        if (!CanFire()) return;
        lastFireTime = Time.time;
        currentAmmo--;
        if (muzzleFlash) muzzleFlash.Play();

        Ray r = new Ray(muzzle.position, muzzle.forward);
        if (Physics.Raycast(r, out RaycastHit hit, range, hitMask))
        {
            // Instanciar impacto local y notificar al objetivo si es jugador
            if (impactPrefab) PhotonNetwork.InstantiateSceneObject(impactPrefab.name, hit.point, Quaternion.LookRotation(hit.normal));
            var target = hit.collider.GetComponent<Photon.Pun.PhotonView>();
            if (target != null)
            {
                // Try to call damage RPC on owner
                target.RPC("RPC_TakeDamage", target.Owner, damage);
            }
        }
    }

    public void Reload()
    {
        int needed = magazineSize - currentAmmo;
        int taken = Mathf.Min(needed, ammoReserve);
        currentAmmo += taken;
        ammoReserve -= taken;
    }
}
