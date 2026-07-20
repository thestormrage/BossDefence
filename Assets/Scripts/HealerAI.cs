using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class HealerAI : MonoBehaviour
{
    [Header("Heal Settings")]
    [SerializeField] private float healAmount = 15f;
    [SerializeField] private float healCooldown = 2.5f;
    [SerializeField] private float healRange = 8f;
    [SerializeField] private LayerMask allyLayer; // Сюда выберем слой Enemy

    [Header("Flee (Побег) Settings")]
    [SerializeField] private float safeDistanceToBoss = 5f; // Если босс ближе, хил убегает

    private NavMeshAgent agent;
    private Transform bossTransform;
    private float lastHealTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        GameObject boss = GameObject.FindGameObjectWithTag("Player");
        if (boss != null)
        {
            bossTransform = boss.transform;
        }
    }

    private void Update()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
        // 1. Выживание: Если Босс подошел слишком близко — бросаем всё и убегаем
        if (bossTransform != null && Vector3.Distance(transform.position, bossTransform.position) < safeDistanceToBoss)
        {
            FleeFromBoss();
            return;
        }

        // 2. Логика поддержки: Ищем самую раненую цель в рейде
        Health targetToHeal = FindMostInjuredAlly();

        if (targetToHeal != null)
        {
            float distanceToAlly = Vector3.Distance(transform.position, targetToHeal.transform.position);

            if (distanceToAlly <= healRange)
            {
                // Если мы на дистанции каста — останавливаемся
                agent.ResetPath();

                // Поворачиваемся лицом к тому, кого лечим
                Vector3 lookDir = (targetToHeal.transform.position - transform.position).normalized;
                lookDir.y = 0;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);

                // Лечим по кулдауну
                if (Time.time >= lastHealTime + healCooldown)
                {
                    HealAlly(targetToHeal);
                }
            }
            else
            {
                // Если раненый союзник далеко — бежим к нему
                agent.SetDestination(targetToHeal.transform.position);
            }
        }
        else
        {
            // 3. Если все здоровы, просто стоим на месте (или можно ходить за танком)
            agent.ResetPath();
        }
    }

    private Health FindMostInjuredAlly()
    {
        // Сканируем пространство вокруг в большом радиусе (например, 30 метров)
        Collider[] allies = Physics.OverlapSphere(transform.position, 30f, allyLayer);

        Health mostInjured = null;
        float lowestHealthPercent = 1f; // 100%

        foreach (var allyCol in allies)
        {
            // Игнорируем самого себя
            if (allyCol.gameObject == gameObject) continue;

            if (allyCol.TryGetComponent(out Health allyHealth))
            {
                float hpPercent = allyHealth.GetCurrentHealthPercent();

                // Ищем живого союзника с минимальным процентом ХП
                if (hpPercent < 1f && hpPercent > 0f && hpPercent < lowestHealthPercent)
                {
                    lowestHealthPercent = hpPercent;
                    mostInjured = allyHealth;
                }
            }
        }

        return mostInjured;
    }

    private void HealAlly(Health ally)
    {
        lastHealTime = Time.time;
        ally.Heal(healAmount);
    }

    private void FleeFromBoss()
    {
        // Направление вектора ОТ босса
        Vector3 fleeDirection = (transform.position - bossTransform.position).normalized;

        // Точка побега в 5 метрах от текущей позиции
        Vector3 targetPos = transform.position + fleeDirection * 5f;

        // Проверяем по NavMesh, чтобы точка побега не вела за пределы арены или в стену
        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }
}