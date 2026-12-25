using UnityEngine;

public class BossEnemy : EnemyBase
{
    public Projectile BossBulletPrefab;
    public float BurstCooldown = 3f;
    public Color PhaseTwoColor = new Color(0.55f, 0.1f, 0.45f, 1f);
    private bool _phaseTwoTriggered = false;
    private float _burstTimer = 2f;
    protected override void Start()
    {
        Type = EnemyType.Boss;
        base.Start();
    }
    protected override void Update()
    {
        base.Update();
        if (!_phaseTwoTriggered && CurrentHp <= MaxHp * 0.5f)
        {
            _phaseTwoTriggered = true;
            MoveSpeed *= 1.45f;
            ContactDamage += 10;
            BurstCooldown = Mathf.Max(1.1f, BurstCooldown * 0.65f);
            NormalColor = PhaseTwoColor;
            if (BodyRenderer != null)
            {
                BodyRenderer.color = NormalColor;
            }
        }
        _burstTimer -= Time.deltaTime;
        if (_burstTimer <= 0f)
        {
            FireFanBurst(_phaseTwoTriggered ? 7 : 5);
            _burstTimer = BurstCooldown;
        }
    }
    private void FireFanBurst(int count)
    {
        if (BossBulletPrefab == null || PlayerTarget == null)
        {
            return;
        }

        Vector2 baseDir = (PlayerTarget.position - transform.position).normalized;
        float spread = 16f;
        for (int i = 0; i < count; i++)
        {
            float angle = (i - (count - 1) * 0.5f) * spread;
            Vector2 dir = Quaternion.Euler(0f, 0f, angle) * baseDir;
            Projectile bullet = Instantiate(BossBulletPrefab, transform.position, Quaternion.identity);
            bullet.Init(dir, Mathf.Max(8, ContactDamage / 2), false, 0, true, gameObject);
        }
    }
    protected override void Die()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AdvanceFloorOrWin();
        }
        base.Die();
    }
}