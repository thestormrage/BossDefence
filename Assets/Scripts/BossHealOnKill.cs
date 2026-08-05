using UnityEngine;

public class BossHealOnKill : MonoBehaviour
{
    private Health health;

    private void Awake() => health = GetComponent<Health>();

    private void OnEnable() => Health.OnAnyDeath += HandleAnyDeath;
    private void OnDisable() => Health.OnAnyDeath -= HandleAnyDeath;

    private void HandleAnyDeath(GameObject deadObject)
    {
        if (deadObject.CompareTag("Player")) return; // не лечимся от своей же смерти
        if (RunCardEffects.Instance == null || RunCardEffects.Instance.healOnKillAmount <= 0f) return;

        health.Heal(RunCardEffects.Instance.healOnKillAmount);
    }
}