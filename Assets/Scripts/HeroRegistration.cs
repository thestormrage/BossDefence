using UnityEngine;

[RequireComponent(typeof(Health))]
public class HeroRegistration : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    // Вызывается при спавне (или активации из Object Pool)
    private void OnEnable()
    {
        HeroRegistry.Register(health);
    }

    // Вызывается при смерти (Destroy) или возврате в Object Pool
    private void OnDisable()
    {
        HeroRegistry.Unregister(health);
    }
}