using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int MaxHp = 100;
    public int CurrentHp = 100;
    public bool GodMode = false;
    public float EnemyDamageMultiplier = 1f;
    public System.Action OnPlayerDied;
    private void Awake()
    {
        CurrentHp = MaxHp;
    }
    public void AddMaxHp(int amount)
    {
        MaxHp = Mathf.Max(1, MaxHp + amount);
        CurrentHp = Mathf.Min(MaxHp, CurrentHp + Mathf.Max(0, amount));
    }
    public void TakeDamage(int rawDamage, string sourceName)
    {
        if (GodMode)
        {
            return;
        }
        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(rawDamage * EnemyDamageMultiplier));
        CurrentHp -= finalDamage;
        if (CurrentHp <= 0)
        {
            CurrentHp = 0;
            GameManager.Instance.LastDeathReason = sourceName;
            OnPlayerDied?.Invoke();
        }
    }
    public void ToggleGodMode()
    {
        GodMode = !GodMode;
    }
}