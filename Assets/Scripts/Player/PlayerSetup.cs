using UnityEngine;
using Photon.Pun;

/// <summary>
/// Ajustes iniciales del prefab Player al instanciarse con Photon.
/// - Habilita la cámara y el controller solo para el jugador local.
/// - Deshabilita componentes no necesarios para remotos (AudioListener, Camera).
/// </summary>
[RequireComponent(typeof(PhotonView))]
public class PlayerSetup : MonoBehaviourPun
{
    public Camera fpsCamera;
    public GameObject bodyMeshThirdPerson;
    public Behaviour[] componentsToDisableForRemote;

    void Start()
    {
        if (!photonView.IsMine)
        {
            // Remote player: disable first-person camera and local-only scripts
            if (fpsCamera) fpsCamera.gameObject.SetActive(false);
            if (bodyMeshThirdPerson) bodyMeshThirdPerson.SetActive(true);
            foreach (var comp in componentsToDisableForRemote) comp.enabled = false;
        }
        else
        {
            // Local player
            if (bodyMeshThirdPerson) bodyMeshThirdPerson.SetActive(false);
        }
    }
}
