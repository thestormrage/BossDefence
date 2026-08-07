using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectBarUI : MonoBehaviour
{
    [SerializeField] private StatusEffectIconUI iconPrefab;
    [SerializeField] private Transform iconsParent;

    private readonly Dictionary<string, StatusEffectIconUI> icons = new Dictionary<string, StatusEffectIconUI>();

    private void OnEnable()
    {
        StartCoroutine(WaitAndSubscribe());
    }

    private IEnumerator WaitAndSubscribe()
    {
        // Ждём, пока StatusEffectManager успеет выставить свой Instance —
        // порядок Awake/OnEnable между разными объектами Unity не гарантирует.
        while (StatusEffectManager.Instance == null)
            yield return null;

        StatusEffectManager.Instance.OnEffectAdded += HandleAdded;
        StatusEffectManager.Instance.OnEffectRemoved += HandleRemoved;

        // Догоняем эффекты, которые могли добавиться до того, как мы подписались
        foreach (var effect in StatusEffectManager.Instance.GetActiveEffects())
            HandleAdded(effect);
    }

    private void OnDisable()
    {
        StopAllCoroutines();

        if (StatusEffectManager.Instance == null) return;

        StatusEffectManager.Instance.OnEffectAdded -= HandleAdded;
        StatusEffectManager.Instance.OnEffectRemoved -= HandleRemoved;

        foreach (var icon in icons.Values)
            Destroy(icon.gameObject);
        icons.Clear();
    }

    private void HandleAdded(StatusEffectData data)
    {
        if (icons.TryGetValue(data.id, out StatusEffectIconUI existing))
        {
            existing.Setup(data);
            return;
        }

        StatusEffectIconUI icon = Instantiate(iconPrefab, iconsParent);
        icon.Setup(data);
        icons[data.id] = icon;
    }

    private void HandleRemoved(string id)
    {
        if (icons.TryGetValue(id, out StatusEffectIconUI icon))
        {
            Destroy(icon.gameObject);
            icons.Remove(id);
        }
    }
}