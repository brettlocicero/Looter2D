using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/Item/WeaponSO")]
public class WeaponSO : ItemSO
{
    [Header("Weapon Settings")]
    public Vector2Int damageRange;
    public float attackRate = 0.75f;
    public float knockback = 5f;

    [Header("Projectile Settings")]
    public ProjectileSO projectileSO;
    public float projectileForce = 1000f;

    [Header("VFX")]
    public AudioClip attackSound;
}
