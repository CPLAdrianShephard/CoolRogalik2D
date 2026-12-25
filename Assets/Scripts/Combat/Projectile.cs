using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float Speed = 14f;
    public float LifeTime = 2.5f;
    private Vector2 _direction;
    private float _damage;
    private bool _burn;
    private int _bouncesLeft;
    private bool _isEnemyProjectile;
    private GameObject _ownerRoot;
    public void Init(
        Vector2 direction,
        float damage,
        bool burn,
        int bounces,
        bool isEnemyProjectile = false,
        GameObject ownerRoot = null
    )
    {
        _direction = direction.normalized;
        _damage = damage;
        _burn = burn;
        _bouncesLeft = bounces;
        _isEnemyProjectile = isEnemyProjectile;
        _ownerRoot = ownerRoot;
        Destroy(gameObject, LifeTime);
    }
    private void Update()
    {
        transform.position += (Vector3)(_direction * Speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_ownerRoot != null && (other.gameObject == _ownerRoot || other.transform.IsChildOf(_ownerRoot.transform)))
        {
            return;
        }
        if (other.CompareTag("Wall"))
        {
            if (_bouncesLeft > 0)
            {
                _bouncesLeft--;
                Vector2 closestPoint = other.ClosestPoint(transform.position);
                Vector2 normal = ((Vector2)transform.position - closestPoint).normalized;
                if (normal.sqrMagnitude < 0.001f)
                {
                    normal = -_direction;
                }
                _direction = Vector2.Reflect(_direction, normal).normalized;
            }
            else
            {
                Destroy(gameObject);
            }
            return;
        }
        if (_isEnemyProjectile)
        {
            PlayerHealth playerHp = other.GetComponentInParent<PlayerHealth>();
            if (playerHp != null)
            {
                playerHp.TakeDamage(Mathf.Max(1, Mathf.RoundToInt(_damage)), "EnemyProjectile");
                Destroy(gameObject);
            }
            return;
        }
        EnemyBase enemy = other.GetComponentInParent<EnemyBase>();
        if (enemy != null)
        {
            enemy.TakeDamage(_damage, _burn);
            if (_bouncesLeft > 0)
            {
                _bouncesLeft--;
                _direction = -_direction;
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}