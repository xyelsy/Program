using Unity;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpeedUp : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("加速倍率")]
    public float speedup = 1.5f;

    [Header("正常/高亮")]
    public Sprite normal;
    public Sprite highlight;
    private bool isspeedup = false;
    private Image image;

    private void Start()
    {
        image = GetComponent<Image>();
    }
    private void Update()
    {
        if(Time.timeScale!=speedup)
        {
            isspeedup = false;
            Change();
        }

    }

    public void OnPointerEnter(PointerEventData eventdata)
    {
    }

    public void OnPointerExit(PointerEventData eventdata)
    {
    }
    public void OnPointerUp(PointerEventData eventdata)
    {
        isspeedup = !isspeedup;
        if(isspeedup)
        {
            Time.timeScale = speedup;
        }
        else
        {
            Time.timeScale = 1.0f;
        }
        Change();
    }
    public void OnPointerDown(PointerEventData eventdata)
    {
    }

    private void Change()
    {
        if (isspeedup)
        {
            image.sprite = highlight;
        }
        else
        {
            image.sprite = normal;
        }
    }




}
