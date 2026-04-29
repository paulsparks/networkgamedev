using UnityEngine;
using Photon.Pun;

public class Hitbox : MonoBehaviour
{
    public EasyPeasyFirstPersonController.FirstPersonController player;
    public int health = 100;
    private PhotonView _photonView;

    void Start()
    {
        _photonView = GetComponentInParent<PhotonView>();
    }

    public void Damage(int damage)
    {
        _photonView.RPC("RPC_Damage", _photonView.Owner, damage);
        Debug.Log($"Hurting {_photonView.Owner}");
    }
}
