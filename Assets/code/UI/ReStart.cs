using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ReStart : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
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

        SceneFade.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void OnPointerDown(PointerEventData eventdata)
    {
    }
}
