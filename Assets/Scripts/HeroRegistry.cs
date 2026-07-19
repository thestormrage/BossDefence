using System.Collections.Generic;

public static class HeroRegistry
{
    // Тот самый единый список, к которому будет обращаться Хилер
    public static readonly List<Health> ActiveHeroes = new List<Health>();

    public static void Register(Health hero)
    {
        if (hero != null && !ActiveHeroes.Contains(hero))
        {
            ActiveHeroes.Add(hero);
        }
    }

    public static void Unregister(Health hero)
    {
        if (hero != null && ActiveHeroes.Contains(hero))
        {
            ActiveHeroes.Remove(hero);
        }
    }
}