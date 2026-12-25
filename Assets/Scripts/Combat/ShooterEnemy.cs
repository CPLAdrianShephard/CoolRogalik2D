using UnityEngine;

public class ShooterEnemy : EnemyBase
{
    public float PreferredDistance = 7f;
    public float ShootCooldown = 2.2f;
    public float TelegraphDuration = 0.5f;
    public Projectile EnemyBulletPrefab;
    public Transform FirePoint;
    public Color TelegraphColor = Color.yellow;
    private float _shootTimer;
    private bool _isTelegraphing = false;
    private float _telegraphTimer = 0f;
    protected override void Start()
    {
        Type = EnemyType.Shooter;
        base.Start();
        _shootTimer = ShootCooldown;
    }
    protected override void MoveBehavior()
    {
        if (PlayerTarget == null)
        {
            return;
        }
        if (_isTelegraphing)
        {
            _telegraphTimer -= Time.deltaTime;
            if (BodyRenderer != null)
            {
                BodyRenderer.color = TelegraphColor;
            }
            if (_telegraphTimer <= 0f)
            {
                _isTelegraphing = false;
                if (BodyRenderer != null)
                {
                    BodyRenderer.color = NormalColor;
                }
                FireAtPlayer();
                _shootTimer = ShootCooldown;
            }
            return;
        }
        Vector2 toPlayer = PlayerTarget.position - transform.position;
        float distance = toPlayer.magnitude;
        Vector2 dir = distance > 0.001f ? toPlayer / distance : Vector2.zero;
        if (distance > PreferredDistance + 1f)
        {
            transform.position += (Vector3)(dir * MoveSpeed * Time.deltaTime);
        }
        else if (distance < PreferredDistance - 2f)
        {
            transform.position -= (Vector3)(dir * MoveSpeed * 0.7f * Time.deltaTime);
        }
        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0f)
        {
            _isTelegraphing = true;
            _telegraphTimer = TelegraphDuration;
        }
    }
    private void FireAtPlayer()
    {
        if (EnemyBulletPrefab == null || PlayerTarget == null)
        {
            return;
        }
        Vector3 spawnPos = FirePoint != null ? FirePoint.position : transform.position;
        Vector2 dir = (PlayerTarget.position - spawnPos).normalized;
        Projectile bullet = Instantiate(EnemyBulletPrefab, spawnPos, Quaternion.identity);
        bullet.Init(dir, ContactDamage, false, 0, true, gameObject);
    }
}