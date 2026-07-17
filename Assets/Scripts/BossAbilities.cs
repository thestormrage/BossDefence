using UnityEngine;
using UnityEngine.InputSystem;

public class BossAbilities : MonoBehaviour
{
    [Header("AoE Smash Settings")]
    [SerializeField] private float aoeRadius = 5f;
    [SerializeField] private float aoeDamage = 50f;
    [SerializeField] private float aoeCooldown = 3f;

    [Tooltip("Укажите слой Enemy, чтобы АОЕ не било по полу и стенам")]
    [SerializeField] private LayerMask enemyLayer;

    [Tooltip("Префаб для визуализации удара (опционально)")]
    [SerializeField] private GameObject aoeVisualPrefab;

    private float lastAoETime;

    private void Update()
    {
        if (Keyboard.current == null) return;

        // Применяем способность на клавишу "1"
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            if (Time.time >= lastAoETime + aoeCooldown)
            {
                CastAoESmash();
            }
            else
            {
                // Позже это можно будет вывести в UI
                Debug.Log($"<color=yellow>Способность 1 на кулдауне!</color> Осталось: {(lastAoETime + aoeCooldown) - Time.time:F1} сек.");
            }
        }
    }

    private void CastAoESmash()
    {
        lastAoETime = Time.time;
        Debug.Log("<color=magenta>БОСС ПРИМЕНЯЕТ AOE SMASH!</color>");

        // 1. Собираем все коллайдеры в радиусе, которые находятся на слое Enemy
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, aoeRadius, enemyLayer);

        // 2. Наносим урон каждому найденному врагу
        foreach (Collider enemyCollider in hitEnemies)
        {
            // TryGetComponent работает быстрее, чем GetComponent
            if (enemyCollider.TryGetComponent<Health>(out Health enemyHealth))
            {
                enemyHealth.TakeDamage(aoeDamage);
            }
        }

        // 3. (Опционально) Спавним временный визуальный эффект
        if (aoeVisualPrefab != null)
        {
            // Создаем эффект у ног босса
            Vector3 spawnPos = transform.position;
            spawnPos.y -= 0.5f; // Смещаем чуть вниз, к полу

            GameObject vfx = Instantiate(aoeVisualPrefab, spawnPos, Quaternion.identity);
            Destroy(vfx, 0.2f); // Уничтожаем через 0.2 секунды
        }
    }

    // Эта встроенная функция Unity рисует радиус АОЕ в редакторе (зеленая сфера)
    // Очень удобно для визуальной настройки баланса!
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
}