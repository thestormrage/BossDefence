using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusEffectIconUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private Image borderImage;
    [SerializeField] private TMP_Text fallbackLabel; // показывается, если icon == null

    private static readonly Color BuffColor = new Color(0.42f, 0.75f, 0.42f);
    private static readonly Color DebuffColor = new Color(0.75f, 0.36f, 0.36f);

    public void Setup(StatusEffectData data)
    {
        bool hasIcon = data.icon != null;

        if (iconImage != null)
        {
            iconImage.sprite = data.icon;
            iconImage.enabled = hasIcon;
        }

        if (fallbackLabel != null)
        {
            fallbackLabel.gameObject.SetActive(!hasIcon);
            fallbackLabel.text = GetInitials(data.displayName);
        }

        if (borderImage != null)
        {
            borderImage.color = data.kind == StatusEffectKind.Buff ? BuffColor : DebuffColor;
        }
    }

    private static string GetInitials(string text)
    {
        if (string.IsNullOrEmpty(text)) return "?";
        var words = text.Split(' ');
        string result = "";
        foreach (var w in words)
        {
            if (w.Length > 0) result += w[0];
            if (result.Length >= 2) break;
        }
        return result.ToUpper();
    }
}