using UnityEngine;
using UnityEngine.UI;

public class Setting : MonoBehaviour
{
    [Header("“Ù¿÷“Ù¡øª¨∂ØÃı")]
    public Slider musicSlider;


    private void Start()
    {
        if (musicSlider == null) 
            return;

        musicSlider.minValue = 0f;
        musicSlider.maxValue = 1f;

        musicSlider.value = MusicManager.Instance != null ? MusicManager.Instance.GetVolume() : 0.5f;

        musicSlider.onValueChanged.AddListener(OnMusicChanged);
    }

    private void OnMusicChanged(float value)
    {
        if (MusicManager.Instance != null)
            MusicManager.Instance.SetVolume(value);
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(OnMusicChanged);
    }
}
