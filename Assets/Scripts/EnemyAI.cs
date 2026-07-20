using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform bossTarget;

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