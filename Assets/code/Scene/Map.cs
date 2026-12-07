using UnityEngine;

public class Map : MonoBehaviour
{
    [Header("目前关卡解锁数目")]
    public static int level = 0;
    [Header("拖入每个关卡的UI")]
    public GameObject[] levelUI;

    private void Start()
    {

        int unlocked = Mathf.Clamp(level + 1, 0, levelUI.Length);

        for (int i = 0; i < unlocked; i++)
        {
            levelUI[i].SetActive(true);
        }
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        level = 0;
    }

}
