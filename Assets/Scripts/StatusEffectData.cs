using UnityEngine;

public enum StatusEffectKind { Buff, Debuff }

public struct StatusEffectData
{
    public string id;
    public string displayName;
    public string description;
    public Sprite icon; // может быть null — тогда используем текстовую заглушку
    public StatusEffectKind kind;
}