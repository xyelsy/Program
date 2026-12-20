using UnityEngine;

[CreateAssetMenu(fileName = "TowerData", menuName = "Ëþ·À/TowerData")]
public class TowerData : ScriptableObject
{
    [Header("¹¥»÷")]
    public int damage = 10;
    public float slowAmount = 0f;
    public float slowDuration = 0f;

    [Header("×Óµ¯")]
    public float bulletSpeed = 8f;
    public float interval = 1f;
    public bool isLaser = false;
    public float laserDuration = 0.15f;
    public float laserWidth = 0.12f;
    public float laserLength = 1f;
    public float laserLifeTime = 1f;
    public float laserHitRadius = 0.2f;
}