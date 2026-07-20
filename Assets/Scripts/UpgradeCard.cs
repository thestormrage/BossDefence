using UnityEngine;

public enum CardFamily { Flame, Charge, Scale, Greed }
public enum CardEffectType { IncreaseBreathAngle, FireTrail, ReflectDamage, HealOnKill }

[CreateAssetMenu(fileName = "New Card", menuName = "Boss Defense/Upgrade Card")]
public class UpgradeCard : ScriptableObject
{
    public string cardName;
    [TextArea(2, 4)]
    public string description;
    public CardFamily family;

    [Header("Effect Settings")]
    public CardEffectType effectType;
    public float effectValue;
}