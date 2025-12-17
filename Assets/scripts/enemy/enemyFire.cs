using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
enum enemyState
{
    dead,
    attack,
    patrol
}
public class enemyFire : MonoBehaviour
{


    [SerializeField] GameObject drone;
    [SerializeField] public float health = 100f;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject muzzleFlashPrefab;
    


    [SerializeField] SceanManager sceanManager;


    public NavMeshAgent navMeshAgent;
    [SerializeField] private float Timer;
    Animator enemyAnimator;
    private float fireRange = 60f;
    [SerializeField] int bulletFireRate = 3;
    float fireRateTime = .3f;

    private float DistanceToDrone;

    private enemyState currentState;
    private bool isDead = false;

    void Awake()
    {


    }

    void Start()
    {

        sceanManager = GameObject.Find("SceanManager").GetComponent<SceanManager>();
        if (sceanManager != null)
        {
            sceanManager.UpdateEnemyCount(1);
        }



        drone = GameObject.FindWithTag("drone");
        currentState = enemyState.patrol;
        enemyAnimator = GetComponent<Animator>();

    }

    void Update()
    {
        // dead behavior
        IsDead();
        // getting distance of drone from enemy
        AttackingDrone();
        //patroling code
        Patroling();

    }

    void OnParticleCollision(GameObject other)
    {


        health -= 30f;

        if (health <= 0f && currentState != enemyState.dead)
        {
            Killing();
        }
    }


    // dead behavior
    private void IsDead()
    {

        if (currentState == enemyState.dead)
        {
            return;
        }
        else
        {
            if (health <= 0f)
            {
                Killing();

            }
        }

    }

    private void Killing()
    {
        currentState = enemyState.dead;
        enemyAnimator.SetFloat("state", 1f);
        navMeshAgent.isStopped = true;
        if (!isDead)
        {
            sceanManager.UpdateEnemyCount(-1);
            isDead = true;
        }
        Destroy(gameObject, 5f);

    }

    // patroling behavior
    private void Patroling()
    {
        if (currentState == enemyState.patrol)
        {

            if (Timer < 0)
            {
                Vector3 patrolPoint = new Vector3(Random.Range(-50, 50), 0, Random.Range(-50, 50));
                navMeshAgent.SetDestination(patrolPoint);
                enemyAnimator.SetFloat("state", .25f);
                Timer = 10f;
            }
            else
            {
                Timer -= Time.deltaTime;

            }
            float distance = Vector3.Distance(transform.position, navMeshAgent.destination);
            if (distance < 1f)
            {
                enemyAnimator.SetFloat("state", 0f);
            }
        }

    }

    // getting distance of drone from enemy
    private void AttackingDrone()
    {
        float DistanceToDrone = Vector3.Distance(transform.position, drone.transform.position);
        if (DistanceToDrone < fireRange)
        {
            currentState = enemyState.attack;
            Vector3 direction = drone.transform.position - transform.position;
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 2);
            enemyAnimator.SetFloat("state", .5f);
            // fire bullet code here
            if (fireRateTime <= 0f)
            {
                fireRateTime = 1f / bulletFireRate;
                FireBullet(direction);
            }
            fireRateTime -= Time.deltaTime;


        }
        else
        {
            if (currentState != enemyState.dead)
            {
                currentState = enemyState.patrol;
                enemyAnimator.SetFloat("state", .25f);
            }



        }

    }

    public void FireBullet(Vector3 direction)
    {
        GameObject bullet = Instantiate(bulletPrefab, muzzleFlashPrefab.transform.position, muzzleFlashPrefab.transform.rotation, this.transform);
        bullet.GetComponent<Rigidbody>().AddForce(direction.normalized * 800f);
        



    }
}
