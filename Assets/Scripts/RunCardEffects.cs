using UnityEngine;

public class RunCardEffects : MonoBehaviour
{
    public static RunCardEffects Instance { get; private set; }

    [Header("Accumulated Card Bonuses")]
    public float breathAngleBonus = 0f;
    public bool fireTrailEnabled = false;
    public float reflectDamagePercent = 0f; // 0.2 = 20%
    public float healOnKillAmount = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ApplyCard(UpgradeCard card)
    {
        switch (card.effectType)
        {
            case CardEffectType.IncreaseBreathAngle:
                breathAngleBonus += card.effectValue;
                break;
            case CardEffectType.FireTrail:
                fireTrailEnabled = true;
                break;
            case CardEffectType.ReflectDamage:
                reflectDamagePercent += card.effectValue;
                break;
            case CardEffectType.HealOnKill:
                healOnKillAmount += card.effectValue;
                break;
        }

        Debug.Log($"<color=cyan>Эффект карты применён: {card.effectType} (+{card.effectValue}). " +
                   $"Текущие бонусы — Angle:{breathAngleBonus}, Trail:{fireTrailEnabled}, Reflect:{reflectDamagePercent}, Heal:{healOnKillAmount}</color>");
    }

    // Вызывать при возврате в Lair — рядом с вашим существующим ResetModifiers()
    public void ResetEffects()
    {
        breathAngleBonus = 0f;
        fireTrailEnabled = false;
        reflectDamagePercent = 0f;
        healOnKillAmount = 0f;
    }
}