using System;
using System.Collections.Generic;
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
    private bool extraCardGranted = false;

    private void Start()
    {
        //Debug.Log("<color=cyan>WaveManager готов. Нажмите ПРОБЕЛ для запуска первого рейда.</color>");
        
        //if (RunModifierManager.Instance != null && RunModifierManager.Instance.IsBonusActive(BonusType.ExtraStartCard))
        //{
        //    Debug.Log("<color=cyan>Бонус: Дополнительная стартовая карта!</color>");
        //    isSelectingCard = true;
        //    // Небольшая задержка, чтобы UI успел проинициализироваться
        //    Invoke(nameof(OpenCardSelection), 0.1f);
        //}
    }

    private void Update()
    {
        //if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !isRaidActive && !isSelectingCard)
        //{
        //    if (currentRaidIndex < raids.Length)
        //    {
        //        StartNextRaid();
        //    }
        //}
    }

    private void OnEnable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        if (RunStateManager.Instance != null)
            RunStateManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(RunState oldState, RunState newState)
    {
        if (newState == RunState.Lair)
        {
            ResetRunProgress();
        }

        if (newState == RunState.RaidActive &&
        (oldState == RunState.Lair ||
         oldState == RunState.ThreatSelection ||
         oldState == RunState.RewardSelection ||
         oldState == RunState.FinalPrep))
        {
            if (currentRaidIndex == 0 && !extraCardGranted &&
            RunModifierManager.Instance != null &&
            RunModifierManager.Instance.IsBonusActive(BonusType.ExtraStartCard))
            {
                extraCardGranted = true;
                isSelectingCard = true;
                OpenCardSelection();
                return;
            }

            if (currentRaidIndex < raids.Length)
            {
                StartNextRaid();
            }
        }

        if (newState == RunState.RewardSelection || newState == RunState.FinalPrep)
        {
            HealBossToFull();

            if (newState == RunState.FinalPrep && finalRaidPreviewUI != null)
            {
                finalRaidPreviewUI.ShowPreview(raids[currentRaidIndex], this);
            }
            else
            {
                OpenCardSelection();
            }
        }
    }

    private void ResetRunProgress()
    {
        currentRaidIndex = 0;
        aliveEnemiesCount = 0;
        isRaidActive = false;
        extraCardGranted = false;

        // Если игрок умер, не добив рейд, на арене могли остаться живые герои —
        // возвращаем их в пул, чтобы не начинать новый забег с чужими мобами на сцене
        ClearRemainingEnemies();

        HealBossToFull();

        if (RunModifierManager.Instance != null)
            RunModifierManager.Instance.ResetModifiers();
    }

    private void ClearRemainingEnemies()
    {
        // Копия списка, потому что Despawn изменяет HeroRegistry.ActiveHeroes во время перебора
        var leftovers = new List<Health>(HeroRegistry.ActiveHeroes);
        foreach (Health hero in leftovers)
        {
            if (hero != null)
                PoolManager.Instance.Despawn(hero.gameObject);
        }
    }

    private void HealBossToFull()
    {
        Health bossHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        if (bossHealth != null)
        {
            bossHealth.HealToMax();
            Debug.Log("<color=green>Дракон полностью исцелён!</color>");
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
                hp.OnDeath -= HandleRaidEnemyDeath;
                hp.OnDeath += HandleRaidEnemyDeath;

                Debug.Log($"<color=grey>[SPAWN] {prefab.name} → alive={aliveEnemiesCount}, registry={HeroRegistry.ActiveHeroes.Count}</color>");
            }
            else
            {
                Debug.LogError($"<color=red>[SPAWN FAIL] На префабе {prefab.name} нет компонента Health! Он не будет учтён в счётчике.</color>");
            }
        }
    }

    //private void HandleRaidEnemyDeath()
    //{
    //    aliveEnemiesCount--;

    //    if (isRaidActive && aliveEnemiesCount <= 0)
    //    {
    //        // Проверяем, был ли это последний (финальный) рейд
    //        if (currentRaidIndex >= raids.Length)
    //        {
    //            // Ищем GameOverManager и вызываем экран победы
    //            FindFirstObjectByType<GameOverManager>().ShowVictory();
    //        }
    //        else
    //        {
    //            EndCurrentRaid();
    //        }
    //    }
    //}

    private void HandleRaidEnemyDeath()
    {
        aliveEnemiesCount--;
        Debug.Log($"<color=grey>[DEATH] alive={aliveEnemiesCount}, registry={HeroRegistry.ActiveHeroes.Count}</color>");

        if (isRaidActive && aliveEnemiesCount <= 0)
        {
            isRaidActive = false;

            bool wasFinalRaid = (currentRaidIndex >= raids.Length);

            if (wasFinalRaid)
            {
                RunStateManager.Instance.ChangeState(RunState.Victory);
            }
            else if (currentRaidIndex == raids.Length - 1)
            {
                // Следующим будет финальный рейд — нужен превью состава + карта №3
                RunStateManager.Instance.ChangeState(RunState.FinalPrep);
            }
            else
            {
                RunStateManager.Instance.ChangeState(RunState.RewardSelection);
            }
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

        if (RunStateManager.Instance.CurrentState == RunState.RaidActive)
        {
            // Мы уже в RaidActive (это была бонусная карта перед 1-й волной) —
            // ChangeState не сработает повторно, спавним волну напрямую
            if (currentRaidIndex < raids.Length)
            {
                StartNextRaid();
            }
        }
        else
        {
            // Обычный случай — карта после рейда 1/2, переход в RaidActive сработает как раньше
            RunStateManager.Instance.ChangeState(RunState.RaidActive);
        }
    }
}