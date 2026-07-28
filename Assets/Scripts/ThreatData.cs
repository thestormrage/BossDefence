using UnityEngine;

public enum ThreatType
{
    None,
    ExplosiveTanks,
    VengefulHealers
}

public enum BonusType
{
    None,
    ExtraStartCard,
    BonusMaxHealth
}

[CreateAssetMenu(fileName = "New Threat", menuName = "BossDefence/Threat Data")]
public class ThreatData : ScriptableObject
{
    [Header("Threat Configuration")]
    public string threatName;
    [TextArea] public string threatDescription;
    public ThreatType threatType;

    [Header("Reward Configuration")]
    public string bonusName;
    [TextArea] public string bonusDescription;
    public BonusType bonusType;
}
