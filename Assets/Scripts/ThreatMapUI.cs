using UnityEngine;
using System.Collections.Generic;

public class ThreatMapUI : MonoBehaviour
{
    public static ThreatMapUI Instance { get; private set; }

    [Header("Panel Root")]
    [SerializeField] private GameObject panelRoot;

    [Header("Dynamic Layout")]
    [SerializeField] private Transform optionsContainer; // объект с Layout Group
    [SerializeField] private ThreatOptionSlotUI slotPrefab;

    [Header("Threat Pool")]
    [SerializeField] private List<ThreatData> availableThreats; // все возможные угрозы
    [SerializeField] private int optionsToShow = 2;

    private readonly List<GameObject> spawnedSlots = new List<GameObject>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(RunState oldState, RunState newState)
    {
        if (newState == RunState.ThreatSelection) ShowThreatMap();
        else if (panelRoot != null) panelRoot.SetActive(false);
    }

    public void ShowThreatMap()
    {
        ClearSlots();

        foreach (ThreatData option in PickRandomOptions(optionsToShow))
        {
            ThreatOptionSlotUI slot = Instantiate(slotPrefab, optionsContainer);
            slot.Setup(option, SelectThreat);
            spawnedSlots.Add(slot.gameObject);
        }

        if (panelRoot != null) panelRoot.SetActive(true);
    }

    private List<ThreatData> PickRandomOptions(int count)
    {
        List<ThreatData> pool = new List<ThreatData>(availableThreats);
        List<ThreatData> result = new List<ThreatData>();

        count = Mathf.Min(count, pool.Count);
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return result;
    }

    private void ClearSlots()
    {
        foreach (GameObject slot in spawnedSlots)
            Destroy(slot);
        spawnedSlots.Clear();
    }

    public void SelectThreat(ThreatData threat)
    {
        if (RunModifierManager.Instance != null)
            RunModifierManager.Instance.SetThreat(threat);

        if (panelRoot != null) panelRoot.SetActive(false);

        RunStateManager.Instance.ChangeState(RunState.RaidActive);
    }
}