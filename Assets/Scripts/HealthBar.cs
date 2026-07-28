using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Links")]
    [SerializeField] private Health health;
    [SerializeField] private Image healthBarFill;

    private Transform mainCameraTransform;

    private void Awake()
    {
        if (health == null)
            health = GetComponentInParent<Health>();

        if (Camera.main != null)
            mainCameraTransform = Camera.main.transform;
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnHealthChanged += UpdateHealthBar;
            // Сразу подтягиваем текущее значение — на случай, если бар
            // включился уже после того, как здоровье изменилось
            UpdateHealthBar(health.GetCurrentHealthPercent());
        }
    }

    private void OnDisable()
    {
        if (health != null)
            health.OnHealthChanged -= UpdateHealthBar;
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
        if (mainCameraTransform != null)
        {
            transform.forward = mainCameraTransform.forward;
        }
    }
}