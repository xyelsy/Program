using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndBox : MonoBehaviour
{
    [Header("±¦Ïä´ò¿ª8Ö¡¶¯»­")]
    public Sprite[] image;
    [Header("Í¼Æ¬¼ä¸ô")]
    public float frameInterval;
    [Header("½±Àø")]
    public GameObject prize;

    private Image sr;
    private void Awake()
    {
        sr=GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (image == null || image.Length == 0) 
            return;

        StartCoroutine(PlayFrames());
    }
    
    private IEnumerator PlayFrames()
    {

        for (int i = 0; i < image.Length; i++)
        {
            sr.sprite = image[i];
            yield return new WaitForSecondsRealtime(frameInterval);
        }
        Map.level++;
        prize.SetActive(true);
        gameObject.SetActive(false);

    }

}
