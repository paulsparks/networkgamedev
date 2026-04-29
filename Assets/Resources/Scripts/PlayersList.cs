using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class PlayersList : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private GameObject playerCardPrefab;
    void Start()
    {
        UpdatePlayerList();
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdatePlayerList();
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdatePlayerList();
    }
    void UpdatePlayerList()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            GameObject playerCard = Instantiate(playerCardPrefab, transform);
            playerCard.GetComponent<PlayerCard>().SetText(player.NickName);
        }
    }
}
