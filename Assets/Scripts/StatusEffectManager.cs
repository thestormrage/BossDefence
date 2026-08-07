using System;
using System.Collections.Generic;
using UnityEngine;

public class StatusEffectManager : MonoBehaviour
{
    public static StatusEffectManager Instance { get; private set; }

    public event Action<StatusEffectData> OnEffectAdded;
    public event Action<string> OnEffectRemoved;

    private readonly Dictionary<string, StatusEffectData> activeEffects = new Dictionary<string, StatusEffectData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddEffect(StatusEffectData data)
    {
        activeEffects[data.id] = data;
        OnEffectAdded?.Invoke(data);
    }

    public void RemoveEffect(string id)
    {
        if (activeEffects.Remove(id))
        {
            OnEffectRemoved?.Invoke(id);
        }
    }

    public void ClearAll()
    {
        var ids = new List<string>(activeEffects.Keys);
        activeEffects.Clear();
        foreach (var id in ids)
        {
            OnEffectRemoved?.Invoke(id);
        }
    }

    public IEnumerable<StatusEffectData> GetActiveEffects() => activeEffects.Values;
}