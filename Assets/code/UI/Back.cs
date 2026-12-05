using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Back : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("三张状态图")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    [Header("建造UI")]
    public GameObject buildingUI;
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
        buildingUI.SetActive(false);
        Time.timeScale = 1.0f;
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
