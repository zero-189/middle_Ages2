using System;
using UnityEngine;

public class RoomTemplate : MonoBehaviour
{
    [SerializeField] private Transform entryPoint;
    [SerializeField] private Transform exitPoint;
    [SerializeField] private Transform[] enemySpawnPoints;
    [SerializeField] private Door door;
    [SerializeField] private int minEnemies = 1;
    [SerializeField] private int maxEnemies = 3;
    [SerializeField] private Transform weaponSpawnPoint;
    public Transform WeaponSpawnPoint => weaponSpawnPoint;

    private int aliveEnemies;

    public Transform EntryPoint => entryPoint;
    public Transform ExitPoint => exitPoint;
    public event Action OnCleared;

    public bool IsValid()
    {
        if (entryPoint == null || exitPoint == null)
        {
            Debug.LogError("RoomTemplate: не назначены EntryPoint или ExitPoint у " + name, this);
            return false;
        }
        return true;
    }

    public void SpawnEnemies(GameObject[] enemyPrefabs, bool spawn)
    {
        int count = 0;

        if (spawn && enemyPrefabs != null && enemyPrefabs.Length > 0 &&
            enemySpawnPoints != null && enemySpawnPoints.Length > 0)
        {
            count = Mathf.Min(UnityEngine.Random.Range(minEnemies, maxEnemies + 1),
                              enemySpawnPoints.Length);
        }

        // Перемешиваем точки спавна, чтобы враги стояли в разных местах
        Transform[] points = (Transform[])enemySpawnPoints?.Clone() ?? new Transform[0];
        for (int i = points.Length - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (points[i], points[j]) = (points[j], points[i]);
        }

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Length)];
            if (prefab == null || points[i] == null) continue;

            GameObject enemy = Instantiate(prefab, points[i].position, Quaternion.identity, transform);
            Health health = enemy.GetComponent<Health>();
            if (health == null) continue;

            aliveEnemies++;
            health.OnDied += HandleEnemyDied;
        }

        if (aliveEnemies == 0)
            Clear();
    }

    private void HandleEnemyDied()
    {
        aliveEnemies--;
        if (aliveEnemies <= 0)
            Clear();
    }

    private void Clear()
    {
        if (door != null)
            door.Open();

        OnCleared?.Invoke();
    }
}