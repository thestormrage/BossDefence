using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

[RequireComponent(typeof(NavMeshAgent))]
public class HealerAI : MonoBehaviour, IPoolable
{
    [Header("Healing Settings")]
    [SerializeField] private float healAmount = 20f;
    [SerializeField] private float healRange = 8f;
    [SerializeField] private float healCooldown = 3f;

    [Header("VFX Placeholder")]
    [SerializeField] private ParticleSystem healVfx; // Эффект лечения, появляющийся на цели

    private NavMeshAgent agent;
    private Health currentTarget;
    private float lastHealTime;

    // Глобальный механизм координации: сколько хилеров сейчас лечат конкретного героя
    private static Dictionary<Health, int> activeHealTargets = new Dictionary<Health, int>();

    public void OnSpawn()
    {
        lastHealTime = 0f;
        currentTarget = null;
        if (agent != null)
        {
            agent.enabled = true;
            if (agent.isOnNavMesh) agent.ResetPath();
        }
    }

    public void OnDespawn()
    {
        ClearTarget();
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        Health health = GetComponent<Health>();
        if (health != null) health.OnDeath += HandleDeath;
    }

    private void HandleDeath()
    {
        if (RunModifierManager.Instance != null && RunModifierManager.Instance.IsThreatActive(ThreatType.VengefulHealers))
        {
            GameObject zone = new GameObject("VengefulHealingZone");
            zone.transform.position = transform.position;
            zone.AddComponent<HealingZone>();
            Debug.Log("<color=green>Хилер оставил Мстительную зону лечения!</color>");
        }
    }

    private void OnDisable()
    {
        // Обязательно снимаем метку с цели, если сам хилер умер или ушел в Object Pool
        ClearTarget();
    }

    private void OnDestroy()
    {
        Health health = GetComponent<Health>();
        if (health != null) health.OnDeath -= HandleDeath;
    }

    private void Update()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
        // 1. Проверяем валидность текущей цели
        // Примечание: предполагается, что в вашем скрипте Health есть свойства CurrentHp и MaxHp
        if (currentTarget != null && (currentTarget.currentHealth <= 0 || currentTarget.currentHealth >= currentTarget.maxHealth))
        {
            ClearTarget();
        }

        // 2. Ищем цель, если её нет
        if (currentTarget == null)
        {
            FindTarget();
        }

        // 3. Работаем с целью
        if (currentTarget != null)
        {
            float distance = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (distance > healRange)
            {
                agent.isStopped = false;
                agent.SetDestination(currentTarget.transform.position);
            }
            else
            {
                agent.isStopped = true;

                // Смотрим на цель при лечении
                Vector3 dir = (currentTarget.transform.position - transform.position).normalized;
                dir.y = 0;
                if (dir != Vector3.zero)
                    transform.rotation = Quaternion.LookRotation(dir);

                // Лечим по кулдауну
                if (Time.time >= lastHealTime + healCooldown)
                {
                    CastHeal();
                }
            }
        }
        else
        {
            agent.isStopped = true; // Нет целей для лечения — стоим на месте
        }
    }

    private void FindTarget()
    {
        Health bestTarget = null;
        float lowestHpPct = 1f; // Нас интересуют только те, у кого меньше 100% здоровья

        foreach (Health hero in HeroRegistry.ActiveHeroes)
        {
            if (hero == null || hero.currentHealth <= 0 || hero.currentHealth >= hero.maxHealth) continue;

            // МЕХАНИЗМ РАСПРЕДЕЛЕНИЯ: Если этого героя уже лечит другой хилер, игнорируем его
            if (activeHealTargets.ContainsKey(hero) && activeHealTargets[hero] >= 1) continue;

            float hpPct = hero.currentHealth / hero.maxHealth;

            // Ищем того, у кого в процентах здоровья меньше всего
            if (hpPct < lowestHpPct)
            {
                lowestHpPct = hpPct;
                bestTarget = hero;
            }
        }

        if (bestTarget != null)
        {
            SetTarget(bestTarget);
        }
    }

    private void SetTarget(Health newTarget)
    {
        currentTarget = newTarget;
        if (!activeHealTargets.ContainsKey(currentTarget))
        {
            activeHealTargets[currentTarget] = 0;
        }
        activeHealTargets[currentTarget]++;
    }

    private void ClearTarget()
    {
        if (currentTarget != null)
        {
            if (activeHealTargets.ContainsKey(currentTarget))
            {
                activeHealTargets[currentTarget]--;
                if (activeHealTargets[currentTarget] <= 0)
                {
                    activeHealTargets.Remove(currentTarget);
                }
            }
            currentTarget = null;
        }
    }

    private void CastHeal()
    {
        lastHealTime = Time.time;

        // Предполагается, что вы добавите метод Heal(float amount) в ваш скрипт Health
        currentTarget.Heal(healAmount);

        if (healVfx != null)
        {
            // Перемещаем партиклы на позицию вылеченного героя и проигрываем
            healVfx.transform.position = currentTarget.transform.position;
            healVfx.Play();
        }

        Debug.Log($"<color=green>Хилер вылечил {currentTarget.gameObject.name} на {healAmount} HP.</color>");
    }
}