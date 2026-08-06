using UnityEngine;

[RequireComponent(typeof(Health))]
public class HeroRegistration : MonoBehaviour
{
    [SerializeField] private HeroRole role;
    public HeroRole Role => role;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        HeroRegistry.Register(health, role);
    }

    private void OnDisable()
    {
        HeroRegistry.Unregister(health);
    }
}