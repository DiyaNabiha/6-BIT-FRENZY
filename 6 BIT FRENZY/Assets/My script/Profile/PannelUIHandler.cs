using UnityEngine;
using UnityEngine.UI;

public class PannelUIHandler : MonoBehaviour
{
    public Text playerNameText;
    public Text coinsText;

    void Start()
    {
        if (ProfileManager.Instance != null && ProfileManager.Instance.currentProfile != null)
        {
            playerNameText.text = "Player: " + ProfileManager.Instance.currentProfile.playerName;
            coinsText.text = "Coins: " + ProfileManager.Instance.currentProfile.coins;
        }
    }
}
