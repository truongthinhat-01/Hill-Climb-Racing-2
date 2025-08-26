using TMPro;
using UnityEngine;

public class CoinUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coinText;

    void Update()
    {
        if (coinText == null)
        {
            Debug.LogWarning("coinText chưa được gán trong Inspector!");
            return;
        }

        if (GameManager.instance != null)
        {
            coinText.text = "Coins: " + GameManager.instance.CoinCount.ToString();
        }
        else
        {
            Debug.LogWarning("GameManager.instance đang null!");
        }
    }
}
