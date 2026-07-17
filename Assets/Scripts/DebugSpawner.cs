using UnityEngine;

public class DebugSpawner : MonoBehaviour
{
    [Header("Prefabs to Spawn")]
    [SerializeField] private GameObject meleeDDPrefab;
    [SerializeField] private GameObject rangedDDPrefab;
    [SerializeField] private GameObject healerPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnRadius = 3f;

    // Этот метод мы привяжем к кнопке "Спавн Милишника"
    public void SpawnMelee()
    {
        SpawnEntity(meleeDDPrefab);
    }

    // Этот метод мы привяжем к кнопке "Спавн Ренжевика"
    public void SpawnRanged()
    {
        SpawnEntity(rangedDDPrefab);
    }

    public void SpawnHealer()
    {
        SpawnEntity(healerPrefab);
    }

    public void SpawnWave()
    {
        // Спавним 4 милишников
        for (int i = 0; i < 4; i++)
        {
            SpawnEntity(meleeDDPrefab);
        }

        // Спавним 1 хилера
        SpawnEntity(healerPrefab);
    }

    private void SpawnEntity(GameObject prefab)
    {
        if (prefab == null || spawnPoint == null)
        {
            Debug.LogWarning("Не назначен префаб или точка спавна в DebugSpawner!");
            return;
        }

        // Вычисляем случайную позицию в кругу вокруг точки спавна, 
        // чтобы враги не появлялись ровно в одной точке и не застревали друг в друге
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPosition = spawnPoint.position + new Vector3(randomCircle.x, 0, randomCircle.y);

        Instantiate(prefab, spawnPosition, Quaternion.identity);
    }
}