using UnityEngine;

public class Projectile : MonoBehaviour, IPoolable
{
    [SerializeField] private float speed = 15f;
    private float damage;
    private Transform target;

    // Этот метод будет вызывать ДД в момент выстрела, передавая цель и урон
    public void Seek(Transform _target, float _damage)
    {
        target = _target;
        damage = _damage;
    }

    public void OnSpawn()
    {
    }

    public void OnDespawn()
    {
        target = null;
    }

    private void Update()
    {
        // Если Босс исчез (умер), снаряд саморазрушается
        if (target == null)
        {
            if (PoolManager.Instance != null) PoolManager.Instance.Despawn(gameObject);
            else Destroy(gameObject);
            return;
        }

        Vector3 direction = target.position - transform.position;
        float distanceThisFrame = speed * Time.deltaTime;

        // Если дистанция до цели меньше, чем шаг в этом кадре — мы попали
        if (direction.magnitude <= distanceThisFrame)
        {
            HitTarget();
            return;
        }

        // Летим к цели
        transform.Translate(direction.normalized * distanceThisFrame, Space.World);
        transform.LookAt(target);
    }

    private void HitTarget()
    {
        if (target.TryGetComponent<Health>(out Health hp))
        {
            hp.TakeDamage(damage);
        }

        if (PoolManager.Instance != null) PoolManager.Instance.Despawn(gameObject);
        else Destroy(gameObject);
    }
}