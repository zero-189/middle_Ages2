using System;
using System.Collections.Generic;
using UnityEngine;

public class RoomGenerator : MonoBehaviour
{
    [Header("Комнаты")]
    [SerializeField] private RoomTemplate startRoom;
    [SerializeField] private RoomTemplate[] roomPrefabs;
    [SerializeField] private RoomTemplate finalRoom;

    [Header("Враги и игрок")]
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform player;

    [Header("Забег")]
    [SerializeField] private int roomCount = 5;
    [SerializeField] private int seed = 0; // 0 = каждый раз новый

    [Header("Оружие на уровне")]
    [SerializeField] private WeaponPickup weaponPickupPrefab;
    [SerializeField] private WeaponData[] weaponPool;
    [SerializeField, Range(0f, 1f)] private float weaponChance = 0.3f;

    private readonly List<RoomTemplate> rooms = new List<RoomTemplate>();

    public int RoomsCleared { get; private set; }
    public event Action OnRunCompleted;

    private void Start()
    {
        Generate();
    }

    private void Generate()
    {
        if (startRoom == null || !startRoom.IsValid())
        {
            Debug.LogError("RoomGenerator: стартовая комната не назначена или неисправна!", this);
            return;
        }

        List<RoomTemplate> pool = new List<RoomTemplate>();
        if (roomPrefabs != null)
        {
            foreach (RoomTemplate prefab in roomPrefabs)
                if (prefab != null && prefab.IsValid())
                    pool.Add(prefab);
        }

        if (pool.Count == 0)
        {
            Debug.LogError("RoomGenerator: нет ни одной исправной комнаты в списке!", this);
            return;
        }

        int usedSeed = seed != 0 ? seed : Environment.TickCount;
        UnityEngine.Random.InitState(usedSeed);
        Debug.Log("Seed забега: " + usedSeed);

        // Стартовая комната уже стоит в сцене, враги в ней не нужны
        startRoom.SpawnEnemies(enemyPrefabs, false);
        rooms.Add(startRoom);
        RoomTemplate previous = startRoom;
        RoomTemplate lastPrefab = null;

        for (int i = 0; i < roomCount; i++)
        {
            RoomTemplate prefab = PickRoom(pool, lastPrefab);
            previous = PlaceRoom(prefab, previous, true);
            lastPrefab = prefab;
        }

        if (finalRoom != null && finalRoom.IsValid())
            previous = PlaceRoom(finalRoom, previous, true);

        previous.OnCleared += () => OnRunCompleted?.Invoke();

        PlacePlayer();

        PlacePlayer();
        if (RunTimer.Instance != null) RunTimer.Instance.StartTimer();
    }

    private RoomTemplate PickRoom(List<RoomTemplate> pool, RoomTemplate last)
    {
        // Не ставим одну и ту же комнату два раза подряд, если есть выбор
        if (pool.Count == 1) return pool[0];

        RoomTemplate pick;
        do { pick = pool[UnityEngine.Random.Range(0, pool.Count)]; }
        while (pick == last);
        return pick;
    }

    private RoomTemplate PlaceRoom(RoomTemplate prefab, RoomTemplate previous, bool withEnemies)
    {
        RoomTemplate room = Instantiate(prefab, Vector3.zero, Quaternion.identity, transform);

        // Сдвигаем так, чтобы вход новой комнаты совпал с выходом предыдущей
        Vector3 offset = previous.ExitPoint.position - room.EntryPoint.position;
        room.transform.position += offset;

        room.OnCleared += () => RoomsCleared++;
        room.SpawnEnemies(enemyPrefabs, withEnemies);
        TrySpawnWeapon(room);
        rooms.Add(room);
        return room;
    }

    private void TrySpawnWeapon(RoomTemplate room)
    {
        if (weaponPickupPrefab == null || weaponPool == null || weaponPool.Length == 0) return;
        if (room.WeaponSpawnPoint == null) return;
        if (UnityEngine.Random.value > weaponChance) return;

        WeaponData weapon = weaponPool[UnityEngine.Random.Range(0, weaponPool.Length)];
        if (weapon == null) return;

        WeaponPickup pickup = Instantiate(weaponPickupPrefab, room.WeaponSpawnPoint.position,
                                          Quaternion.identity, room.transform);
        pickup.Setup(weapon);
    }

    private void PlacePlayer()
    {
        if (player == null)
        {
            Debug.LogError("RoomGenerator: не назначен Player!", this);
            return;
        }

        player.position = startRoom.EntryPoint.position + Vector3.up;
    }
}