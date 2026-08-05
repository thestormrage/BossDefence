using UnityEngine;

[RequireComponent(typeof(Health))]
public class BossReflectDamage : MonoBehaviour
{
    [SerializeField] private float reflectRadius = 3f; // только ближники реально "бьют" вас в упор

    private Health health;

    private void Awake() => health = GetComponent<Health>();

    private void OnEnable() => health.OnDamageTaken += HandleDamageTaken;
    private void OnDisable() => health.OnDamageTaken -= HandleDamageTaken;

    private void HandleDamageTaken(float amount)
    {
        if (RunCardEffects.Instance == null || RunCardEffects.Instance.reflectDamagePercent <= 0f) return;

        float reflected = amount * RunCardEffects.Instance.reflectDamagePercent;

        //foreach (Health hero in HeroRegistry.ActiveHeroes)
        for (int i = HeroRegistry.ActiveHeroes.Count - 1; i >= 0; i--)
        {
            var hero = HeroRegistry.ActiveHeroes[i];
            if (hero == null) continue;
            if (Vector3.Distance(transform.position, hero.transform.position) <= reflectRadius)
            {
                hero.TakeDamage(reflected);
            }
        }
    }
}