using UnityEngine;

public class BoomBlast : MonoBehaviour
{
    public ParticleSystem boomEffect;
    public float radius = 10f;          // 10 meters
    public float damage = 60f;
    public LayerMask damageableLayer;
    [SerializeField] AudioSource boomSound;

    void OnCollisionEnter(Collision collision)
    {
        Vector3 explosionPoint = collision.contacts[0].point;



        // Spawn VFX
        ParticleSystem particle = Instantiate(
            boomEffect,
            explosionPoint,
            Quaternion.identity
        );
        particle.transform.localScale = Vector3.one * 5;
        boomSound.Play();



        // Apply explosion damage
        EffectEnemy(explosionPoint);

        // Destroy bomb immediately
        Destroy(gameObject, 2f);
    }

    void EffectEnemy(Vector3 explosionPoint)
    {

        Collider[] hits = Physics.OverlapSphere(
            explosionPoint,
            radius,
         damageableLayer
        );



        foreach (Collider hit in hits)
        {
            enemyFire enemy = hit.GetComponent<enemyFire>();


            if (enemy != null)
            {
                hit.GetComponent<enemyFire>().health -= damage;

            }
        }
    }

}
