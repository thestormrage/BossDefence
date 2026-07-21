using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour, IPoolable
{
    private NavMeshAgent agent;
    private Transform bossTarget;

    public void OnSpawn()
    {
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
        // Для быстрого прототипа ищем босса по тегу. 
        // Не забудьте повесить тег "Player" на капсулу Босса в Инспекторе!
        GameObject boss = GameObject.FindGameObjectWithTag("Player");
        if (boss != null)
        {
            bossTarget = boss.transform;
        }
    }

    private void Update()
    {
        if (!agent.isActiveAndEnabled || !agent.isOnNavMesh) return;
        // Если босс найден, постоянно обновляем точку назначения агента
        if (bossTarget != null)
        {
            agent.SetDestination(bossTarget.position);
        }
    }
}