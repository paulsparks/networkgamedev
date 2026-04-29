using Photon.Pun;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RoomSceneManager : MonoBehaviourPunCallbacks
{

    [SerializeField]
    private Button leaveButton;
    [SerializeField]
    private Button startGameButton;
    [SerializeField]
    private TextMeshProUGUI startGameDebugText;
    [SerializeField]
    private GameObject chatWindow;
    [SerializeField]
    private TextMeshProUGUI chatMessagePrefab;
    [SerializeField]
    private Button sendChatButton;
    [SerializeField]
    private TextMeshProUGUI chatInput;

    void Awake()
    {
        leaveButton.onClick.AddListener(() =>
        {
            if (PhotonNetwork.InRoom)
            {
                PhotonNetwork.LeaveRoom();
            }
        });
        sendChatButton.onClick.AddListener(() =>
        {
            photonView.RPC("AppendChatMessage", RpcTarget.AllBufferedViaServer, chatInput.text);
            chatInput.text = "";
        });
    }
    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("Scenes/Launcher");
    }
    [PunRPC]
    void AppendChatMessage(string msg, PhotonMessageInfo info)
    {
        TextMeshProUGUI message = Instantiate(chatMessagePrefab, chatWindow.transform);
        message.text = info.Sender.NickName + ": " + msg;
    }
    [PunRPC]
    void AppendServerChatMessage(string msg, PhotonMessageInfo info)
    {
        if (!info.Sender.IsMasterClient) return;
        TextMeshProUGUI message = Instantiate(chatMessagePrefab, chatWindow.transform);
        message.text = "SERVER: " + msg;
    }
}
