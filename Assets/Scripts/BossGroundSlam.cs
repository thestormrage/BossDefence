using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(BossInputHandler))]
[RequireComponent(typeof(CharacterController))]
public class BossGroundSlam : MonoBehaviour, IAbilityCooldownUI
{
    [Header("Slam Settings")]
    [SerializeField] private float damage = 50f;
    [SerializeField] private float radius = 6f;
    [SerializeField] private float knockbackDistance = 4f;
    [SerializeField] private float knockbackDuration = 0.25f;
    [SerializeField] private float cooldown = 4f;

    [Header("VFX Placeholder")]
    [SerializeField] private ParticleSystem slamVfx;

    private BossInputHandler inputHandler;
    private CharacterController controller;
    
    private bool isSlamPrepared = false;
    private float lastUseTime = -100f;

    public float CooldownProgress01 =>
    cooldown <= 0f ? 1f : Mathf.Clamp01((Time.time - lastUseTime) / cooldown);

    public bool IsReady => CooldownProgress01 >= 1f;

    private void Awake()
    {
        inputHandler = GetComponent<BossInputHandler>();
        controller = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        inputHandler.OnGroundSlam += PrepareSlam;
    }

    private void OnDisable()
    {
        inputHandler.OnGroundSlam -= PrepareSlam;
    }

    private void PrepareSlam()
    {
        // 1. Проверяем кулдаун
        if (Time.time < lastUseTime + cooldown) return;

        // 2. Активация невозможна на земле
        if (controller.isGrounded)
        {
            Debug.Log("<color=yellow>Ground Slam можно использовать только в прыжке!</color>");
            return;
        }

        // Босс в воздухе — "взводим" удар
        isSlamPrepared = true;
        Debug.Log("<color=orange>Slam заряжен! Ждем приземления...</color>");
    }

    private void Update()
    {
        // Как только мы коснулись земли с заряженным ударом — взрываем!
        if (isSlamPrepared && controller.isGrounded)
        {
            ExecuteSlam();
        }
    }

    private void ExecuteSlam()
    {
        isSlamPrepared = false;
        lastUseTime = Time.time;

        if (slamVfx != null) slamVfx.Play();

        int hits = 0;

        // Идем с конца списка к началу, так как получение урона может убить героя 
        // и удалить его из коллекции (что вызывает ошибку при foreach)
        for (int i = HeroRegistry.ActiveHeroes.Count - 1; i >= 0; i--)
        {
            Health hero = HeroRegistry.ActiveHeroes[i];
            
            if (hero == null) continue;

            Vector3 directionToHero = hero.transform.position - transform.position;
            directionToHero.y = 0; // Игнорируем разницу в высоте

            if (directionToHero.magnitude <= radius)
            {
                hits++;
                hero.TakeDamage(damage);
                
                // Запускаем корутину отбрасывания только если герой выжил и всё ещё существует
                if (hero != null && hero.gameObject.activeInHierarchy && hero.currentHealth > 0)
                {
                    StartCoroutine(KnockbackRoutine(hero.gameObject, directionToHero.normalized));
                }
            }
        }

        Debug.Log($"<color=red>BAM! Ground Slam задел героев: {hits}</color>");
    }

    private IEnumerator KnockbackRoutine(GameObject hero, Vector3 direction)
    {
        // Пытаемся получить NavMeshAgent героя
        if (!hero.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent)) yield break;

        // Отключаем навигацию на время полета
        agent.enabled = false;

        Vector3 startPos = hero.transform.position;
        Vector3 desiredTargetPos = startPos + (direction * knockbackDistance);
        Vector3 finalTargetPos = startPos;

        // Проверяем, находится ли желаемая точка отбрасывания на NavMesh (в радиусе 2 метров)
        if (NavMesh.SamplePosition(desiredTargetPos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            finalTargetPos = hit.position; // Точка безопасна
        }
        else
        {
            // Если сзади стена/лава, отбрасываем героя до ближайшей безопасной границы
            if (NavMesh.SamplePosition(startPos, out NavMeshHit edgeHit, knockbackDistance, NavMesh.AllAreas))
            {
                finalTargetPos = edgeHit.position;
            }
        }

        // Плавно двигаем героя
        float elapsed = 0f;
        while (elapsed < knockbackDuration && hero != null)
        {
            hero.transform.position = Vector3.Lerp(startPos, finalTargetPos, elapsed / knockbackDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Возвращаем контроль ИИ
        if (hero != null)
        {
            hero.transform.position = finalTargetPos;
            if (agent != null) agent.enabled = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0.5f, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, radius);
    }
}
