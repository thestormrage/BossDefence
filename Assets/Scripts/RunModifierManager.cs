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

            // Load saved modifiers if any
            if (PlayerPrefs.HasKey("CurrentThreat"))
                currentThreatType = (ThreatType)PlayerPrefs.GetInt("CurrentThreat");
            if (PlayerPrefs.HasKey("CurrentBonus"))
                currentBonusType = (BonusType)PlayerPrefs.GetInt("CurrentBonus");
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

    // Вспомогательные методы для быстрого доступа
    public bool IsThreatActive(ThreatType type)
    {
        return currentThreatType == type;
    }

    public bool IsBonusActive(BonusType type)
    {
        return currentBonusType == type;
    }
}
