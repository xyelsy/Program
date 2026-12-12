using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [System.Serializable]
    public class SceneBGM
    {
        public string sceneName;    // 场景名，必须和 .unity 文件名完全一致
        public AudioClip clip;
    }

    [Header("每个场景对应的音乐")]
    public SceneBGM[] playlist;

    [Header("播放器")]
    public AudioSource bgm;
    public float volume = 0.5f;

    private readonly Dictionary<string, AudioClip> map = new Dictionary<string, AudioClip>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        foreach (SceneBGM e in playlist)
        {
            if (!string.IsNullOrEmpty(e.sceneName) && e.clip != null)
                map[e.sceneName] = e.clip;
        }
    }
    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);

        if (bgm != null)
            bgm.volume = volume;
    }

    public float GetVolume()
    {
        return volume;
    }
    private void Start()
    {
        // 第一个场景
        ApplyBGM(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyBGM(scene.name);
    }

    private void ApplyBGM(string sceneName)
    {
        // 这个场景配了音乐才切，没配就保持上一首
        if (!map.TryGetValue(sceneName, out AudioClip clip)) 
            return;

        Play(clip);
    }

    /// <summary>切换 BGM；同一首正在播则不打断</summary>
    public void Play(AudioClip clip)
    {
        if (clip == null || bgm == null) 
            return;

        if (bgm.clip == clip && bgm.isPlaying) 
            return;

        bgm.clip = clip;
        bgm.volume = volume;
        bgm.loop = true;
        bgm.Play();
    }
}