using System.IO;
using UnityEngine;
using TMPro;

public class Enemymoving : MonoBehaviour
{
    public Enemypath path;
    public float reachDistance = 0.2f;

    private Enemyattribute attr;
    private int index = 0;
    private bool arrived = false;
    private float baseScaleX;   // 记录原始缩放，避免反复翻转变形

    private bool paused;//暂停
    private void Awake()
    {
        attr=GetComponent<Enemyattribute>();
        baseScaleX = Mathf.Abs(transform.localScale.x);
    }
    private void OnEnable()
    {
        index = 0;
        arrived = false;

        if (path != null && path.waypoints.Count > 0 && path.waypoints[0] != null)
            transform.position = path.waypoints[0].position;
    }

    private void Start()
    {

        if (path != null && path.waypoints.Count > 0 && path.waypoints[0] != null) 
            transform.position = path.waypoints[0].position;
    }

    private void Update()
    {
        if (paused) 
            return;
        if (arrived || path == null || path.waypoints.Count == 0)
            return;

        Transform target = path.waypoints[index];
        if (target == null)//跳过空节点
        {
            Advance();
            return;
        }

        Vector2 dir = target.position - transform.position;

        if (dir.magnitude <= reachDistance)
        {
            Advance();
            return;
        }

        if (Mathf.Abs(dir.x) > 0.01f)//翻转
        {
            Vector3 s = transform.localScale;
            s.x = dir.x > 0 ? baseScaleX : -baseScaleX;
            transform.localScale = s;
        }


        transform.position = Vector2.MoveTowards(transform.position, target.position, attr.MoveSpeed * Time.deltaTime);


    }
    public void SetPaused(bool value)
    {
        paused = value;
    }
    private void Advance()
    {
        if (index >= path.waypoints.Count - 1) //到达最后一个节点
        { 
            arrived = true;
            return; 
        }
        index++;
    }
}