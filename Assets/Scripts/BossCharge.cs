using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(BossInputHandler))]
[RequireComponent(typeof(CharacterController))]
public class BossCharge : MonoBehaviour, IAbilityCooldownUI
{
    [Header("Charge Settings")]
    [SerializeField] private float damage = 30f;
    [SerializeField] private float dashDistance = 10f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float hitRadius = 2.5f;
    [SerializeField] private float knockbackDistance = 3f;
    [SerializeField] private float cooldown = 3f;

    [Header("VFX Placeholder")]
    [SerializeField] private TrailRenderer dashTrail; // Временный след от рывка

    private BossInputHandler inputHandler;
    private CharacterController controller;
    private BossMovementController movementController;

    private float lastUseTime = -100f;
    private bool isDashing = false;

    [Header("Fire Trail (Card Effect)")]
    [SerializeField] private GameObject fireTrailZonePrefab;
    private float lastTrailSpawnTime;

    public float CooldownProgress01 =>
    cooldown <= 0f ? 1f : Mathf.Clamp01((Time.time - lastUseTime) / cooldown);

    public bool IsReady => CooldownProgress01 >= 1f;

    private void Awake()
    {
        inputHandler = GetComponent<BossInputHandler>();
        controller = GetComponent<CharacterController>();
        movementController = GetComponent<BossMovementController>();
    }

    private void OnEnable()
    {
        inputHandler.OnCharge += StartCharge;
    }

    private void OnDisable()
    {
        inputHandler.OnCharge -= StartCharge;
    }

    private void StartCharge()
    {
        if (isDashing || Time.time < lastUseTime + cooldown) return;

        StartCoroutine(ChargeRoutine());
    }

    private IEnumerator ChargeRoutine()
    {
        isDashing = true;
        lastUseTime = Time.time;

        // Отключаем обычное передвижение и гравитацию на время рывка
        if (movementController != null) movementController.enabled = false;
        if (dashTrail != null) dashTrail.emitting = true;

        Vector3 dashDirection = transform.forward; // Направление всегда берется от поворота модели
        float elapsed = 0f;
        float speed = dashDistance / dashDuration;

        // Сет для хранения тех, кто уже получил урон, чтобы не ударить дважды
        HashSet<Health> hitEnemies = new HashSet<Health>();

        while (elapsed < dashDuration)
        {
            if (RunCardEffects.Instance != null && RunCardEffects.Instance.fireTrailEnabled)
            {
                if (Time.time - lastTrailSpawnTime > 0.15f) // не спавним каждый кадр
                {
                    lastTrailSpawnTime = Time.time;
                    if (fireTrailZonePrefab != null)
                        Instantiate(fireTrailZonePrefab, transform.position, Quaternion.identity);
                }
            }
            // Двигаем босса
            controller.Move(dashDirection * speed * Time.deltaTime);

            // Проверяем столкновения с героями (Zero GC)
            for (int i = HeroRegistry.ActiveHeroes.Count - 1; i >= 0; i--)
            {
                var hero = HeroRegistry.ActiveHeroes[i];

                if (!hitEnemies.Contains(hero))
                {
                    float distance = Vector3.Distance(transform.position, hero.transform.position);
                    if (distance <= hitRadius)
                    {
                        hitEnemies.Add(hero);
                        hero.TakeDamage(damage);

                        // Отбрасываем задетого героя в сторону от Босса
                        Vector3 pushDir = (hero.transform.position - transform.position).normalized;
                        pushDir.y = 0;
                        StartCoroutine(KnockbackRoutine(hero.gameObject, pushDir));
                    }
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        // Возвращаем всё в норму
        if (dashTrail != null) dashTrail.emitting = false;
        if (movementController != null) movementController.enabled = true;
        isDashing = false;
    }

    private IEnumerator KnockbackRoutine(GameObject hero, Vector3 direction)
    {
        if (!hero.TryGetComponent<NavMeshAgent>(out NavMeshAgent agent)) yield break;

        agent.enabled = false;
        Vector3 startPos = hero.transform.position;
        Vector3 targetPos = startPos + (direction * knockbackDistance);

        if (NavMesh.SamplePosition(targetPos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            targetPos = hit.position;
        }
        else if (NavMesh.SamplePosition(startPos, out NavMeshHit edgeHit, knockbackDistance, NavMesh.AllAreas))
        {
            targetPos = edgeHit.position;
        }

        float duration = 0.15f; // Быстрое отбрасывание
        float elapsed = 0f;

        while (elapsed < duration && hero != null)
        {
            hero.transform.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (hero != null)
        {
            hero.transform.position = targetPos;
            if (agent != null) agent.enabled = true;
        }
    }
}