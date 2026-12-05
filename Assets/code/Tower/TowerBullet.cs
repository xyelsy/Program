using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TowerBullet : MonoBehaviour
{
    [Header("子弹")]
    public GameObject bullet;
    public float bulletSpeed = 8f;
    public float interval = 1f;

    [Header("爆炸（爆炸图）")]
    public Sprite[] boomFrames;
    public float boomFrameTime = 0.1f;

    [Header("伤害脚本")]
    public TowerAttack towerAttack;
    [Header("塔攻击时的音效")]
    public AudioClip audio;
    private AudioSource audioSource;

    private float timer;
    private Animator anim;
    private readonly List<GameObject> pool = new List<GameObject>();
    private void Start()
    {
        anim=GetComponent<Animator>();
        audioSource=GetComponent<AudioSource>();
    }

    private readonly List<Transform> enemies = new List<Transform>();   // 范围里的敌人

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        if (!enemies.Contains(other.transform))//去重，防止出现两个相同transfrom
            enemies.Add(other.transform);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        enemies.Remove(other.transform);
    }

    private void Update()
    {
        if (bullet == null) return;

        // 清理已经死掉/被回收的敌人
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null)
                enemies.RemoveAt(i);
        }

        if (enemies.Count == 0) return;

        timer -= Time.deltaTime;
        if (timer > 0f) return;

        timer = interval;
        Fire(enemies[0]);         
    }
    private void Fire(Transform t)
    {
        GameObject go = GetBullet();

        go.transform.position = bullet.transform.position;
        Vector3 dir = t.position - go.transform.position;
        go.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        StartCoroutine(Fly(go, t));
    }

    private GameObject GetBullet()
    {
        foreach (GameObject g in pool)
        {
            if (!g.activeSelf)
            {
                Reuse(g);
                return g;
            }
        }

        GameObject go = Instantiate(bullet, bullet.transform.position, Quaternion.identity);
        pool.Add(go);
        Reuse(go);
        return go;
    }

    private void Reuse(GameObject go)
    {
        go.SetActive(true);
        go.transform.position = bullet.transform.position;

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        SpriteRenderer templateSr = bullet.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = true;
            if (templateSr != null) 
                sr.sprite = templateSr.sprite;   // 恢复成子弹图
        }
    }

    private IEnumerator Fly(GameObject go, Transform t)
    {
        anim.SetBool("isAttack", true);
        if (audioSource != null)
            audioSource.PlayOneShot(audio);
        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();

        while (true)
        {
            if (t == null || !t.gameObject.activeInHierarchy)
            {
                go.SetActive(false);
                yield break;
            }

            Vector3 dir = t.position - go.transform.position;
            float step = bulletSpeed * Time.deltaTime;

            if (dir.magnitude <= step)          // 命中
            {
                
                Enemyattribute enemy = t.GetComponent<Enemyattribute>();
                if (towerAttack != null && enemy != null)
                    towerAttack.HitEnemy(enemy);

                // 逐帧换图播放爆炸
                for (int i = 0; i < boomFrames.Length; i++)
                {
                    if (sr != null) 
                        sr.sprite = boomFrames[i];
                    yield return new WaitForSeconds(boomFrameTime);
                }

                go.SetActive(false);            // 播完回收
                yield break;
            }

            go.transform.position += dir.normalized * step;
            yield return null;
        }
    }
    public void ChangeAnim()//动画结尾调用
    {
        anim.SetBool("isAttack", false);
    }
}