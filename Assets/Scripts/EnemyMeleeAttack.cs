using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMeleeAttack : MonoBehaviour, IPoolable
{
    [Header("Attack Settings")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1.5f; // Удар раз в 1.5 секунды
    [SerializeField] private float attackRange = 2f;      // Дистанция удара

    private Transform target;
    private Health targetHealth;
    private NavMeshAgent agent;
    private float lastAttackTime;

    public void OnSpawn()
    {
        lastAttackTime = 0f;
        
        GameObject boss = GameObject.FindGameObjectWithTag("Player");
        if (boss != null)
        {
            target = boss.transform;
            targetHealth = boss.GetComponent<Health>();
        }
    }

    public void OnDespawn()
    {
        target = null;
        targetHealth = null;
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        Health health = GetComponent<Health>();
        if (health != null)
        {
            health.OnDeath += HandleDeath;
        }
    }

    private void OnDestroy()
    {
        Health health = GetComponent<Health>();
        if (health != null)
        {
            health.OnDeath -= HandleDeath;
        }
    }

    private void HandleDeath()
    {
        if (gameObject.name.ToLower().Contains("tank") && RunModifierManager.Instance != null && RunModifierManager.Instance.IsThreatActive(ThreatType.ExplosiveTanks))
        {
            Explode();
        }
    }

    private void Explode()
    {
        float explosionRadius = 4f;
        float explosionDamage = 25f;
        if (target != null && Vector3.Distance(transform.position, target.position) <= explosionRadius)
        {
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(explosionDamage);
                Debug.Log($"<color=red>Взрыв танка! Босс получил {explosionDamage} урона.</color>");
            }
        }
    }

    private void Start()
    {
        // Ищем Босса по тегу и пытаемся взять его компонент Health
        GameObject boss = GameObject.FindGameObjectWithTag("Player");
        if (boss != null)
        {
            target = boss.transform;
            targetHealth = boss.GetComponent<Health>();
        }

        // Синхронизируем дистанцию остановки NavMesh с дистанцией атаки
        agent.stoppingDistance = attackRange;
    }

    private void Update()
    {
        if (target == null || targetHealth == null) return;

        // Вычисляем расстояние до босса
        float distanceToTarget = Vector3.Distance(transform.position, target.position);

        // Если подошли на дистанцию удара и кулдаун прошел — атакуем
        if (distanceToTarget <= attackRange)
        {
            // Поворачиваемся к боссу лицом во время атаки (чтобы моделька не била боком)
            Vector3 lookDirection = (target.position - transform.position).normalized;
            lookDirection.y = 0; // Игнорируем разницу в высоте
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), Time.deltaTime * 5f);

            if (Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
            }
        }
    }

    private void Attack()
    {
        lastAttackTime = Time.time;
        targetHealth.TakeDamage(damage);
        // Здесь позже будет вызов триггера анимации удара мечом: animator.SetTrigger("Attack");
    }
}