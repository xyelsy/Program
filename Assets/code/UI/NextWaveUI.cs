using UnityEngine;

public class NextWaveUI : MonoBehaviour
{
    [Header("拖入不同的UI")]
    public GameObject[] nextUI;

    [Header("出现时间/持续时间/哪个(从0开始)")]
    public float[] appeartime;
    public float[] lasttime;
    public int[] num;

    private float timer;
    private bool[] show;          // 每个 UI 当前该不该显示

    private void Start()
    {
        timer = 0f;
        show = new bool[nextUI.Length];
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (appeartime.Length != num.Length || lasttime.Length != num.Length)
            return;

        for (int u = 0; u < show.Length; u++)
            show[u] = false;

        for (int k = 0; k < num.Length; k++)
        {
            float begin = appeartime[k];
            float end = appeartime[k] + lasttime[k];

            if (timer >= begin && timer < end)
            {
                int u = num[k];
                if (u >= 0 && u < show.Length)
                    show[u] = true;
            }
        }

        for (int u = 0; u < nextUI.Length; u++)
        {
            if (nextUI[u] != null)
                nextUI[u].SetActive(show[u]);
        }
    }
}