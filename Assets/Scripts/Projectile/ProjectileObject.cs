using System.Collections;
using UnityEngine;

public class ProjectileObject : MonoBehaviour
{
    [SerializeField] int damage = 10;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] ParticleSystem particleTrails;
    [SerializeField] string targetTag = "Enemy";
    [SerializeField] bool collideWithGround = true;

    bool destroyed = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if ((other.CompareTag(targetTag) || other.CompareTag("ProjCollidable")) && !destroyed && collideWithGround) 
        {
            Debug.Log(targetTag + " took " + damage + " damage.");
            other.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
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
