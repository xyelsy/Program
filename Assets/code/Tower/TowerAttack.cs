using UnityEngine;

public class TowerAttack : MonoBehaviour
{

    [Header("数值")]
    public int damage;
    [Header("标签")]
    public string targetTag;
    [Header("减速")]
    public float slowAmount;  
    public float slowDuration;   

    public void HitEnemy(Enemyattribute enemy)
    {
        if (enemy == null)
            return;
        else
            enemy.ChangeHealth(-damage);
        if (slowAmount > 0f)
            enemy.SlowDown(slowAmount, slowDuration);
    }

}
