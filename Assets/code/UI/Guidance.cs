using UnityEngine;

public class Guidance : MonoBehaviour
{
    [Header("底图")]
    public GameObject back;
    [Header("图像/文本，依次拖入")]
    public GameObject[] image;
    public GameObject[] text;
    [Header("显示时间")]
    public float[] time;//确保图像和显示时间的长度一样
    private float timer;
    int count;
    private void Start()
    {
        count = 0;
    }
    private void Update()
    {
        timer += Time.deltaTime;
        if (count < time.Length && timer > time[count]) 
        {
            image[count].SetActive(true);
            back.SetActive(true);
            text[count].SetActive(true);
            Time.timeScale = 0f;
            count++;
        }
    }
    public void Closeback()
    {
        if (count > 0 && count <= image.Length && image[count - 1] != null)
        {
            image[count - 1].SetActive(false);
            back.SetActive(false);
            text[count-1].SetActive(false);
        }
        Time.timeScale = 1.0f;
    }
}
