using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(BossInputHandler))]
public class BossFireBreath : MonoBehaviour, IAbilityCooldownUI
{
    [Header("Fire Breath Settings")]
    [SerializeField] private float damage = 40f;
    [SerializeField] private float range = 8f;
    [SerializeField] private float angle = 45f; // Половина конуса (итоговый угол поражения будет 90 градусов)
    [SerializeField] private float cooldown = 2f;

    [Header("VFX Placeholder")]
    [SerializeField] private ParticleSystem fireVfx;

    private BossInputHandler inputHandler;
    private float lastUseTime;

    public float CooldownProgress01 =>
    cooldown <= 0f ? 1f : Mathf.Clamp01((Time.time - lastUseTime) / cooldown);

    public bool IsReady => CooldownProgress01 >= 1f;

    private void Awake()
    {
        inputHandler = GetComponent<BossInputHandler>();
    }

    private void OnEnable()
    {
        // Подписываемся на экшен нажатия кнопки (цифра 1)
        inputHandler.OnFireBreath += CastFireBreath;
    }

    private void OnDisable()
    {
        inputHandler.OnFireBreath -= CastFireBreath;
    }

    private void CastFireBreath()
    {
        // Проверка кулдауна
        if (Time.time < lastUseTime + cooldown)
        {
            return;
        }

        lastUseTime = Time.time;

        // Воспроизводим визуальный эффект
        if (fireVfx != null)
        {
            fireVfx.Play();
        }

        int hitCount = 0;

        float effectiveAngle = angle;
        if (RunCardEffects.Instance != null)
        {
            effectiveAngle += RunCardEffects.Instance.breathAngleBonus;
        }

        // Идем с конца в начало, чтобы безопасно удалять убитых врагов из списка
        for (int i = HeroRegistry.ActiveHeroes.Count - 1; i >= 0; i--)
        {
            var hero = HeroRegistry.ActiveHeroes[i];

            // Проверка, что герой еще жив и существует
            if (hero == null || !hero.gameObject.activeInHierarchy) continue;

            // Высчитываем вектор до врага
            Vector3 directionToHero = hero.transform.position - transform.position;
            directionToHero.y = 0; // Игнорируем разницу в высоте

            // Проверяем дистанцию
            // Проверяем дистанцию
            if (directionToHero.sqrMagnitude <= range * range)
            {
                // Переименовали переменную, чтобы избежать конфликта имен
                float angleToHero = Vector3.Angle(transform.forward, directionToHero);

                // Сравниваем вычисленный угол с нашей настройкой (которая уже равна половине конуса)
                if (angleToHero <= effectiveAngle)
                {
                    if (hero.TryGetComponent<Health>(out Health enemyHealth))
                    {
                        enemyHealth.TakeDamage(damage);
                        hitCount++; // Теперь консоль покажет правду!
                    }
                }
            }
        }

        Debug.Log($"<color=red>Огненное дыхание! Задето героев: {hitCount}</color>");
    }

    // Этот метод рисует красный конус в окне Scene для удобной настройки дальности и угла
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Vector3 forward = transform.forward * range;

        Quaternion leftRayRotation = Quaternion.AngleAxis(-angle, Vector3.up);
        Quaternion rightRayRotation = Quaternion.AngleAxis(angle, Vector3.up);

        Vector3 leftRayDirection = leftRayRotation * forward;
        Vector3 rightRayDirection = rightRayRotation * forward;

        Gizmos.DrawRay(transform.position, forward);
        Gizmos.DrawRay(transform.position, leftRayDirection);
        Gizmos.DrawRay(transform.position, rightRayDirection);
    }
}