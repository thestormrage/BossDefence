using UnityEngine;

public class FireTrailZone : MonoBehaviour
{
    public float damagePerTick = 5f;
    public float tickInterval = 0.5f;
    public float radius = 2f;
    public float lifetime = 3f;

    private float nextTickTime;

    private void Start()
    {
        Destroy(gameObject, lifetime);
        nextTickTime = Time.time + tickInterval;

        // Тестовый визуал — красная полоса на земле
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(visual.GetComponent<Collider>()); // коллайдер не нужен, это чисто визуал

        visual.transform.SetParent(transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(radius * 2, 0.05f, radius * 2); // тонкий плоский цилиндр

        Renderer rend = visual.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = new Color(1f, 0f, 0f, 0.5f); // красный, полупрозрачный
        }
    }

    private void Update()
    {
        if (Time.time >= nextTickTime)
        {
            nextTickTime = Time.time + tickInterval;
            DamageHeroesInRange();
        }
    }

    private void DamageHeroesInRange()
    {
        for (int i = HeroRegistry.ActiveHeroes.Count - 1; i >= 0; i--)
        {
            Health hero = HeroRegistry.ActiveHeroes[i];

            if (hero == null) continue;

            if (Vector3.Distance(transform.position, hero.transform.position) <= radius)
            {
                hero.TakeDamage(damagePerTick);
            }
        }
    }
}