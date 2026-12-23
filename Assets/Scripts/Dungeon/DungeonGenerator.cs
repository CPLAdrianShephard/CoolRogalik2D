using System.Collections.Generic;
using UnityEngine;

public class DungeonGenerator : MonoBehaviour
{
    public RoomNode RoomPrefab;
    public int RoomCount = 7;
    public float RoomSpacing = 22f;
    public int Seed = 4471;
    public int CurrentFloor = 1;
    private System.Random _levelRandom;
    private readonly Dictionary<Vector2Int, RoomNode> _spawnedRooms = new Dictionary<Vector2Int, RoomNode>();
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };
    public void GenerateFloor(int floorNumber, int seed)
    {
        CurrentFloor = floorNumber;
        Seed = seed;
        ClearFloor();
        _levelRandom = new System.Random(Seed + CurrentFloor * 97);
        List<Vector2Int> order = new List<Vector2Int>();
        Vector2Int current = Vector2Int.zero;
        order.Add(current);
        int attempts = 0;
        int maxAttempts = RoomCount * 25;
        while (order.Count < RoomCount && attempts < maxAttempts)
        {
            attempts++;
            Vector2Int step = Directions[_levelRandom.Next(0, Directions.Length)];
            Vector2Int next = current + step;
            if (!_spawnedRooms.ContainsKey(next) && !order.Contains(next))
            {
                current = next;
                order.Add(current);
            }
            else
            {
                current = order[_levelRandom.Next(0, order.Count)];
            }
        }
        for (int i = 0; i < order.Count; i++)
        {
            Vector2Int pos = order[i];
            Vector3 worldPos = new Vector3(pos.x * RoomSpacing, pos.y * RoomSpacing, 0f);
            RoomNode room = Instantiate(RoomPrefab, worldPos, Quaternion.identity, transform);
            room.GridPos = pos;
            if (i == 0)
            {
                room.Type = RoomType.Start;
                room.IsCleared = true;
            }
            else if (i == order.Count - 1)
            {
                room.Type = RoomType.Boss;
            }
            else if (i == order.Count - 2)
            {
                room.Type = RoomType.Reward;
            }
            else
            {
                room.Type = RoomType.Combat;
            }
            _spawnedRooms[pos] = room;
        }

    }
    public void GenerateNextFloor()
    {
        GenerateFloor(CurrentFloor + 1, Seed);
    }
    private void ClearFloor()
    {
        foreach (KeyValuePair<Vector2Int, RoomNode> pair in _spawnedRooms)
        {
            if (pair.Value != null)
            {
                Destroy(pair.Value.gameObject);
            }
        }
        _spawnedRooms.Clear();
    }
}