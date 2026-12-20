
using UnityEngine;
using UnityEngine.InputSystem;


public class TowerLevelup : MonoBehaviour
{
    [Header("塔数据")]
    public TowerData data;
    [Header("升级UI画布")]
    public GameObject levelupUI;
    [Header("升级UI脚本")]
    public LevelUpUI levelUp;
    [Header("点击判定半径")]
    public float clickRadius = 1.2f;
    [Header("等级")]
    public int level = 0;//默认
    [Header("升级数值")]
    public int[] damage;
    public float[] attackspeed;
    public float[] slow;

    [SerializeField] Animator anim;
    [SerializeField] AnimatorOverrideController[] skins;
    private TowerAttack towerAttack;
    private TowerBullet towerBullet;
    private bool maxlevel=false;


    private bool isPressed = false;
    private void Start()
    {
        towerBullet = GetComponent<TowerBullet>();
        towerAttack = GetComponent<TowerAttack>();

        if (data != null)
        {
            towerAttack.damage = data.damage;
            towerAttack.slowAmount = data.slowAmount;
            towerAttack.slowDuration = data.slowDuration;

            towerBullet.bulletSpeed = data.bulletSpeed;
            towerBullet.interval = data.interval;
            towerBullet.isLaser = data.isLaser;
            towerBullet.laserDuration = data.laserDuration;
            towerBullet.laserWidth = data.laserWidth;
            towerBullet.laserLength = data.laserLength;
            towerBullet.laserLifeTime = data.laserLifeTime;
            towerBullet.laserHitRadius = data.laserHitRadius;
        }
    }

    private void FixedUpdate()
    {
        if (level == 2) 
        {
            anim.runtimeAnimatorController = skins[level-2];
            level = 0;

            towerAttack.damage += damage[0];
            towerAttack.slowAmount += slow[0];
            towerBullet.interval -= attackspeed[0];

            isPressed = false;
            levelupUI.SetActive(false);
        }
        if (level == 3)
        {
            anim.runtimeAnimatorController = skins[level - 2];
            level = 0;

            towerAttack.damage += damage[1];
            towerAttack.slowAmount += slow[1];
            towerBullet.interval -= attackspeed[1];

            isPressed = false;
            levelupUI.SetActive(false);

            maxlevel = true;
        }
    }
    private void Update()
    {
        if(!maxlevel)
        {
            if (Mouse.current == null)
                return;
            if (!Mouse.current.leftButton.wasPressedThisFrame)
                return;

            // 鼠标点转世界坐标
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());



            if (Vector2.Distance(mouse, transform.position) <= clickRadius)
            {
                if (!isPressed)
                {
                    isPressed = true;
                    levelupUI.SetActive(true);
                }
                else
                {
                    isPressed = false;
                    levelupUI.SetActive(false);
                }
            }
            else if (Vector2.Distance(mouse, transform.position) >= clickRadius + 2)
            {
                isPressed = false;
                levelupUI.SetActive(false);
            }
        }


    }


}
