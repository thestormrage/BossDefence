using System.Collections.Generic;
using UnityEngine;

public class HeroHealthListUI : MonoBehaviour
{
    [SerializeField] private HeroHealthRowUI rowPrefab;
    [SerializeField] private Transform rowsParent;

    private readonly Dictionary<Health, HeroHealthRowUI> rows = new Dictionary<Health, HeroHealthRowUI>();

    private void OnEnable()
    {
        HeroRegistry.OnHeroRegistered += HandleRegistered;
        HeroRegistry.OnHeroUnregistered += HandleUnregistered;

        // если UI включился, когда герои уже на сцене
        foreach (var hero in HeroRegistry.ActiveHeroes)
            HandleRegistered(hero, HeroRegistry.GetRole(hero));
    }

    private void OnDisable()
    {
        HeroRegistry.OnHeroRegistered -= HandleRegistered;
        HeroRegistry.OnHeroUnregistered -= HandleUnregistered;

        foreach (var row in rows.Values)
        {
            row.Unbind();
            Destroy(row.gameObject);
        }
        rows.Clear();
    }

    private void HandleRegistered(Health hero, HeroRole role)
    {
        if (rows.ContainsKey(hero)) return;

        HeroHealthRowUI row = Instantiate(rowPrefab, rowsParent);
        row.Bind(hero, role);
        rows[hero] = row;
    }

    private void HandleUnregistered(Health hero)
    {
        if (rows.TryGetValue(hero, out HeroHealthRowUI row))
        {
            row.Unbind();
            Destroy(row.gameObject);
            rows.Remove(hero);
        }
    }
}