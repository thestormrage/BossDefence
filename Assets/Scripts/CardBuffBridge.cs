using UnityEngine;
using System.Collections;

public class CardBuffBridge : MonoBehaviour
{
    private void OnEnable()
    {
        StartCoroutine(WaitAndSubscribe());
    }

    private IEnumerator WaitAndSubscribe()
    {
        // Та же защита от гонки инициализации, что и с RunStateManager/StatusEffectManager
        while (CardSelectionManager.Instance == null)
            yield return null;

        CardSelectionManager.Instance.OnCardSelected += HandleCardSelected;
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (CardSelectionManager.Instance != null)
            CardSelectionManager.Instance.OnCardSelected -= HandleCardSelected;
    }

    private void HandleCardSelected(UpgradeCard card)
    {
        if (StatusEffectManager.Instance == null || RunCardEffects.Instance == null) return;

        StatusEffectManager.Instance.AddEffect(new StatusEffectData
        {
            id = "card_" + card.effectType, // один бафф на тип эффекта, не на карту
            displayName = GetDisplayName(card.effectType),
            description = GetDescription(card.effectType),
            icon = null, // спрайты подключите позже — сработает текстовая заглушка
            kind = StatusEffectKind.Buff
        });
    }

    private string GetDisplayName(CardEffectType type)
    {
        switch (type)
        {
            case CardEffectType.IncreaseBreathAngle: return "Широкое дыхание";
            case CardEffectType.FireTrail: return "Огненный след";
            case CardEffectType.ReflectDamage: return "Жгучая чешуя";
            case CardEffectType.HealOnKill: return "Пылающий голод";
            default: return type.ToString();
        }
    }

    private string GetDescription(CardEffectType type)
    {
        var effects = RunCardEffects.Instance;
        switch (type)
        {
            case CardEffectType.IncreaseBreathAngle:
                return $"+{effects.breathAngleBonus}° к углу дыхания";
            case CardEffectType.FireTrail:
                return "Рывок оставляет огненный след";
            case CardEffectType.ReflectDamage:
                return $"Отражение {effects.reflectDamagePercent * 100f}% урона";
            case CardEffectType.HealOnKill:
                return $"+{effects.healOnKillAmount} HP за убийство";
            default:
                return "";
        }
    }
}
