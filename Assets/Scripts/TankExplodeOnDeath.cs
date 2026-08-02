using UnityEngine;

[RequireComponent(typeof(Health))]
public class TankExplodeOnDeath : MonoBehaviour
{
    [Header("Explosion Settings")]
    [SerializeField] private float explosionDamage = 25f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float knockbackDistance = 4f; // отталкивает Босса, чтобы он мог "отпрыгнуть"

    [Header("VFX Placeholder")]
    [SerializeField] private ParticleSystem explosionVfx;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (RunModifierManager.Instance == null ||
            !RunModifierManager.Instance.IsThreatActive(ThreatType.ExplosiveTanks))
        {
            return;
        }

        Explode();
    }

    private void Explode()
    {
        if (explosionVfx != null)
        {
            // Отсоединяем VFX от танка, чтобы partical system не удалился вместе с объектом
            explosionVfx.transform.SetParent(null);
            explosionVfx.Play();
            Destroy(explosionVfx.gameObject, 2f);
        }

        // Ищем Босса через реестр напрямую, взрыв — разовое событие, лишний Physics.OverlapSphere тут не критичен
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        if (distance > explosionRadius) return;

        if (player.TryGetComponent<Health>(out Health bossHealth))
        {
            bossHealth.TakeDamage(explosionDamage);
            Debug.Log($"<color=red>Взрывной танк! Босс получил {explosionDamage} урона.</color>");
        }

        // Опциональный отброс Босса от точки взрыва
        if (player.TryGetComponent<CharacterController>(out CharacterController controller))
        {
            Vector3 pushDir = (player.transform.position - transform.position).normalized;
            pushDir.y = 0;
            controller.Move(pushDir * knockbackDistance * 0.3f); // мгновенный толчок, не требует NavMesh-логики т.к. это Player/CharacterController
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.3f, 0f, 0.3f);
        Gizmos.DrawSphere(transform.position, explosionRadius);
    }
}