using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Enemyattribute : MonoBehaviour
{
    [Header("基础属性")]
    public int maxhealth;
    public int health;
    public float speed;
    [Header("血条脚本")]
    public HealthBar healthbar;
    [Header("死亡增加金币数量及UI")]
    public int dyingaddcoin;
    public GameObject coin;
    [Header("倒地音效")]
    public AudioClip fall;
    [Header("中途加血")]
    public bool canHeal;            
    public int healAmount = 20;       
    public float healStopTime = 2f;
    private float healCooldownTimer;
    [Header("免疫伤害")]
    public bool canimmunity = false;
    public int immunityamount;

    private bool isHealing;

    [Header("一击必杀")]
    public bool isBOSS = false;

    [Header("减速状态")]
    private float slowMultiplier = 1f;
   
    private float slowTimer;             // 剩余减速时间

    // [Header("自动获取的脚本")]
    private AudioSource audioSource;

    private Animator anim;
    private TextMeshProUGUI myText;
    private Collider2D col;//碰撞体，为了保证死亡动画播放时不再继续发射

    private float distance = 1.0f;

    private void Awake()
    {
        if(audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (anim==null)
            anim= GetComponent<Animator>();
        if(coin!=null)
            myText=coin.GetComponentInChildren<TextMeshProUGUI>(true);

        col = GetComponent<Collider2D>();
    }
    private void Update()
    {
        healCooldownTimer -= Time.deltaTime;
        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                slowMultiplier = 1f;
                slowTimer = 0f;
            }
        }

        if (canHeal && !isHealing && health > 0 && health < maxhealth * 0.6 && healCooldownTimer <= 0f) 
        {
            healCooldownTimer = 8.0f;
            StartCoroutine(HealRoutine());
        }

        if (Vector2.Distance(CrystalHealth.Instance.Point.position,transform.position)<=distance)
        {
            if (isBOSS)
                CrystalHealth.Instance.BossReach();
            else
                CrystalHealth.Instance.EnemyReach();

            if (col != null)
                col.enabled = false;

            var move = GetComponent<Enemymoving>();
            if (move != null)
                move.enabled = false;
            if (Enemypool.Instance != null)
            {
                Enemypool.Instance.Recycle(gameObject);
            }
            else
                Destroy(gameObject);

        }
    }

    private void OnEnable()
    {
        slowMultiplier = 1f; 
        slowTimer = 0f; 
        if (col != null) 
            col.enabled = true;

        isHealing = false;

        health = maxhealth;
        if (anim != null)
        {
            anim.SetBool("isDead", false);
            if (canHeal)
                anim.SetBool("isHeal", false);
            anim.Rebind();        // 状态机回到默认状态
            anim.Update(0f);      // 立刻结算一帧
        }
        if (coin!=null)
            coin.SetActive(false);
        if(healthbar!=null)
            healthbar.ChangeBar();

    }
    public void ChangeHealth(int amount)
    {
        if(canimmunity)
        {
            if (-amount <= immunityamount) 
            {
                return;
            }
        }
        if (health <= 0)
            return;
        health = Mathf.Clamp(health + amount, 0, maxhealth);
        if (healthbar!= null) 
            healthbar.ChangeBar();
        if(health<=0)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(fall);
            Die();
        }
    }
    private void Die()
    {
        if (coin != null) 
            coin.SetActive(true);
        if (myText != null) 
            myText.text = $"+{dyingaddcoin}";
        if (Manager.Instance != null) 
            Manager.Instance.coin += dyingaddcoin;
        if (Coin.Instance != null) 
            Coin.Instance.RefreshCoin();
        if (anim != null) 
            anim.SetBool("isDead", true);

        if (col != null) 
            col.enabled = false;

        var move = GetComponent<Enemymoving>();
        if (move != null) 
            move.enabled = false;
    }

    private System.Collections.IEnumerator HealRoutine()//加血协程
    {
        isHealing = true;

        var move = GetComponent<Enemymoving>();
        if (move != null) 
            move.SetPaused(true);

        if (anim != null)
            anim.SetBool("isHeal", true);

        yield return new WaitForSeconds(healStopTime);

        if (health <= 0)//停止时死亡
        {
            isHealing = false;
            yield break;
        }

        health = Mathf.Min(maxhealth, health + healAmount);
        if (healthbar != null) 
            healthbar.ChangeBar();

        if (move != null) 
            move.SetPaused(false);

        isHealing = false;
    }
    public void EnemyDead()
    {
        if(anim!=null)
            anim.SetBool("isDead", false);
        if (coin != null)
            coin.SetActive(false);
        if(Enemypool.Instance!=null)
        {
            Enemypool.Instance.Recycle(gameObject);
        }
        else
            Destroy(gameObject);
    }
    public void EnemyHeal()
    {
        if (anim != null)
            anim.SetBool("isHeal", false);
    }

    public void SlowDown(float amount, float duration)
    {
        float factor = Mathf.Clamp01(1f - amount);          

        slowMultiplier = Mathf.Min(slowMultiplier, factor); // 不叠加
        slowTimer = Mathf.Max(slowTimer, duration);         
    }
    public float MoveSpeed => speed * slowMultiplier;

}
