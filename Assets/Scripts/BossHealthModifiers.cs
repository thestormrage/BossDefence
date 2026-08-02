using UnityEngine;

[RequireComponent(typeof(Health))]
public class BossHealthModifiers : MonoBehaviour
{
    private Health health;
    private float baseMaxHealth;

    private void Awake()
    {
        health = GetComponent<Health>();
        baseMaxHealth = health.maxHealth;
    }

    private void OnEnable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(RunState oldState, RunState newState)
    {
        // Пересчитываем в момент старта нового забега —
        // подставьте сюда тот State, который у вас соответствует началу раида 1
        if (newState == RunState.RaidActive)
        {
            ApplyMaxHealthBonus();
        }
    }

    public void ApplyMaxHealthBonus()
    {
        float multiplier = 1f;

        if (RunModifierManager.Instance != null &&
            RunModifierManager.Instance.IsBonusActive(BonusType.BonusMaxHealth))
        {
            multiplier += 0.3f;
        }

        health.SetMaxHealth(baseMaxHealth * multiplier, healToFull: true);
    }
}