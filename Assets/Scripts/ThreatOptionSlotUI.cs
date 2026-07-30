using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ThreatOptionSlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text threatDescriptionText;
    [SerializeField] private TMP_Text bonusDescriptionText;
    [SerializeField] private Button selectButton;

    public void Setup(ThreatData data, Action<ThreatData> onSelected)
    {
        nameText.text = data.threatName;
        threatDescriptionText.text = $"Угроза: {data.threatDescription}";
        bonusDescriptionText.text = $"Награда: {data.bonusDescription}";

        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() => onSelected?.Invoke(data));
    }
}