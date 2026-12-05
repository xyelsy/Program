using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemygenerate : MonoBehaviour
{
    [Header("生成时间点")]
    public float[] generatetime;

    [Header("每个时间点生成哪种敌人（0=第一种，1=第二种）")]
    public int[] enemyType;

    [Header("波次倒计时开始时间")]
    public float[] wavestarttime;

    [Header("波次倒计时时长")]
    public float[] wavelasttime;
    private float time;
    private int index1;
    private int index2;

    private void Start()
    {
        time = 0;
        index1 = 0;
        index2 = 0;

    }
    private void Update()
    {
        if (Enemypool.Instance == null)
            return;

        time += Time.deltaTime;

        // ① 生成敌人：一次处理完所有到期的时间点
        while (index1 < generatetime.Length && time >= generatetime[index1])
        {
            int type = 0;
            if (enemyType != null && index1 < enemyType.Length)
                type = enemyType[index1];

            Enemypool.Instance.Spawn(type);
            index1++;
        }

        // ② 波次倒计时
        if (index2 < wavestarttime.Length && index2 < wavelasttime.Length && time >= wavestarttime[index2]) 
        {
            Enemypool.Instance.timer = wavelasttime[index2];
            index2++;
        }
    }
}
