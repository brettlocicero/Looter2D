using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileSO", menuName = "Scriptable Objects/ProjectileSO")]
public class ProjectileSO : ScriptableObject
{
    [Header("Projectile Settings")]
    public ProjectileObject projObj;
    public float projLife = 3f;
}
