using UnityEngine;

[RequireComponent(typeof(Health))]
public class BossReflectDamage : MonoBehaviour
{
    [SerializeField] private float reflectRadius = 3f;

    private Health health;
    private bool isReflecting = false; // защита от реентерабельного вызова

    private void Awake() => health = GetComponent<Health>();

    private void OnEnable() => health.OnDamageTaken += HandleDamageTaken;
    private void OnDisable() => health.OnDamageTaken -= HandleDamageTaken;

    private void HandleDamageTaken(float amount)
    {
        if (RunCardEffects.Instance == null || RunCardEffects.Instance.reflectDamagePercent <= 0f) return;

        // Не даём урону от собственного рефлекта (через смерть/взрыв врага) снова вызвать рефлект
        if (isReflecting) return;

        isReflecting = true;
        try
        {
            float reflected = amount * RunCardEffects.Instance.reflectDamagePercent;

            for (int i = HeroRegistry.ActiveHeroes.Count - 1; i >= 0; i--)
            {
                Health hero = HeroRegistry.ActiveHeroes[i];
                if (hero == null) continue;

                if (Vector3.Distance(transform.position, hero.transform.position) <= reflectRadius)
                {
                    hero.TakeDamage(reflected);
                }
            }
        }
        finally
        {
            isReflecting = false;
        }
    }
}