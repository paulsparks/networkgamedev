using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class HealthBar : MonoBehaviourPun, IInRoomCallbacks
{
    private const string HEALTH_KEY = "HP";

    private int _health = 100;
    private RectTransform _transform;
    public GameManager gameManager;

    void Awake()
    {
        _transform = GetComponent<RectTransform>();

        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnEnable()
    {
        PhotonNetwork.AddCallbackTarget(this);
    }

    void OnDisable()
    {
        PhotonNetwork.RemoveCallbackTarget(this);
    }

    public void Hurt(int amount)
    {
        Debug.Log("HURT CALLED HERE. THIS SHOULD ONLY HAPPEN FOR THE VICTIM.");
        if (!photonView.IsMine) return;

        _health = Mathf.Max(0, _health - amount);
        UpdateWidth();
        SyncHealthToNetwork();
    }

    private void SyncHealthToNetwork()
    {
        Hashtable props = new()
        {
            { HEALTH_KEY, _health }
        };
        photonView.Owner.SetCustomProperties(props);
    }

    private void UpdateWidth()
    {
        _transform.sizeDelta = new Vector2(_health / 100f, _transform.sizeDelta.y);
    }

    public void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
    {
        if (!changedProps.TryGetValue(HEALTH_KEY, out object value)) return;
        if (targetPlayer != photonView.Owner) return;

        _health = (int)value;
        UpdateWidth();

        if (PhotonNetwork.IsMasterClient && _health <= 0)
        {
            gameManager.SetPlayerDead(targetPlayer.ActorNumber);
        }
    }

    public void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged) { }
    public void OnPlayerEnteredRoom(Player newPlayer) { }
    public void OnPlayerLeftRoom(Player otherPlayer) { }
    public void OnMasterClientSwitched(Player newMasterClient) { }
}
