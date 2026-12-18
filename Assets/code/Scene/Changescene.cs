using UnityEngine;
using UnityEngine.SceneManagement;

public class Changescene : MonoBehaviour
{
    [Header("Ä¿±ê³¡¾°")]
    public string sceneName;

    public void ChangeScene()
    {
        SceneFade.LoadScene(sceneName);
    }
}
