using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class SettingUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("三张状态图")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    Image image;
    bool ishover = false;//悬停
    bool ispressed = false;
    [Header("拖动到开始时的音效")]
    public AudioClip audio;
    [Header("设置页面")]
    public GameObject settingUI;
    private AudioSource audioSource;

    private void Awake()
    {
        image = GetComponent<Image>();
        audioSource = GetComponent<AudioSource>();
        ApplySprite();
    }


    public void OnPointerEnter(PointerEventData eventdata)
    {
        ishover = true;
        if (audioSource != null)
            audioSource.PlayOneShot(audio);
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
        settingUI.SetActive(true);
        ApplySprite();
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
