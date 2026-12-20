using System.Collections.Generic;
using System.IO;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Enemypool : MonoBehaviour
{
    public static Enemypool Instance { get; private set; }

    [Header("敌人预制体（0=第一种，1=第二种…）")]
    public GameObject[] enemyPrefabs;

    [Header("每种预创建几个")]
    public int prewarm = 5;

    [Header("生成位置（路径起点）")]
    public Transform firstpoint;

    [Header("敌人要走的路径")]
    public Enemypath[] paths;

    [Header("下一波倒计时UI")]
    public GameObject nextwaveUI;
    public TextMeshProUGUI nextwavetext;

    [HideInInspector] public float timer;

    private List<GameObject>[] pool;        //每种敌人一个池
    private int spawnTotal;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        pool = new List<GameObject>[enemyPrefabs.Length];

        for (int t = 0; t < enemyPrefabs.Length; t++)
        {
            pool[t] = new List<GameObject>();
            for (int i = 0; i < prewarm; i++)
                pool[t].Add(CreateEnemy(t));
        }
    }

    private GameObject CreateEnemy(int type)
    {
        GameObject go = Instantiate(enemyPrefabs[type], transform);
        go.SetActive(false);
        return go;
    }

    public GameObject Spawn(int type, int pathIndex)
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) 
            return null;

        if (type < 0 || type >= enemyPrefabs.Length)
            type = 0;                       // 类型填错了就退回第一种

        if (paths == null || paths.Length == 0) 
            return null;
        if (pathIndex < 0 || pathIndex >= paths.Length) 
            pathIndex = 0;

        spawnTotal++;

        foreach (GameObject g in pool[type])
        {
            if (!g.activeSelf)
            {
                Activate(g, pathIndex);
                return g;
            }
        }

        GameObject go = CreateEnemy(type);
        pool[type].Add(go);
        Activate(go, pathIndex);
        return go;
    }

    // 兼容旧代码：不传类型 = 第一种
    public GameObject Spawn(int type) => Spawn(type, 0);
    public GameObject Spawn() => Spawn(0, 0);
    private void Activate(GameObject go, int pathIndex)
    {
        Enemymoving move = go.GetComponent<Enemymoving>();

        if (move != null && paths != null && paths.Length > 0)
        {
            move.path = paths[pathIndex];

            if (move.path != null && move.path.waypoints.Count > 0 && move.path.waypoints[0] != null)
                go.transform.position = move.path.waypoints[0].position;
            else if (firstpoint != null)
                go.transform.position = firstpoint.position;

            move.enabled = true;
        }

        go.SetActive(true);
    }

    public void Recycle(GameObject go)
    {
        go.SetActive(false);
    }

    public bool HasActiveEnemy()
    {
        if (pool == null) 
            return false;

        foreach (var list in pool)
        {
            foreach (GameObject g in list)
            {
                if (g != null && g.activeSelf)
                    return true;
            }
        }
        return false;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        bool show = timer > 0f;
        if (nextwaveUI != null) 
            nextwaveUI.SetActive(show);
        if (show && nextwavetext != null)
            nextwavetext.text = $"The next wave of enemies: {timer:F1} s";
    }
}