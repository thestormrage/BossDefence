using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Links")]
    [SerializeField] private Health health;
    [SerializeField] private Image healthBarFill;

    private Transform mainCameraTransform;

    private void Start()
    {
        // Если скрипт здоровья не привязан вручную, ищем его у родительского объекта
        if (health == null)
            health = GetComponentInParent<Health>();

        if (health != null)
            health.OnHealthChanged += UpdateHealthBar;

        if (Camera.main != null)
            mainCameraTransform = Camera.main.transform;
    }

    private void UpdateHealthBar(float healthPercent)
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = healthPercent;
        }
    }

    private void LateUpdate()
    {
        // Эффект Биллборда: заставляем полоску смотреть туда же, куда смотрит камера.
        // Это исключает искажения при изометрическом или MMO обзоре.
        if (mainCameraTransform != null)
        {
            transform.forward = mainCameraTransform.forward;
        }
    }

    private void OnDestroy()
    {
        // Обязательно отписываемся от событий при уничтожении объекта во избежание утечек
        if (health != null)
            health.OnHealthChanged -= UpdateHealthBar;
    }
}