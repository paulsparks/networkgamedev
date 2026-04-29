using System;
using ExitGames.Client.Photon;
using ExitGames.Client.Photon.StructWrapping;
using Photon.Pun;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class RoomName : MonoBehaviourPunCallbacks
{
    private TextMeshProUGUI textMesh;
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        TextMeshProUGUI textMesh = GetComponent<TextMeshProUGUI>();
        this.textMesh = textMesh;

        UpdateRoomName();
    }

    public override void OnJoinedRoom()
    {
        UpdateRoomName();
    }
    public override void OnLeftRoom()
    {
        UpdateRoomName();
    }
    void UpdateRoomName()
    {
        string roomName = PhotonNetwork.InRoom ? PhotonNetwork.CurrentRoom.Name : "";
        textMesh.text = "Room Name: " + roomName;
    }
}
