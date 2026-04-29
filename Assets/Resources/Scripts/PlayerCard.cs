using TMPro;
using UnityEngine;

public class PlayerCard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerName;

    public void SetText(string text)
    {
        playerName.text = text;
    }
}
