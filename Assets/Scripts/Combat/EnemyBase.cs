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
    protected Transform PlayerTarget;
    private float _burnTimer;
    private float _burnTick;
    protected virtual void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerTarget = player.transform;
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
        if (_burnTimer > 0f)
        {
            _burnTimer -= Time.deltaTime;
            _burnTick -= Time.deltaTime;
            if (_burnTick <= 0f)
            {
                _burnTick = 0.5f;
                CurrentHp -= 4f;
                if (CurrentHp <= 0f)
                {
                    Die();
                    return;
                }
            }
        }
        if (PlayerTarget == null)
        {
            return;
        }
        Vector2 dir = (PlayerTarget.position - transform.position).normalized;
        transform.position += (Vector3)(dir * MoveSpeed * Time.deltaTime);
    }
    public void TakeDamage(float amount, bool applyBurn)
    {
        CurrentHp -= amount;
        if (applyBurn)
        {
            _burnTimer = 2.5f;
        }
        if (CurrentHp <= 0f)
        {
            Die();
        }
    }
    protected virtual void Die()
    {
        GameManager.Instance.RegisterEnemyKill(CoinReward);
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