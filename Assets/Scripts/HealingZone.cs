using UnityEngine;
using System.Collections.Generic;

public class HealingZone : MonoBehaviour
{
    public float healAmount = 15f;
    public float healInterval = 1f;
    public float radius = 4f;
    public float lifetime = 5f;

    private float nextHealTime;

    private void Start()
    {
        Destroy(gameObject, lifetime);
        nextHealTime = Time.time + healInterval;
        
        // Временный визуал: зеленый диск
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(visual.GetComponent<Collider>());
        visual.transform.SetParent(transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(radius * 2, 0.1f, radius * 2);
        
        Renderer rend = visual.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = new Color(0, 1, 0, 0.3f);
            // Если материал не прозрачный, будет просто зеленый круг
        }
    }

    private void Update()
    {
        if (Time.time >= nextHealTime)
        {
            nextHealTime = Time.time + healInterval;
            HealEnemiesInRange();
        }
    }

    private void HealEnemiesInRange()
    {
        int healedCount = 0;
        foreach (Health hero in HeroRegistry.ActiveHeroes)
        {
            if (hero != null && hero.currentHealth > 0 && hero.currentHealth < hero.maxHealth)
            {
                if (Vector3.Distance(transform.position, hero.transform.position) <= radius)
                {
                    hero.Heal(healAmount);
                    healedCount++;
                }
            }
        }
        if (healedCount > 0)
        {
            Debug.Log($"<color=green>Мстительная лужа вылечила {healedCount} героев!</color>");
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, radius);
    }
}
