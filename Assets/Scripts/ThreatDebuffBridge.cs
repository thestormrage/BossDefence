using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ThreatDebuffBridge : MonoBehaviour
{
    [Header("Icons (пока можно оставить пустыми — заглушки)")]
    [SerializeField] private Sprite explosiveTanksIcon;
    [SerializeField] private Sprite vengefulHealersIcon;

    private void OnEnable()
    {
        StartCoroutine(WaitAndSubscribe());
    }

    private IEnumerator WaitAndSubscribe()
    {
        while (RunStateManager.Instance == null)
            yield return null;

        RunStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(RunState oldState, RunState newState)
    {
        Debug.Log($"<color=yellow>ThreatDebuffBridge.HandleStateChanged: {oldState} -> {newState}</color>");
        if (newState == RunState.Lair)
        {
            StatusEffectManager.Instance.ClearAll();
            return;
        }

        if (newState == RunState.RaidActive)
        {
            ApplyThreatDebuffIfAny();
        }
    }

    private void ApplyThreatDebuffIfAny()
    {
        if (RunModifierManager.Instance == null) return;

        Debug.Log($"<color=yellow>ApplyThreatDebuffIfAny. CurrentThreat = {RunModifierManager.Instance.CurrentThreat}</color>");

        switch (RunModifierManager.Instance.CurrentThreat)
        {
            case ThreatType.ExplosiveTanks:
                Debug.Log("<color=green>Добавляю дебафф ExplosiveTanks</color>");
                StatusEffectManager.Instance.AddEffect(new StatusEffectData
                {
                    id = "threat_explosive_tanks",
                    displayName = "Взрывные танки",
                    description = "Танки взрываются при смерти.",
                    icon = explosiveTanksIcon,
                    kind = StatusEffectKind.Debuff
                });
                break;

            case ThreatType.VengefulHealers:
                Debug.Log("<color=green>Добавляю дебафф VengefulHealers</color>");
                StatusEffectManager.Instance.AddEffect(new StatusEffectData
                {
                    id = "threat_vengeful_healers",
                    displayName = "Мстительные лекари",
                    description = "Лекари оставляют лужу исцеления при смерти.",
                    icon = vengefulHealersIcon,
                    kind = StatusEffectKind.Debuff
                });
                Debug.Log("<color=orange>CurrentThreat = None, дебафф не добавлен</color>");
                break;
        }
    }
}