using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Prize : MonoBehaviour
{
    [Header("停止多久切换主页面")]
    public float time;

    [Header("目标场景")]
    public string sceneName;
    private float timer;
    private void Update()
    {
        if (Time.timeScale != 1.0f)
            Time.timeScale = 1.0f;
        timer += Time.deltaTime;
        if(timer>=time)
        {
            ChangeScene();
        }
    }

    private void ChangeScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
