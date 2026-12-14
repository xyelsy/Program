using UnityEngine;

public class Map : MonoBehaviour
{
    [Header("目前关卡解锁数目")]
    public static int level = 0;

    [Header("每个关卡的 UI")]
    public GameObject[] levelUI;

    private void Start()
    {
        Refresh();
    }

    /// <summary>根据 level 刷新关卡图标的显示</summary>
    public void Refresh()
    {
        if (levelUI == null || levelUI.Length == 0) 
            return;

        int unlocked = Mathf.Clamp(level + 1, 0, levelUI.Length);

        for (int i = 0; i < levelUI.Length; i++)
        {
            if (levelUI[i] == null) 
                continue;

            // 已解锁的亮，未解锁的隐藏
            levelUI[i].SetActive(i < unlocked);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        level = 0;
    }
}