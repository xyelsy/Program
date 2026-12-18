using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>全局场景淡入淡出：自动创建，不用在每个场景里放物体</summary>
public class SceneFade : MonoBehaviour
{
    public static float FadeDuration = 0.6f;   // 每次淡入/淡出的时长（秒）

    private static SceneFade instance;
    private static bool loadingSelf;           // 是否是本脚本发起的加载

    private Image overlay;
    private bool isFading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        if (instance != null) return;

        GameObject go = new GameObject("SceneFade");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<SceneFade>();
    }

    private void Awake()
    {
        // 全屏黑色遮罩
        GameObject canvasGo = new GameObject("FadeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);

        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        GameObject imgGo = new GameObject("FadeImage", typeof(Image));
        imgGo.transform.SetParent(canvasGo.transform, false);
        overlay = imgGo.GetComponent<Image>();
        overlay.color = new Color(0f, 0f, 0f, 1f);
        overlay.raycastTarget = true;          // 淡出时挡住点击，防连点

        RectTransform rt = overlay.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 外部脚本直接 SceneManager.LoadScene 时，也能黑屏淡入
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (loadingSelf) return;

        overlay.color = new Color(0f, 0f, 0f, 1f);
        StartCoroutine(FadeRoutine(0f));
    }

    /// <summary>带淡入淡出的切场景</summary>
    public static void LoadScene(string sceneName)
    {
        if (instance == null)
        {
            SceneManager.LoadScene(sceneName);
            return;
        }
        if (instance.isFading) return;         // 防止连点

        instance.StartCoroutine(instance.LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        isFading = true;
        yield return FadeRoutine(1f);          // 淡出到全黑

        Time.timeScale = 1f;                   // 防止新场景停留在暂停状态
        loadingSelf = true;
        yield return SceneManager.LoadSceneAsync(sceneName);
        loadingSelf = false;

        yield return null;                     // 等新场景 Start 跑完
        yield return FadeRoutine(0f);          // 从黑淡入

        isFading = false;
    }

    // targetAlpha：0 = 透明，1 = 全黑
    private IEnumerator FadeRoutine(float targetAlpha)
    {
        float startAlpha = overlay.color.a;
        float t = 0f;

        while (t < FadeDuration)
        {
            t += Time.unscaledDeltaTime;       // 不受 timeScale 影响
            float a = Mathf.Lerp(startAlpha, targetAlpha, t / FadeDuration);
            overlay.color = new Color(0f, 0f, 0f, a);
            yield return null;
        }

        overlay.color = new Color(0f, 0f, 0f, targetAlpha);
        overlay.raycastTarget = targetAlpha > 0.01f;  // 淡入后不再挡点击
    }
}