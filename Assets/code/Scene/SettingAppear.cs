using UnityEngine;
using UnityEngine.InputSystem;

public class SettingAppear : MonoBehaviour
{

    [Header("…Ë÷√“≥√Ê")]
    public GameObject panel;
    public bool issetting = false;

    private void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.escapeKey.wasReleasedThisFrame)
        {
            issetting = !issetting;
            panel.SetActive(issetting);
            if (issetting)
                Time.timeScale = 0f;
            else
                Time.timeScale = 1f;
        }

    }
}
