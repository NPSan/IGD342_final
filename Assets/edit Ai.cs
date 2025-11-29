using UnityEngine;
using UnityEngine.AI;

public class editAi : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Follow Settings")]
    public float followDistance = 5f;   // ระยะหยุดตาม
    public float maxDistanceFromPlayer = 12f;  // ถ้า Player ห่างเกินนี้ → รีบตามกลับมา
    public float walkSpeed = 2f;        // ความเร็วเดิน
    public float runSpeed = 4f;         // ความเร็ววิ่งเมื่ออยู่ไกลมาก

    [Header("Combat Settings")]
    public float attackRange = 3f;
    public float findEnemyRadius = 10f;

    [Header("Health Settings")]
    public int maxHealth = 100;
    public int health;
    public float regenRate = 2f;

    private NavMeshAgent agent;
    private bool isFollowerActive = false;
    private GameObject currentTarget;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = maxHealth;
        agent.speed = walkSpeed;
    }

    public void ActivateFollower()
    {
        isFollowerActive = true;
    }

    void Update()
    {
        if (!isFollowerActive) return;

        RegenHealth();
        FindEnemy();
        FollowOrFight();
        CheckDeath();
    }

    void FollowOrFight()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // ถ้า player อยู่ไกลเกิน maxDistance → รีบวิ่งกลับไปหา player
        if (distanceToPlayer > maxDistanceFromPlayer)
        {
            currentTarget = null;
            agent.speed = runSpeed;
            agent.SetDestination(player.position);
            return;
        }

        // ถ้ากำลังสู้ศัตรู
        if (currentTarget != null)
        {
            float dist = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (dist > attackRange)
            {
                agent.speed = runSpeed;
                agent.SetDestination(currentTarget.transform.position);
            }
            else
            {
                agent.ResetPath();
                //AttackEnemy();
            }
            return;
        }

        // ปกติจะตามผู้เล่น
        if (distanceToPlayer > followDistance)
        {
            agent.speed = walkSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.ResetPath();
        }
    }

    void FindEnemy()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, findEnemyRadius);
        float closest = Mathf.Infinity;
        currentTarget = null;

        foreach (var hit in hitColliders)
        {
            if (hit.CompareTag("Enemy"))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closest)
                {
                    closest = dist;
                    currentTarget = hit.gameObject;
                }
            }
        }
    }

    //void AttackEnemy()
    //{
        //EnemyHealth enemy = currentTarget.GetComponent<EnemyHealth>();
        //if (enemy != null)
        //{
            //enemy.TakeDamage(10);
        //}
    //}

    void RegenHealth()
    {
        if (health < maxHealth)
        {
            health += (int)(regenRate * Time.deltaTime);
            if (health > maxHealth)
                health = maxHealth;
        }
    }

    public void TakeDamage(int dmg)
    {
        health -= dmg;
    }

    void CheckDeath()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}