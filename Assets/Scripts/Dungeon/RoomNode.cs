using System.Collections.Generic;
using UnityEngine;

public enum RoomType
{
    Start,
    Combat,
    Reward,
    Boss
}

public class RoomNode : MonoBehaviour
{
    public Vector2Int GridPos;
    public RoomType Type = RoomType.Combat;
    public GameObject[] Doors; 
    public Transform[] EnemySpawnPoints;
    public Transform RewardSpawnPoint;
    public bool IsCleared = false;
    public EnemyBase RunnerPrefab;
    public EnemyBase ShooterPrefab;
    public EnemyBase TankPrefab;
    public BossEnemy BossPrefab;
    private bool _rewardQueued = false;
    public float RewardOpenDelay = 1.0f;
    private bool _hasTriggered = false;
    private readonly List<EnemyBase> _aliveEnemies = new List<EnemyBase>();
    private readonly bool[] _openSides = new bool[4];
    public void ConfigureDoors(bool[] hasNeighborPerSide)
    {
        if (Doors == null || hasNeighborPerSide == null)
        {
            return;
        }
        int count = Mathf.Min(Doors.Length, hasNeighborPerSide.Length);
        for (int i = 0; i < count; i++)
        {
            _openSides[i] = hasNeighborPerSide[i];
            if (Doors[i] != null)
            {
                Doors[i].SetActive(!_openSides[i]);
            }
        }
    }
    public void SetDoorsLocked(bool locked)
    {
        if (Doors == null)
        {
            return;
        }
        for (int i = 0; i < Doors.Length; i++)
        {
            if (Doors[i] == null)
            {
                continue;
            }
            if (locked)
            {
                Doors[i].SetActive(true);
            }
            else
            {
                Doors[i].SetActive(!_openSides[i]);
            }
        }
    }
    private void Update()
    {
        if (!_hasTriggered || IsCleared)
        {
            return;
        }
        for (int i = _aliveEnemies.Count - 1; i >= 0; i--)
        {
            if (_aliveEnemies[i] == null)
            {
                _aliveEnemies.RemoveAt(i);
            }
        }
        if (_aliveEnemies.Count == 0)
        {
            IsCleared = true;
            SetDoorsLocked(false);
            if (Type == RoomType.Combat && !_rewardQueued)
            {
                _rewardQueued = true;
                StartCoroutine(OpenRewardDelayed(GridPos.x * 31 + GridPos.y, RewardOpenDelay));
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasTriggered || IsCleared)
        {
            return;
        }
        if (!other.CompareTag("Player"))
        {
            return;
        }
        _hasTriggered = true;
        if (Type == RoomType.Reward)
        {
            IsCleared = true;
            OpenRewardSafe(GridPos.x * 17 + GridPos.y);
            return;
        }
        SetDoorsLocked(true);
        SpawnRoomEnemies();
    }
    private void OpenRewardSafe(int seedSalt)
    {
        RewardUI rewardUi = FindFirstObjectByType<RewardUI>();
        if (rewardUi != null && rewardUi.gameObject.activeInHierarchy)
        {
            rewardUi.OpenRewards(seedSalt);
        }
    }
    private void SpawnRoomEnemies()
    {
        int floor = 1;
        if (GameManager.Instance != null && GameManager.Instance.Generator != null)
        {
            floor = GameManager.Instance.Generator.CurrentFloor;
        }
        if (Type == RoomType.Boss && BossPrefab != null)
        {
            Vector3 bossPos = RewardSpawnPoint != null ? RewardSpawnPoint.position : transform.position;
            BossEnemy boss = Instantiate(BossPrefab, bossPos, Quaternion.identity);
            boss.ApplyFloorScaling(floor);
            _aliveEnemies.Add(boss);
            return;
        }
        int maxPoints = (EnemySpawnPoints != null && EnemySpawnPoints.Length > 0) ? EnemySpawnPoints.Length : 5;
        int count = Mathf.Clamp(2 + floor, 2, maxPoints);
        int baseSeed = GameManager.Instance != null ? GameManager.Instance.RunSeed : 4471;
        System.Random rng = new System.Random(baseSeed + floor * 101 + GridPos.x * 13 + GridPos.y * 7);
        for (int i = 0; i < count; i++)
        {
            EnemyBase prefab = PickEnemyPrefab(floor, rng);
            if (prefab == null)
            {
                continue;
            }
            Vector3 spawnPos = transform.position;
            if (EnemySpawnPoints != null && EnemySpawnPoints.Length > 0)
            {
                Transform point = EnemySpawnPoints[i % EnemySpawnPoints.Length];
                if (point != null)
                {
                    spawnPos = point.position;
                }
            }
            EnemyBase enemy = Instantiate(prefab, spawnPos, Quaternion.identity);
            enemy.ApplyFloorScaling(floor);
            _aliveEnemies.Add(enemy);
        }
    }
    private EnemyBase PickEnemyPrefab(int floor, System.Random rng)
    {
        int roll = rng.Next(0, 100);
        if (floor == 1)
        {
            return roll < 70 ? RunnerPrefab : ShooterPrefab;
        }

        if (roll < 40)
        {
            return RunnerPrefab;
        }
        if (roll < 75)
        {
            return ShooterPrefab;
        }
        return TankPrefab;
    }
    private System.Collections.IEnumerator OpenRewardDelayed(int seedSalt, float delay)
    {
        yield return new WaitForSeconds(delay);
        OpenRewardSafe(seedSalt);
    }

}