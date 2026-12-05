using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image red;
    private Enemyattribute enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<Enemyattribute>(); 
    }

    public void ChangeBar()
    {
        if (enemy == null || red == null) return;
        red.fillAmount = (float)enemy.health / enemy.maxhealth;
    }
}