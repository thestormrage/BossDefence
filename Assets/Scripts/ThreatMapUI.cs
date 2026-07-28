using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class ThreatMapUI : MonoBehaviour
{
    public static ThreatMapUI Instance { get; private set; }

    private List<ThreatData> generatedOptions = new List<ThreatData>();
    private bool isVisible = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ShowThreatMap()
    {
        isVisible = true;
        Time.timeScale = 0f; // Пауза
        GenerateOptions();
    }

    private void GenerateOptions()
    {
        generatedOptions.Clear();

        // Опция 1: Взрывные танки + Доп. Карта
        ThreatData option1 = ScriptableObject.CreateInstance<ThreatData>();
        option1.threatName = "Осада Гномов";
        option1.threatDescription = "Танки взрываются при смерти.";
        option1.threatType = ThreatType.ExplosiveTanks;
        option1.bonusName = "Древнее Знание";
        option1.bonusDescription = "+1 Случайная Карта на старте";
        option1.bonusType = BonusType.ExtraStartCard;
        generatedOptions.Add(option1);

        // Опция 2: Мстительные хилеры + Бонус ХП
        ThreatData option2 = ScriptableObject.CreateInstance<ThreatData>();
        option2.threatName = "Эльфийская Месть";
        option2.threatDescription = "Хилеры оставляют лужи исцеления.";
        option2.threatType = ThreatType.VengefulHealers;
        option2.bonusName = "Толстая Чешуя";
        option2.bonusDescription = "+30% Максимального Здоровья";
        option2.bonusType = BonusType.BonusMaxHealth;
        generatedOptions.Add(option2);
    }

    public void SelectThreat(ThreatData threat)
    {
        // Ensure the manager exists
        if (RunModifierManager.Instance == null)
        {
            GameObject managerObj = new GameObject("RunModifierManager");
            managerObj.AddComponent<RunModifierManager>();
        }

        // Store selected threat in the manager
        RunModifierManager.Instance.SetThreat(threat);

        // Persist selection across scene reloads
        PlayerPrefs.SetInt("CurrentThreat", (int)threat.threatType);
        PlayerPrefs.SetInt("CurrentBonus", (int)threat.bonusType);
        PlayerPrefs.Save();

        isVisible = false;
        Time.timeScale = 1f;

        // Reload the current scene to start the next run with the new modifiers
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        if (!isVisible) return;

        // Временный UI для выбора угрозы (OnGUI позволяет обойтись без настройки Canvas в редакторе)
        int width = 300;
        int height = 180;
        int startX = (Screen.width - (width * generatedOptions.Count + 20 * (generatedOptions.Count - 1))) / 2;
        int startY = Screen.height / 2 - height / 2;

        GUIStyle titleStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 24 };
        GUI.Label(new Rect(0, startY - 60, Screen.width, 50), "ВЫБЕРИТЕ СЛЕДУЮЩУЮ УГРОЗУ", titleStyle);

        for (int i = 0; i < generatedOptions.Count; i++)
        {
            ThreatData option = generatedOptions[i];
            Rect rect = new Rect(startX + i * (width + 20), startY, width, height);
            
            GUILayout.BeginArea(rect, GUI.skin.box);
            GUILayout.Label($"<b>{option.threatName}</b>", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true, fontSize = 16 });
            GUILayout.Space(10);
            GUILayout.Label($"<color=red>Угроза:</color> {option.threatDescription}", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });
            GUILayout.Space(10);
            GUILayout.Label($"<color=green>Награда:</color> {option.bonusDescription}", new GUIStyle(GUI.skin.label) { wordWrap = true, richText = true });
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Выбрать эту угрозу", GUILayout.Height(40)))
            {
                SelectThreat(option);
                return; // Выходим из OnGUI, чтобы избежать ошибки несовпадения Layout/Repaint
            }
            GUILayout.EndArea();
        }
    }
}
