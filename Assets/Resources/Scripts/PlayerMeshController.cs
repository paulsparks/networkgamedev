using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMeshController : MonoBehaviourPun
{
    [SerializeField]
    private List<SkinnedMeshRenderer> meshesToDisableInFirstPerson;
    [SerializeField]
    private SkinnedMeshRenderer arms;

    private void Awake()
    {
        if (photonView.IsMine || !PhotonNetwork.InRoom)
        {
            meshesToDisableInFirstPerson.ForEach((mesh) =>
            {
                mesh.enabled = false;
            });
            arms.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
