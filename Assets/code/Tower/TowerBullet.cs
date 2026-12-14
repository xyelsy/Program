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
    [Header("激光模式")]
    public bool isLaser;         
    public float laserDuration = 0.15f;   // 光束停留时间
    public float laserWidth = 0.12f;      // 光束粗细
    public float laserLength = 1f;     //一小段的长度
    public float laserLifeTime = 1f;  // 命中后继续飞多久
    public float laserHitRadius = 0.15f;   // 判定粗细（比线宽略大一点）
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
        if (!other.CompareTag("Enemy")) 
            return;

        if (!enemies.Contains(other.transform))//去重，防止出现两个相同transfrom
            enemies.Add(other.transform);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) 
            return;

        enemies.Remove(other.transform);
    }

    private void Update()
    {
        if (bullet == null) 
            return;

        // 清理已经死掉/被回收的敌人
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null)
                enemies.RemoveAt(i);
        }

        if (enemies.Count == 0) 
            return;

        timer -= Time.deltaTime;
        if (timer > 0f) 
            return;

        timer = interval;
        Fire(enemies[0]);         
    }
    private void Fire(Transform t)
    {
        GameObject go = GetBullet();

        if (isLaser)//激光塔逻辑
        {
            StartCoroutine(FlyLaser(go, t));
            return;
        }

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

        LineRenderer line = go.GetComponent<LineRenderer>();//激光塔
        if (line != null)
        {
            line.enabled = true;
            line.useWorldSpace = true;
            line.startWidth = laserWidth;
            line.endWidth = laserWidth;
            line.startColor = new Color(0.35f, 0.85f, 1f, 0.15f);   
            line.endColor = new Color(0.75f, 0.95f, 1f, 1f);      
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

    private IEnumerator FlyLaser(GameObject go, Transform t)
    {
        LineRenderer line = go.GetComponent<LineRenderer>();
        if (line == null) 
        { 
            go.SetActive(false); 
            yield break; 
        }

        Vector3 head = bullet.transform.position;
        Vector3 dir = (t.position - head).normalized;   // 发射时定死方向

        line.useWorldSpace = true;
        line.startWidth = laserWidth;
        line.endWidth = laserWidth;

        if (anim != null) anim.SetBool("isAttack", true);
        if (audioSource != null) audioSource.PlayOneShot(audio);

        // 记录已经打过的敌人，避免同一只被打多次
        HashSet<Enemyattribute> damaged = new HashSet<Enemyattribute>();

        float totalDistance = bulletSpeed * laserLifeTime;   // 总共飞多远
        float travelled = 0f;

        while (travelled < totalDistance)
        {
            float step = bulletSpeed * Time.deltaTime;

            // ★ 每帧扫一遍光束覆盖的区域
            CheckHits(head, dir, step, damaged);

            head += dir * step;
            travelled += step;

            DrawBeam(line, head, dir);
            yield return null;
        }

        go.SetActive(false);
    }

    private void CheckHits(Vector3 head, Vector3 dir, float step, HashSet<Enemyattribute> damaged)
    {
        // 光束的尾巴 → 头部，就是这一帧要扫的范围
        Vector3 tail = head - dir * laserLength;
        float distance = laserLength + step;      // 多扫一步，防止高速漏检

        RaycastHit2D[] hits = Physics2D.CircleCastAll(tail, laserHitRadius, dir, distance);

        foreach (RaycastHit2D h in hits)
        {
            if (h.collider == null) 
                continue;
            if (!h.collider.CompareTag("Enemy")) 
                continue;

            Enemyattribute enemy = h.collider.GetComponent<Enemyattribute>();
            if (enemy == null) 
                continue;
            if (damaged.Contains(enemy)) 
                continue;   // 这只已经打过了

            damaged.Add(enemy);
            Hit(enemy);                              // 造成伤害
        }
    }
    private void DrawBeam(LineRenderer line, Vector3 head, Vector3 dir)
    {
        line.SetPosition(0, head - dir * laserLength);   // 尾巴
        line.SetPosition(1, head);                       // 头部
    }

    private void Hit(Enemyattribute enemy)
    {
        if (enemy == null) return;

        if (towerAttack != null)
            towerAttack.HitEnemy(enemy);

        // 以后加灼烧、减速、特效都写这里
    }
    public void ChangeAnim()//动画结尾调用
    {
        anim.SetBool("isAttack", false);
    }
}