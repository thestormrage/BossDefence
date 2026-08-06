using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health bossHealth;
    [SerializeField] private Image fillImage;
    [SerializeField] private TMP_Text hpText;

    private void OnEnable()
    {
        if (bossHealth == null)
        {
            Debug.LogWarning("BossHealthBarUI: Boss Health не назначен в инспекторе.");
            return;
        }

        bossHealth.OnHealthChanged += HandleHealthChanged;

        // Сразу отрисовать текущее значение при активации (например, при возврате в Логово)
        HandleHealthChanged(bossHealth.GetCurrentHealthPercent());
    }

    private void OnDisable()
    {
        if (bossHealth != null)
            bossHealth.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(float percent)
    {
        if (fillImage != null)
            fillImage.fillAmount = percent;

        if (hpText != null)
            hpText.text = $"{Mathf.CeilToInt(bossHealth.currentHealth)} / {Mathf.CeilToInt(bossHealth.maxHealth)}";
    }
}