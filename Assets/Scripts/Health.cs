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

    private void Start()
    {
        currentHealth = maxHealth;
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
        // Очистка при возврате в пул
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        OnHealthChanged?.Invoke(GetCurrentHealthPercent());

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
}