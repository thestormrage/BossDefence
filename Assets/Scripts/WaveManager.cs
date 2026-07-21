using System;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public struct RaidComposition
{
    public string raidName;
    public int tanksCount;
    public int healersCount;
    public int meleeDDCount;
    public int rangedDDCount;
}

public class WaveManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] private GameObject tankPrefab;
    [SerializeField] private GameObject healerPrefab;
    [SerializeField] private GameObject meleeDDPrefab;
    [SerializeField] private GameObject rangedDDPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Raid Stages")]
    [SerializeField] private RaidComposition[] raids;

    [Header("UI Managers")]
    [SerializeField] private FinalRaidPreviewUI finalRaidPreviewUI; // Ссылка на наш новый интерфейс

    private int currentRaidIndex = 0;
    private int aliveEnemiesCount = 0;
    private bool isRaidActive = false;
    private bool isSelectingCard = false;

    private void Start()
    {
        Debug.Log("<color=cyan>WaveManager готов. Нажмите ПРОБЕЛ для запуска первого рейда.</color>");
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !isRaidActive && !isSelectingCard)
        {
            if (currentRaidIndex < raids.Length)
            {
                StartNextRaid();
            }
        }
    }

    private void StartNextRaid()
    {
        isRaidActive = true;
        isSelectingCard = false;

        RaidComposition currentRaid = raids[currentRaidIndex];
        Debug.Log($"<color=orange>Начинается этап: {currentRaid.raidName}</color>");

        SpawnGroup(tankPrefab, currentRaid.tanksCount);
        SpawnGroup(healerPrefab, currentRaid.healersCount);
        SpawnGroup(meleeDDPrefab, currentRaid.meleeDDCount);
        SpawnGroup(rangedDDPrefab, currentRaid.rangedDDCount);

        currentRaidIndex++;
    }

    private void SpawnGroup(GameObject prefab, int count)
    {
        if (prefab == null) return;

        for (int i = 0; i < count; i++)
        {
            Transform spawnPoint = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];

            Vector2 randomCircle = UnityEngine.Random.insideUnitCircle * 3f;
            Vector3 pos = spawnPoint.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            GameObject enemy = PoolManager.Instance.Spawn(prefab, pos, Quaternion.identity);

            if (enemy.TryGetComponent<Health>(out Health hp))
            {
                aliveEnemiesCount++;
                hp.OnDeath += HandleRaidEnemyDeath;
            }
        }
    }

    private void HandleRaidEnemyDeath()
    {
        aliveEnemiesCount--;

        if (isRaidActive && aliveEnemiesCount <= 0)
        {
            // Проверяем, был ли это последний (финальный) рейд
            if (currentRaidIndex >= raids.Length)
            {
                // Ищем GameOverManager и вызываем экран победы
                FindObjectOfType<GameOverManager>().ShowVictory();
            }
            else
            {
                EndCurrentRaid();
            }
            //EndCurrentRaid();
        }
    }

    private void EndCurrentRaid()
    {
        isRaidActive = false;
        Debug.Log($"<color=yellow>Рейд {currentRaidIndex} зачищен!</color>");

        // 1. Исцеление Босса (BD-09)
        Health bossHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        if (bossHealth != null)
        {
            bossHealth.HealToMax();
            Debug.Log("<color=green>Дракон полностью исцелён!</color>");
        }

        // 2. Логика перехода
        if (currentRaidIndex < raids.Length)
        {
            isSelectingCard = true; // Блокируем запуск пробелом

            // Проверяем, финальный ли это рейд (BD-09)
            if (currentRaidIndex == raids.Length - 1 && finalRaidPreviewUI != null)
            {
                // Перехватываем управление и отображаем панель превью финала
                finalRaidPreviewUI.ShowPreview(raids[currentRaidIndex], this);
            }
            else
            {
                // Если рейд обычный (не финальный) — сразу открываем карты
                OpenCardSelection();
            }
        }
        else
        {
            // Пока оставляем заглушку, экран победы будет реализован в BD-10
            Debug.Log("<color=green>Все 3 рейда зачищены!</color>");
        }
    }

    // Вызывается из FinalRaidPreviewUI после того, как игрок нажал "Принять бой", или напрямую для обычных волн
    public void OpenCardSelection()
    {
        if (CardSelectionManager.Instance != null)
        {
            CardSelectionManager.Instance.ShowCards();
            CardSelectionManager.Instance.OnCardSelected += OnCardChosen;
        }
    }

    private void OnCardChosen(UpgradeCard card)
    {
        CardSelectionManager.Instance.OnCardSelected -= OnCardChosen;
        StartNextRaid();
    }
}