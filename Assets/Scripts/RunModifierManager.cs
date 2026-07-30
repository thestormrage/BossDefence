using UnityEngine;

public class RunModifierManager : MonoBehaviour
{
    public static RunModifierManager Instance { get; private set; }

    [Header("Current Modifiers")]
    public ThreatType currentThreatType = ThreatType.None;
    public BonusType currentBonusType = BonusType.None;

    public ThreatType CurrentThreat => currentThreatType;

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

    public void SetThreat(ThreatData threat)
    {
        if (threat != null)
        {
            currentThreatType = threat.threatType;
            currentBonusType = threat.bonusType;
        }
    }

    public void ResetModifiers()
    {
        currentThreatType = ThreatType.None;
        currentBonusType = BonusType.None;
    }

    public bool IsThreatActive(ThreatType type) => currentThreatType == type;
    public bool IsBonusActive(BonusType type) => currentBonusType == type;
}