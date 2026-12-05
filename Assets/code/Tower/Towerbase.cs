using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Towerbase : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("三张状态图")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    [Header("建造UI")]
    public GameObject buildingUI;
    [Header("我是第几个底座")]
    public int num;
    public bool isBuilding = false;
    public static int SelectedBase = -1;
    Image image;
    bool ishover = false;//悬停
    bool ispressed = false;

    private void Awake()
    {
        image = GetComponent<Image>();
        ApplySprite();
    }


    public void OnPointerEnter(PointerEventData eventdata)
    {
        if(!isBuilding)
        {
            ishover = true;
            ApplySprite();
        }

    }

    public void OnPointerExit(PointerEventData eventdata)
    {
        if(!isBuilding)
        {
            ishover = false;
            ApplySprite();
        }

    }
    public void OnPointerUp(PointerEventData eventdata)
    {
        if(!isBuilding)
        {
            ispressed = false;
            ApplySprite();
        }

    }
    public void OnPointerDown(PointerEventData eventdata)
    {
        if(!isBuilding)
        {
            ispressed = true;
            ApplySprite();
            SelectedBase = num - 1;
            buildingUI.SetActive(true);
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
