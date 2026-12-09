using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Skill : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("灰色时间条/冷却时间")]
    public Image grey;
    public float time;
    [Header("炸弹物体")]
    public GameObject boom;
    [Header("相机（留空自动用 Main Camera）")]
    public Camera cam;

    [Header("相机到物体的距离（2D 相机在 z=-10，填 10）")]
    public float zDistance = 10f;

    [Header("技能伤害")]
    public int skillDamage = 30;


    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }


    private bool ispressed;

    private float timer;
    private void Start()
    {
        timer = time;
        ispressed = false;
    }
    private void Update()
    {
        if(timer>=0f)
        {
            timer -= Time.deltaTime;
            grey.fillAmount = timer / time;
        }
        if (grey != null)
        {
            bool cooling = timer > 0f;
            if (grey.gameObject.activeSelf != cooling)
                grey.gameObject.SetActive(cooling);
        }
        if (ispressed)
        {
            Vector2 screen = Mouse.current.position.ReadValue();

            Vector3 world = cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, zDistance));

            world.z = boom.transform.position.z;    // 保持 z 不变
            boom.transform.position = world;

            if (Mouse.current.leftButton.wasPressedThisFrame)//一帧只炸一次
            {
                if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
                {
                    HitOneEnemy(world);
                }
            }
        }
    }
    public void OnPointerDown(PointerEventData eventdata) { }
    public void OnPointerUp(PointerEventData eventdata)
    {
        if (timer >= 0f)
            return;

        ispressed = !ispressed;
        if (ispressed)
            boom.SetActive(true);
        else
            boom.SetActive(false);

    }
    private void HitOneEnemy(Vector3 worldPos)
    {
        Collider2D[] hits = Physics2D.OverlapPointAll(worldPos);

        foreach (Collider2D h in hits)
        {
            if (!h.CompareTag("Enemy")) 
                continue;

            Enemyattribute enemy = h.GetComponent<Enemyattribute>();
            if (enemy == null) 
                continue;

            enemy.ChangeHealth(-skillDamage);

            // 炸到了
            ispressed = false;
            boom.SetActive(false);

            timer = time;
            if (grey != null)
            {
                grey.fillAmount = 1f;
                grey.gameObject.SetActive(true);
            }

            break;  
        }
    }
}
