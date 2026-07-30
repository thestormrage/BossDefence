using System;
using UnityEngine;

public class RunStateManager : MonoBehaviour
{
    public static RunStateManager Instance { get; private set; }

    public RunState CurrentState { get; private set; } = RunState.Lair;

    // Подписывайтесь на это событие вместо прямых вызовов между системами
    public event Action<RunState, RunState> OnStateChanged; // (oldState, newState)

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ChangeState(RunState newState)
    {
        if (CurrentState == newState) return;

        RunState oldState = CurrentState;
        CurrentState = newState;

        Debug.Log($"<color=cyan>RunState: {oldState} → {newState}</color>");
        OnStateChanged?.Invoke(oldState, newState);
    }

    public bool IsCombatState()
    {
        return CurrentState == RunState.RaidActive;
    }

    // Вызывается UI-кнопкой «Начать забег» в Логове
    public void StartNewRun()
    {
        if (CurrentState != RunState.Lair) return;
        ChangeState(RunState.ThreatSelection);
    }

    // Вызывается после подтверждения выбора карты
    public void ConfirmCardAndContinue(bool isBeforeFinalRaid)
    {
        ChangeState(isBeforeFinalRaid ? RunState.RaidActive : RunState.RaidActive);
    }

    public void ReturnToLair()
    {
        ChangeState(RunState.Lair);
    }
}