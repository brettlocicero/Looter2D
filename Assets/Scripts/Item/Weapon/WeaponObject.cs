using UnityEngine;

public class WeaponObject : ItemObject
{
    [Header("WeaponObject Settings")]
    [SerializeField] WeaponSO weaponSO;
    [SerializeField] Transform fireSpot;
    
    [Header("FX")]
    [SerializeField] Animation anim;
    [SerializeField] AnimationClip attackAnim;
    [SerializeField] AudioSource fireAudio;
    [SerializeField] ParticleSystem castParticles;
    float counter = 0f;

    protected override void Update() 
    {
        base.Update();
        AttackHandler();
    }
    
    void AttackHandler() 
    {
        counter += Time.deltaTime;
        if (InputManager.Inputs.Player.Attack.IsPressed() && counter >= weaponSO.attackRate)
            Attack();
    }
    
    void Attack() 
    {
        anim.Rewind(attackAnim.name);
        anim.Play(attackAnim.name);
        fireAudio.pitch = Random.Range(0.9f, 1.1f);
        fireAudio.PlayOneShot(weaponSO.attackSound);
        
        SpawnProjectile();
        
        counter = 0f;
    }
    
    void SpawnProjectile() 
    {
        ProjectileObject projObj = Instantiate(weaponSO.projectileSO.projObj, fireSpot.position, fireSpot.rotation);
        projObj.InitProjectile(weaponSO);
        
        projObj.GetComponent<Rigidbody2D>().AddForce(lookDir.normalized * weaponSO.projectileForce);
        projObj.DestroySelf(weaponSO.projectileSO.projLife, weaponSO.projectileSO.projLife);
    }
}
