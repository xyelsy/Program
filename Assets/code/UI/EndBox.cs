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

    [Header("这是第几关（1 开始）")]
    public int levelNumber = 1;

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

        // 打通第 N 关 → 至少应解锁到 N（Map.level 存的是"最高已解锁索引"）
        int next = Mathf.Max(Map.level, levelNumber);
        next = Mathf.Min(next, 5);          // 最多到索引 5（第 6 关）

        if (next > Map.level)
        {
            Map.level = next;
            Account.SaveLevel(Map.level);
        }

        prize.SetActive(true);
        gameObject.SetActive(false);

    }

}
