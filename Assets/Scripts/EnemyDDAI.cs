using UnityEngine;
using UnityEngine.AI;

// Список возможных типов ДД
public enum DDType { Melee, Ranged }

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyDDAI : MonoBehaviour, IPoolable
{
    [Header("Main Settings")]
    public DDType damageDealerType;
    [SerializeField] private float damage = 20f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Distances")]
    [SerializeField] private float meleeRange = 2.5f;
    [SerializeField] private float rangedRange = 12f;

    [Header("Ranged Setup (Only for Ranged)")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint; // Откуда вылетает снаряд

    private NavMeshAgent agent;
    private Transform bossTarget;
    private float lastAttackTime;

    public void OnSpawn()
    {
        lastAttackTime = 0f;
        
        GameObject boss = GameObject.FindGameObjectWithTag("Player");
        if (boss != null) bossTarget = boss.transform;

        if (agent != null)
        {
            agent.enabled = true;
            if (agent.isOnNavMesh) agent.ResetPath();
        }
    }

    public void OnDespawn()
    {
        bossTarget = null;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        // Ищем нашего Босса (игрока) на арене
        GameObject boss = GameObject.FindGameObjectWithTag("Player");
        if (boss != null)
        {
            bossTarget = boss.transform;
        }
    }

    private void Update()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;

        if (bossTarget == null) return;

        float distanceToBoss = Vector3.Distance(transform.position, bossTarget.position);

        // Выбираем дистанцию атаки в зависимости от типа ДД
        float currentAttackRange = (damageDealerType == DDType.Melee) ? meleeRange : rangedRange;

        if (distanceToBoss <= currentAttackRange)
        {
            // Мы в зоне поражения: останавливаемся и бьем
            agent.ResetPath();
            FaceTarget();

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
            }
        }
        else
        {
            // Босс далеко: бежим к нему
            agent.SetDestination(bossTarget.position);
        }
    }

    private void FaceTarget()
    {
        Vector3 lookDir = (bossTarget.position - transform.position).normalized;
        lookDir.y = 0; // Чтобы враг не наклонялся вверх/вниз
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 8f);
    }

    private void Attack()
    {
        lastAttackTime = Time.time;

        if (damageDealerType == DDType.Melee)
        {
            // Ближний бой: просто наносим урон напрямую
            if (bossTarget.TryGetComponent<Health>(out Health hp))
            {
                hp.TakeDamage(damage);
            }
            Debug.Log($"<color=orange>{gameObject.name}</color> ударил Босса в ближнем бою!");
        }
        else if (damageDealerType == DDType.Ranged)
        {
            // Дальний бой: создаем снаряд
            if (projectilePrefab != null && firePoint != null)
            {
                GameObject proj = PoolManager.Instance.Spawn(projectilePrefab, firePoint.position, firePoint.rotation);

                if (proj.TryGetComponent<Projectile>(out Projectile projectileScript))
                {
                    projectileScript.Seek(bossTarget, damage);
                }
            }
        }
    }
}