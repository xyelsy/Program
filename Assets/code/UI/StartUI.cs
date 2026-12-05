using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StartUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("三张状态图")]
    public Sprite normal;
    public Sprite hover;
    public Sprite pressed;
    Image image;
    bool ishover=false;//悬停
    bool ispressed=false;
    public Changescene changescene;//切换场景
    [Header("拖动到开始时的音效")]
    public AudioClip audio;
    private AudioSource audioSource;

    private void Awake()
    {
        image = GetComponent<Image>();
        audioSource= GetComponent<AudioSource>();
        ApplySprite();
    }


    public void OnPointerEnter(PointerEventData eventdata)
    {
        ishover= true;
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
        ApplySprite();
        gameObject.SetActive(false);
        changescene.ChangeScene();
    }
    public void OnPointerDown(PointerEventData eventdata)
    {
        ispressed = true;
        ApplySprite();
    }

    private void ApplySprite()
    {
        Sprite s = normal;
        if(ispressed&&ishover)
        {
            s = pressed;

        }
        else if(!ispressed&&ishover)
        {
            s= hover;
        }
        else
        {
            s = normal;
        }
        image.sprite = s;
    }
}
