using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Magictower_Building : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("三张状态图")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    [Header("防御塔")]
    public GameObject[] tower;
    [Header("建造UI")]
    public GameObject buildingUI;
    [Header("金币不足UI")]
    public GameObject lackcoin;
    [Header("消耗金币")]
    public int coin;
    [Header("基座脚本(逐个拖入)")]
    public Towerbase[] towerbase;

    Image image;
    bool ishover = false;//悬停
    bool ispressed = false;

    private void OnEnable()
    {
        image = GetComponent<Image>();
        Time.timeScale = 0f;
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

        int idx = Towerbase.SelectedBase;                 // 点击时才读
        if (idx < 0 || idx >= towerbase.Length || idx >= tower.Length)
            return;                                       // 没选底座 / 数组没配好，直接退出

        if (Manager.Instance.coin >= coin)
        {
            Manager.Instance.coin -= coin;
            if (Coin.Instance != null) Coin.Instance.RefreshCoin();

            towerbase[idx].isBuilding = true;
            tower[idx].SetActive(true);

            Time.timeScale = 1f;
            buildingUI.SetActive(false);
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

