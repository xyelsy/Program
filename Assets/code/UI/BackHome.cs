using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class BackHome : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public void OnPointerEnter(PointerEventData eventdata)
    {
    }

    public void OnPointerExit(PointerEventData eventdata)
    {
    }
    public void OnPointerUp(PointerEventData eventdata)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Enter");
    }
    public void OnPointerDown(PointerEventData eventdata)
    {
    }


}
