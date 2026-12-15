using System;
using System.Drawing;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CrystalHealth : MonoBehaviour
{
    public static CrystalHealth Instance { get; private set; }

    [Header("不同血量图标")]
    public Sprite[] sprite;
    [Header("失败画布/切换场景/等待时间")]
    public GameObject failure;
    public string scene = "Map";
    public float time = 5;
    public Transform Point { get; private set; }

    private int index = 0;
    private SpriteRenderer sr;
    private CrystalAnim anim;
    private float timer = -1;
    [HideInInspector] public bool isDead = false;
    private void Update()
    {
        if(timer>=0)
        {
            timer -= Time.deltaTime;
        }
        if (isDead && timer < 0) 
        {
            SceneManager.LoadScene(scene);
        }
    }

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

    public void BossReach()
    {
        if (isDead) 
            return;

        if (sprite != null && sprite.Length > 0)
        {
            index = sprite.Length - 1;
            sr.sprite = sprite[index];
        }

        if (anim != null)
            anim.Hurt();

        GameOver();
    }

    public void NextHealth()
    {
        if (sprite == null || sprite.Length == 0) 
            return;

        index++;
        if (index >= sprite.Length) index = sprite.Length - 1;   

        sr.sprite = sprite[index];

        if (index >= sprite.Length - 1 && !isDead) 
            GameOver();
    }

    private void GameOver()
    {
        failure.SetActive(true);
        timer = time;
        isDead= true;
    }
}