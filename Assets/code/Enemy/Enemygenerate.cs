using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemygenerate : MonoBehaviour
{
    [Header("生成时间点")]
    public float[] generatetime;

    [Header("每个时间点生成哪种敌人（0=第一种，1=第二种）")]
    public int[] enemyType;

    [Header("每个时间点走哪条路线（0=Path，1=Path2…）")]
    public int[] enemyPath;

    [Header("波次倒计时开始时间")]
    public float[] wavestarttime;

    [Header("波次倒计时时长")]
    public float[] wavelasttime;

    [Header("通关界面（结束宝箱）")]
    public GameObject endPanel;
    private bool ended;
    private float time;
    private int index1;
    private int index2;

    private void Start()
    {
        time = 0;
        index1 = 0;
        index2 = 0;
        ended = false;

    }
    private void Update()
    {
        if (Enemypool.Instance == null)
            return;

        time += Time.deltaTime;

        // 生成敌人 一次处理完所有到期的时间点
        while (index1 < generatetime.Length && time >= generatetime[index1])
        {
            int type = 0;
            if (enemyType != null && index1 < enemyType.Length)
                type = enemyType[index1];

            int pathIndex = 0;
            if (enemyPath != null && index1 < enemyPath.Length)
                pathIndex = enemyPath[index1];

            Enemypool.Instance.Spawn(type, pathIndex);
            index1++;
        }
        // 波次倒计时
        if (index2 < wavestarttime.Length && index2 < wavelasttime.Length && time >= wavestarttime[index2]) 
        {
            Enemypool.Instance.timer = wavelasttime[index2];
            index2++;
        }

        if (!ended && index1 >= generatetime.Length && !Enemypool.Instance.HasActiveEnemy() && (CrystalHealth.Instance == null || !CrystalHealth.Instance.isDead)) 
        {
            ended = true;
            if (endPanel != null)
                endPanel.SetActive(true);
        }
    }
}
