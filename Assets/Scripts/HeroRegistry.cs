using System;
using System.Collections.Generic;

public static class HeroRegistry
{
    public static readonly List<Health> ActiveHeroes = new List<Health>();
    private static readonly Dictionary<Health, HeroRole> heroRoles = new Dictionary<Health, HeroRole>();

    public static event Action<Health, HeroRole> OnHeroRegistered;
    public static event Action<Health> OnHeroUnregistered;

    public static void Register(Health hero, HeroRole role)
    {
        if (hero != null && !ActiveHeroes.Contains(hero))
        {
            ActiveHeroes.Add(hero);
            heroRoles[hero] = role;
            OnHeroRegistered?.Invoke(hero, role);
        }
    }

    public static void Unregister(Health hero)
    {
        if (hero != null && ActiveHeroes.Remove(hero))
        {
            heroRoles.Remove(hero);
            OnHeroUnregistered?.Invoke(hero);
        }
    }

    public static HeroRole GetRole(Health hero)
    {
        return heroRoles.TryGetValue(hero, out HeroRole role) ? role : HeroRole.MeleeDD;
    }
}