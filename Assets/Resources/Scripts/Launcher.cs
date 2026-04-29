using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using WebSocketSharp;

public class Launcher : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private byte maxPlayersPerRoom = 4;
    [SerializeField]
    private TextMeshProUGUI roomNameInput;
    [SerializeField]
    private TextMeshProUGUI usernameInput;
    [SerializeField]
    private Button createButton;
    [SerializeField]
    private Button joinButton;
    [SerializeField]
    private TextMeshProUGUI roomList;

    readonly string gameVersion = "1";


    void Awake()
    {
        PhotonNetwork.AutomaticallySyncScene = true;

        createButton.enabled = false;
        joinButton.enabled = false;

        createButton.onClick.AddListener(() =>
        {
            if (roomNameInput.text.IsNullOrEmpty())
            {
                return;
            }

            PhotonNetwork.NickName = usernameInput.text;
            PhotonNetwork.CreateRoom(roomNameInput.text, new RoomOptions { MaxPlayers = maxPlayersPerRoom });
        });

        joinButton.onClick.AddListener(() =>
        {
            if (roomNameInput.text.IsNullOrEmpty())
            {
                return;
            }

            PhotonNetwork.NickName = usernameInput.text;
            PhotonNetwork.JoinRoom(roomNameInput.text);
        });
    }

    void Start()
    {
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.GameVersion = gameVersion;
    }

    public override void OnConnectedToMaster()
    {
        createButton.enabled = true;
        joinButton.enabled = true;
        PhotonNetwork.JoinLobby();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        IEnumerable<string> roomNames = roomList.Select(room => room.Name);

        this.roomList.text = string.Join(", ", roomNames);
    }

    public override void OnJoinedRoom()
    {
        SceneManager.LoadScene("Scenes/Room");
    }
}
