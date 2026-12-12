using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class Manager : MonoBehaviour
{
    [Header("场景基础道具")]
    public int coin;
    public int coinadd;//每秒
    private float timer;
    private float time;


    public static Manager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
        }
        Instance = this;

        coin = 0;
    }

    private void Update()
    {
        if (coin<0)
        {
            coin = 0;
            CoinUI();
        }
        timer -= Time.deltaTime;
        time += Time.deltaTime;
        if(timer<=0)
        {
            coin += coinadd;
            CoinUI();
            timer = 1;
        }
    }

    private void CoinUI()
    {
        Coin.Instance.RefreshCoin();
    }

}
