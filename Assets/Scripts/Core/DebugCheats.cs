using UnityEngine;
using UnityEngine.InputSystem;

public class DebugCheats : MonoBehaviour
{
    public PlayerHealth PlayerHp;
    public PlayerController PlayerCtrl;
    public ItemData TestItem;
    public DungeonGenerator Generator;
#if UNITY_EDITOR
    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }
        if (keyboard.f1Key.wasPressedThisFrame && PlayerHp != null)
        {
            PlayerHp.ToggleGodMode();
        }
        if (keyboard.f2Key.wasPressedThisFrame && PlayerCtrl != null && TestItem != null)
        {
            PlayerCtrl.AddItem(TestItem);
        }
        if (keyboard.f3Key.wasPressedThisFrame && Generator != null)
        {
            Generator.GenerateNextFloor();
        }
    }
#endif
}