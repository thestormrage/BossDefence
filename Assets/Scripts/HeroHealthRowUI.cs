using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeroHealthRowUI : MonoBehaviour
{
    [SerializeField] private Image fillImage;
    [SerializeField] private Image roleStripe;
    [SerializeField] private TMP_Text nameText;

    private Health boundHero;

    private static readonly Color TankColor = new Color(0.53f, 0.68f, 0.72f);
    private static readonly Color HealerColor = new Color(0.44f, 0.5f, 0.75f);
    private static readonly Color MeleeColor = new Color(0.79f, 0.63f, 0.35f);
    private static readonly Color RangedColor = new Color(0.88f, 0.88f, 0.88f);

    public void Bind(Health hero, HeroRole role)
    {
        boundHero = hero;

        if (nameText != null)
            nameText.text = hero.gameObject.name;

        if (roleStripe != null)
            roleStripe.color = GetColorForRole(role);

        hero.OnHealthChanged += HandleHealthChanged;
        HandleHealthChanged(hero.GetCurrentHealthPercent());
    }

    public void Unbind()
    {
        if (boundHero != null)
        {
            boundHero.OnHealthChanged -= HandleHealthChanged;
            boundHero = null;
        }
    }

    private void HandleHealthChanged(float percent)
    {
        if (fillImage != null)
            fillImage.fillAmount = percent;
    }

    private static Color GetColorForRole(HeroRole role)
    {
        return role switch
        {
            HeroRole.Tank => TankColor,
            HeroRole.Healer => HealerColor,
            HeroRole.MeleeDD => MeleeColor,
            HeroRole.RangedDD => RangedColor,
            _ => Color.white
        };
    }
}