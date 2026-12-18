using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SettingAppear : MonoBehaviour
{

    [Header("设置页面")]
    public GameObject panel;
    public bool issetting = false;
    [Header("建造页面")]
    public GameObject building;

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
            else if (building == null || !building.activeSelf) 
                Time.timeScale = 1f;
            else 
                Time.timeScale = 0f;
        }

    }
}
