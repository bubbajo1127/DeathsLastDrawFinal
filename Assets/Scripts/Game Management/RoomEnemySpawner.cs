using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomEnemySpawner : MonoBehaviour
{
    [Header("Waves")]
    [SerializeField] private EnemyWaveData[] waves;
    [SerializeField] private float initialSpawnDelay = 2f;
    [SerializeField] private float betweenWaveDelay = 1f;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Doors")]
    [SerializeField] private RoomDoor[] doors;

    [Header("Spawn VFX")]
    [SerializeField] private GameObject enemySpawnVFXPrefab;
    [SerializeField] private float enemySpawnVFXLifetime = 2f;
    [SerializeField] private Vector3 enemySpawnVFXOffset = Vector3.zero;

    private readonly List<EnemyStats> activeEnemies = new List<EnemyStats>();

    private RunManager runManager;
    private bool started;
    private int roomNumber;

    public int CurrentWave { get; private set; }
    public bool IsRoomCleared { get; private set; }
    public int TotalWaves => waves.Length;

    public bool TryBegin(RunManager manager)
    {
        if (started || manager == null)
            return false;

        SetDoorsUnlocked(false);

        if (!ValidateConfiguration(manager.CurrentRoomType))
            return false;

        runManager = manager;
        roomNumber = manager.CurrentRoomNumber;

        started = true;
        IsRoomCleared = false;
        CurrentWave = 0;

        StartCoroutine(WaveRoutine());

        return true;
    }

    private IEnumerator WaveRoutine()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            if (!IsCurrentRoomActive())
                yield break;

            float spawnDelay = i == 0 ? initialSpawnDelay : betweenWaveDelay;

            yield return SpawnWave(waves[i], spawnDelay);

            if (!IsCurrentRoomActive())
                yield break;

            CurrentWave = i + 1;

            Debug.Log($"Wave {CurrentWave}/{TotalWaves} started with {activeEnemies.Count} enemies.");

            while (HasLivingEnemies())
            {
                if (!IsCurrentRoomActive())
                    yield break;

                yield return null;
            }

            Debug.Log($"Wave {CurrentWave}/{TotalWaves} cleared.");
        }

        if (IsCurrentRoomActive())
            CompleteRoom();
    }

    private IEnumerator SpawnWave(EnemyWaveData wave, float spawnDelay)
    {
        activeEnemies.Clear();

        List<Transform> availableSpawnPoints = new List<Transform>(spawnPoints);

        List<(EnemyManager prefab, Vector3 position, Quaternion rotation)> pendingEnemies =
            new List<(EnemyManager, Vector3, Quaternion)>();

        // SELECT SPAWN POINTS AND PLAY VFX
        AudioManager.Play(SFX.EnemySpawn);
        foreach (EnemySpawnEntry entry in wave.Enemies)
        {
            for (int i = 0; i < entry.Count; i++)
            {
                int index = Random.Range(0, availableSpawnPoints.Count);

                Transform spawnPoint = availableSpawnPoints[index];
                availableSpawnPoints.RemoveAt(index);

                pendingEnemies.Add((entry.EnemyPrefab, spawnPoint.position, spawnPoint.rotation));

                PlayEnemySpawnVFX(spawnPoint.position);
            }
        }

        // WAIT BEFORE SPAWNING

        yield return new WaitForSeconds(spawnDelay);

        if (!IsCurrentRoomActive())
            yield break;

        // SPAWN ENEMIES

        foreach (var pending in pendingEnemies)
        {
            EnemyManager enemy = Instantiate(
                pending.prefab,
                pending.position,
                pending.rotation,
                transform
            );

            EnemyStats stats = enemy.GetComponent<EnemyStats>();

            activeEnemies.Add(stats);
        }
    }

    private void PlayEnemySpawnVFX(Vector3 position)
    {
        if (enemySpawnVFXPrefab == null)
            return;

        GameObject effect = Instantiate(
            enemySpawnVFXPrefab,
            position + enemySpawnVFXOffset,
            enemySpawnVFXPrefab.transform.rotation
        );

        Destroy(effect, enemySpawnVFXLifetime);
    }

    private bool HasLivingEnemies()
    {
        foreach (EnemyStats enemy in activeEnemies)
        {
            if (enemy != null && !enemy.IsDead())
                return true;
        }

        return false;
    }

    private void CompleteRoom()
    {
        if (IsRoomCleared)
            return;

        IsRoomCleared = true;

        Debug.Log("All enemy waves cleared.");

        runManager.MarkRoomCleared();
    }

    private void SetDoorsUnlocked(bool unlocked)
    {
        if (doors == null)
            return;

        foreach (RoomDoor door in doors)
        {
            if (door != null)
                door.SetUnlocked(unlocked);
        }
    }

    private bool IsCurrentRoomActive()
    {
        return runManager != null &&
               runManager.State == RunState.InRoom &&
               runManager.CurrentRoomNumber == roomNumber;
    }

    public void UnlockDoorsAfterReward()
    {
        if (!IsRoomCleared)
            return;

        if (runManager == null || runManager.State != RunState.RoomCleared)
            return;

        SetDoorsUnlocked(true);
        AudioManager.Play(SFX.DoorUnlock);
    }

    private bool ValidateConfiguration(RunRoomType roomType)
    {
        int requiredWaves = roomType == RunRoomType.Starting ? 1 : 2;

        if (roomType == RunRoomType.Boss)
            return ConfigurationError("Boss rooms should not use standard enemy waves.");

        if (waves == null || waves.Length != requiredWaves)
            return ConfigurationError($"Room requires exactly {requiredWaves} wave(s).");

        if (spawnPoints == null || spawnPoints.Length == 0)
            return ConfigurationError("No enemy spawn points assigned.");

        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint == null)
                return ConfigurationError("An enemy spawn point is missing.");
        }

        if (doors == null || doors.Length == 0)
            return ConfigurationError("No room doors assigned.");

        foreach (RoomDoor door in doors)
        {
            if (door == null)
                return ConfigurationError("A room door reference is missing.");
        }

        foreach (EnemyWaveData wave in waves)
        {
            if (wave == null || wave.Enemies == null)
                return ConfigurationError("Enemy wave is missing.");

            int enemyCount = 0;

            foreach (EnemySpawnEntry entry in wave.Enemies)
            {
                if (entry == null || entry.EnemyPrefab == null || entry.Count <= 0)
                    return ConfigurationError("Invalid enemy spawn entry.");

                if (entry.EnemyPrefab.GetComponent<EnemyStats>() == null)
                    return ConfigurationError("Enemy prefab is missing EnemyStats.");

                enemyCount += entry.Count;
            }

            if (enemyCount == 0 || enemyCount > spawnPoints.Length)
                return ConfigurationError("Wave requires more spawn points or has no enemies.");
        }

        return true;
    }

    private bool ConfigurationError(string message)
    {
        Debug.LogError($"{gameObject.name}: {message}", this);
        return false;
    }
}