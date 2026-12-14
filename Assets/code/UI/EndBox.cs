using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EndBox : MonoBehaviour
{
    [Header("宝箱打开8帧动画")]
    public Sprite[] image;
    [Header("图片间隔")]
    public float frameInterval;
    [Header("奖励")]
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
        int next = Mathf.Min(Map.level + 1, 5);   // 防止重复打 加进度
        if (next > Map.level)
        {
            Map.level = next;
            Account.SaveLevel(Map.level);
        }
        prize.SetActive(true);
        gameObject.SetActive(false);

    }

}
