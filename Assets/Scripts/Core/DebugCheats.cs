using UnityEngine;

public class DebugCheats : MonoBehaviour
{
    public PlayerHealth PlayerHp;
    public PlayerController PlayerCtrl;
    public ItemData TestItem;

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            if (GameManager.Instance != null)
            {
                Debug.Log("[DebugCheats] AdvanceFloorOrWin");
                GameManager.Instance.AdvanceFloorOrWin();
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            if (PlayerCtrl != null && TestItem != null)
            {
                PlayerCtrl.AddItem(TestItem);
                Debug.Log($"[DebugCheats] Added item: {TestItem.Title}");
            }
            else if (PlayerHp != null)
            {
                PlayerHp.TakeDamage(-25, "DebugHeal");
                Debug.Log("[DebugCheats] Healed player");
            }
        }
        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            if (PlayerHp != null)
            {
                GameManager.Instance.LastDeathReason = "DebugKill";
                PlayerHp.TakeDamage(99999, "DebugKill");
                Debug.Log("[DebugCheats] Forced death");
            }
        }
    }
#endif
}