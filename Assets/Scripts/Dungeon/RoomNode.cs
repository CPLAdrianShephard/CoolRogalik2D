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
    public GameObject[] Doors; // 0: Up, 1: Down, 2: Left, 3: Right
    public Transform[] EnemySpawnPoints;
    public Transform RewardSpawnPoint;
    public bool IsCleared = false;
    public void SetDoorsLocked(bool locked)
    {
        for (int i = 0; i < Doors.Length; i++)
        {
            if (Doors[i] != null)
            {
                Doors[i].SetActive(locked);
            }
        }
    }
}