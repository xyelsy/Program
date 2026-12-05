using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class LevelUpUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("三张状态图")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    [Header("塔升级脚本")]
    public TowerLevelup towerLevelup;
    [Header("需要金币")]
    public TextMeshProUGUI cointext;
    public int[] coin;
    [Header("金币不足UI")]
    public GameObject lackcoin;
    private int count = 0;
    Image image;
    bool ishover = false;//悬停
    bool ispressed = false;


    private void Awake()
    {
        cointext.text = coin[count].ToString();
        image = GetComponent<Image>();
        ApplySprite();
    }


    public void OnPointerEnter(PointerEventData eventdata)
    {
        ishover = true;
        ApplySprite();
        

    }

    public void OnPointerExit(PointerEventData eventdata)
    {
        ishover = false;
        ApplySprite();

    }
    public void OnPointerUp(PointerEventData eventdata)
    {
        ispressed = false;
        ApplySprite();

    }
    public void OnPointerDown(PointerEventData eventdata)
    {
        ispressed = true;
        ApplySprite();
        if (count >= coin.Length)
        {
            return;
        }
        

        if (Manager.Instance.coin >= coin[count])
        {
            Manager.Instance.coin-=coin[count];
            count++;
            towerLevelup.level = count + 1;
            Coin.Instance.RefreshCoin();
            if (count >= coin.Length)
            {
                return;
            }
            cointext.text = coin[count].ToString();

        }
        else
        {
            lackcoin.SetActive(true);
        }



    }

    private void ApplySprite()
    {
        Sprite s = normal;
        if (ispressed && ishover)
        {
            s = pressed;

        }
        else if (!ispressed && ishover)
        {
            s = hover;
        }
        else
        {
            s = normal;
        }
        image.sprite = s;
    }

}
