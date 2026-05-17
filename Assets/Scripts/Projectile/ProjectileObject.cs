using System.Collections;
using UnityEngine;

public class ProjectileObject : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] ParticleSystem particleTrails;
    [SerializeField] string targetTag = "Enemy";
    [SerializeField] bool collideWithGround = true;

    WeaponSO weaponSO;
    bool destroyed = false;

    public void InitProjectile(WeaponSO weapon)
    {
        weaponSO = weapon;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if ((other.CompareTag(targetTag) || other.CompareTag("ProjCollidable")) && !destroyed && collideWithGround) 
        {
            int dmg = Random.Range(weaponSO.damageRange.x, weaponSO.damageRange.y);
            other.GetComponent<EnemyAI>().TakeDamage(dmg, weaponSO.knockback);
            DestroySelf(0f, 3f);
        }
    }

    public void DestroySelf(float killTime = 0f, float particleKillTime = 0f) 
    {
        StartCoroutine(Worker());
        IEnumerator Worker() 
        {
            yield return new WaitForSeconds(killTime);
        
            destroyed = true;
            if (spriteRenderer) spriteRenderer.enabled = false;
            if (TryGetComponent(out Rigidbody2D rb)) rb.linearVelocity = Vector3.zero;
            
            yield return new WaitForSeconds(particleKillTime);
            
            if (particleTrails) particleTrails.Stop();

            // Finally, destroy the gameObject itself after all particles have evaporated.
            Destroy(gameObject, particleKillTime);
        }
    }
}
