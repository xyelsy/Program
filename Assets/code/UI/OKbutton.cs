using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class OKbutton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Guidance½Å±¾")]
    public Guidance guidance;
    [Header("ÈýÕÅ×´Ì¬Í¼")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    Image image;
    bool ishover = false;//ÐüÍ£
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
        gameObject.SetActive(false);
        if (guidance == null)
            return;
        guidance.Closeback();
        Time.timeScale = 1.0f;

    }
    public void OnPointerDown(PointerEventData eventdata)
    {
        ispressed = true;
        ApplySprite();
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