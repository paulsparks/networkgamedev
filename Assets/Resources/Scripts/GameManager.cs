using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;
using Photon.Realtime;
using System.Collections.Generic;
using System.Linq;

public class GameManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private GameObject playerPrefab;

    // A dictionary from player ActorNumber to alive status
    private readonly Dictionary<int, bool> _alivePlayerMap = new();

    public void SetPlayerDead(int actorNumber)
    {
        _alivePlayerMap[actorNumber] = false;
        CheckGameOver();
    }

    public override void OnLeftRoom()
    {
        SceneManager.LoadScene(0);
    }

    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    public void LoadArena(string levelName)
    {
        if (!PhotonNetwork.IsMasterClient) return;
        PhotonNetwork.LoadLevel(levelName);
    }

    private void Start()
    {
        _alivePlayerMap.Clear();
    }

    // Fires when first joining a room (from lobby)
    public override void OnJoinedRoom()
    {
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            _alivePlayerMap[player.ActorNumber] = true;
        }

        // Handle direct scene entry
        if (SceneManager.GetActiveScene().name == "Main")
        {
            PhotonNetwork.Instantiate(playerPrefab.name, new Vector3(0f, 0.5f, 0f), Quaternion.identity, 0);
        }
    }

    new void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    new void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log($"OnSceneLoaded: {scene.name}");
        _alivePlayerMap.Clear();
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            _alivePlayerMap[player.ActorNumber] = true;
        }

        if (scene.name == "Main")
        {
            if (playerPrefab == null)
            {
                Debug.LogError("playerPrefab is null on this client!");
                return;
            }
            PhotonNetwork.Instantiate(playerPrefab.name, new Vector3(0f, 0.5f, 0f), Quaternion.identity, 0);
            Debug.Log($"Instantiated {playerPrefab.name}");
        }
    }

    public override void OnPlayerEnteredRoom(Player player)
    {
        _alivePlayerMap[player.ActorNumber] = true;
    }

    public override void OnPlayerLeftRoom(Player player)
    {
        _alivePlayerMap.Remove(player.ActorNumber);
        CheckGameOver();
    }

    public void CheckGameOver()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        if (_alivePlayerMap.Count(kvp => kvp.Value) <= 1)
        {
            Debug.Log("Game Over!");
            LoadArena("Room");
            // photonView.RPC("AppendServerChatMessage", RpcTarget.AllBufferedViaServer, $"{PhotonNetwork.CurrentRoom.GetPlayer(_alivePlayerMap.First(kvp => kvp.Value).Key)} wins!");
        }
    }
}
