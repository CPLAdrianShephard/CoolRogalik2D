using UnityEngine;

public class BossEnemy : EnemyBase
{
    private bool _phaseTwoTriggered = false;
    protected override void Update()
    {
        base.Update();
        if (!_phaseTwoTriggered && CurrentHp <= MaxHp * 0.5f)
        {
            _phaseTwoTriggered = true;
            MoveSpeed *= 1.45f;
            ContactDamage += 10;
        }
    }
    protected override void Die()
    {
        GameManager.Instance.AdvanceFloorOrWin();
        base.Die();
    }
}