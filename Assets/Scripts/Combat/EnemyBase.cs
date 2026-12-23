using UnityEngine;

public enum EnemyType
{
    Runner,
    Shooter,
    Tank,
    Boss
}
public class EnemyBase : MonoBehaviour
{
    public EnemyType Type = EnemyType.Runner;
    public float MaxHp = 30f;
    public float CurrentHp = 30f;
    public float MoveSpeed = 3f;
    public int ContactDamage = 10;
    public int CoinReward = 5;
    public SpriteRenderer BodyRenderer;
    public Color NormalColor = Color.red;
    public Color HitFlashColor = Color.white;
    protected Transform PlayerTarget;
    private float _burnTimer;
    private float _burnTick;
    private float _flashTimer;
    private bool _isDead = false;
    protected virtual void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerTarget = player.transform;
        }

        if (BodyRenderer == null)
        {
            BodyRenderer = GetComponentInChildren<SpriteRenderer>();
        }
        if (BodyRenderer != null)
        {
            NormalColor = BodyRenderer.color;
        }
        CurrentHp = MaxHp;
    }
    public void ApplyFloorScaling(int floor)
    {
        float multiplier = 1f + (floor - 1) * 0.3f;
        MaxHp *= multiplier;
        CurrentHp = MaxHp;
    }
    protected virtual void Update()
    {
        UpdateHitFlash();
        UpdateBurn();
        MoveBehavior();
    }
    protected virtual void MoveBehavior()
    {
        if (PlayerTarget == null)
        {
            return;
        }

        Vector2 dir = (PlayerTarget.position - transform.position).normalized;
        transform.position += (Vector3)(dir * MoveSpeed * Time.deltaTime);
    }
    private void UpdateHitFlash()
    {
        if (BodyRenderer == null || _flashTimer <= 0f)
        {
            return;
        }

        _flashTimer -= Time.deltaTime;
        if (_flashTimer <= 0f)
        {
            BodyRenderer.color = NormalColor;
        }
    }
    private void UpdateBurn()
    {
        if (_burnTimer <= 0f)
        {
            return;
        }
        _burnTimer -= Time.deltaTime;
        _burnTick -= Time.deltaTime;
        if (_burnTick <= 0f)
        {
            _burnTick = 0.5f;
            CurrentHp -= 4f;
            if (CurrentHp <= 0f)
            {
                Die();
            }
        }
    }
    public void TakeDamage(float amount, bool applyBurn)
    {
        if (_isDead)
        {
            return;
        }
        CurrentHp -= amount;
        if (applyBurn)
        {
            _burnTimer = 2.5f;
        }
        if (BodyRenderer != null)
        {
            BodyRenderer.color = HitFlashColor;
            _flashTimer = 0.08f;
        }
        if (CurrentHp <= 0f)
        {
            Die();
        }
    }
    protected virtual void Die()
    {
        if (_isDead)
        {
            return;
        }
        _isDead = true;
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemyKill(CoinReward);
        }
        Destroy(gameObject);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth hp = collision.gameObject.GetComponent<PlayerHealth>();
        if (hp != null)
        {
            hp.TakeDamage(ContactDamage, Type.ToString());
        }
    }
}