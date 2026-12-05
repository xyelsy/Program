using System;
using System.Drawing;
using UnityEngine;

public class CrystalHealth : MonoBehaviour
{
    public static CrystalHealth Instance { get; private set; }

    [Header("不同血量图标")]
    public Sprite[] sprite;
    public Transform Point { get; private set; }

    private int index = 0;
    private SpriteRenderer sr;
    private CrystalAnim anim;
    [HideInInspector] public bool isDead = false;

    private void Awake()
    {
        Instance = this;

        Point = transform.parent != null ? transform.parent : transform;
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponentInParent<CrystalAnim>();
    }

    private void Start()
    {
        if (sr != null && sprite != null && sprite.Length > 0)
            sr.sprite = sprite[0];
    }

    public void EnemyReach()
    {
        if (anim != null) 
            anim.Hurt();
        NextHealth();
    }

    public void NextHealth()
    {
        if (sprite == null || sprite.Length == 0) 
            return;

        index++;
        if (index >= sprite.Length) index = sprite.Length - 1;   

        sr.sprite = sprite[index];

        if (index >= sprite.Length - 1)
            GameOver();
    }

    private void GameOver()
    {
        Time.timeScale = 0f;
        isDead= true;
        // 待写
    }
}