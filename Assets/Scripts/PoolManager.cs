using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    // Словарь для хранения пулов по ID префаба
    private Dictionary<int, ObjectPool<GameObject>> _pools = new Dictionary<int, ObjectPool<GameObject>>();
    
    // Словарь для маппинга созданных экземпляров на их пулы, чтобы иметь возможность вызывать Despawn(gameObject)
    private Dictionary<GameObject, ObjectPool<GameObject>> _instancePools = new Dictionary<GameObject, ObjectPool<GameObject>>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        int prefabId = prefab.GetInstanceID();

        if (!_pools.ContainsKey(prefabId))
        {
            // Создаем новый пул, если его еще нет
            _pools[prefabId] = new ObjectPool<GameObject>(
                createFunc: () => 
                {
                    GameObject obj = Instantiate(prefab);
                    // Привязываем созданный объект к этому пулу
                    _instancePools[obj] = _pools[prefabId];
                    return obj;
                },
                actionOnGet: (obj) => 
                {
                    obj.transform.position = position;
                    obj.transform.rotation = rotation;
                    obj.SetActive(true);
                    
                    // Вызываем сброс состояния у всех компонентов
                    foreach (var poolable in obj.GetComponentsInChildren<IPoolable>())
                        poolable.OnSpawn();
                },
                actionOnRelease: (obj) => 
                {
                    foreach (var poolable in obj.GetComponentsInChildren<IPoolable>())
                        poolable.OnDespawn();
                        
                    obj.SetActive(false);
                },
                actionOnDestroy: (obj) => 
                {
                    _instancePools.Remove(obj);
                    Destroy(obj);
                },
                defaultCapacity: 20,
                maxSize: 100
            );
        }

        GameObject spawnedObj = _pools[prefabId].Get();
        // В Unity Pool иногда требуется принудительно обновить позицию после Get
        spawnedObj.transform.position = position;
        spawnedObj.transform.rotation = rotation;
        return spawnedObj;
    }

    // Улучшенный метод Despawn: не требует ссылки на префаб
    public void Despawn(GameObject objToDespawn)
    {
        if (_instancePools.TryGetValue(objToDespawn, out var pool))
        {
            pool.Release(objToDespawn);
        }
        else
        {
            // Фолбэк, если объект не из пула (был просто инстанциирован)
            Destroy(objToDespawn); 
        }
    }
}
