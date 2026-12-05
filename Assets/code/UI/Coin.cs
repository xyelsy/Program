using UnityEngine;
using TMPro;

public class Coin : MonoBehaviour
{
    public static Coin Instance { get; private set; }
    public TextMeshProUGUI cointext;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    private void Start()
    {
        RefreshCoin();
    }
    public void RefreshCoin()
    {
        cointext.text = Manager.Instance.coin.ToString();
    }
}
