using System;
using UnityEngine;

public class Health : MonoBehaviour, IPoolable
{
    [Header("Settings")]
    [SerializeField] public float maxHealth = 100f;

    public float currentHealth;
    //public float CurrentHp { get; private set; }
    //public float MaxHp { get; private set; }

    public event Action<float> OnHealthChanged;
    public event Action OnDeath;
    public event Action<float> OnDamageTaken; // для ReflectDamage
    public static event Action<GameObject> OnAnyDeath; // для HealOnKill

    private void Start()
    {
        if (gameObject.CompareTag("Player") && RunModifierManager.Instance != null && RunModifierManager.Instance.IsBonusActive(BonusType.BonusMaxHealth))
        {
            maxHealth *= 1.3f; // +30% HP
            Debug.Log($"<color=cyan>Бонус: Максимальное здоровье увеличено до {maxHealth}!</color>");
        }
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(GetCurrentHealthPercent());
    }

    // Возвращает текущее ХП в процентах от 0 до 1
    public float GetCurrentHealthPercent()
    {
        return currentHealth / maxHealth;
    }

    public void OnSpawn()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(GetCurrentHealthPercent());
    }

    public void OnDespawn()
    {
        OnDeath = null;
        OnHealthChanged = null;
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(GetCurrentHealthPercent());
        OnDamageTaken?.Invoke(amount);

        Debug.Log($"{gameObject.name} получил {amount} урона! Осталось: {currentHealth}");

        if (currentHealth == 0)
        {
            Die();
        }
    }

    // НОВЫЙ МЕТОД: Исцеление
    public void Heal(float amount)
    {
        if (currentHealth <= 0) return; // Мертвого воскресить нельзя (пока что)

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(GetCurrentHealthPercent());

        Debug.Log($"{gameObject.name} исцелен на {amount}! Текущее ХП: {currentHealth}");
    }

    private void Die()
    {
        OnDeath?.Invoke();
        OnAnyDeath?.Invoke(gameObject);
        Debug.Log($"{gameObject.name} умер!");

        if (!gameObject.CompareTag("Player"))
        {
            if (PoolManager.Instance != null)
            {
                PoolManager.Instance.Despawn(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }

    public void HealToMax()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(GetCurrentHealthPercent());
    }

    public void SetMaxHealth(float newMaxHealth, bool healToFull = false)
    {
        maxHealth = newMaxHealth;
        currentHealth = healToFull ? maxHealth : Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(GetCurrentHealthPercent());
    }
}