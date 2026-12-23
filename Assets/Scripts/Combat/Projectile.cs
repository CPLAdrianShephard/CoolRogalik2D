using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float Speed = 14f;
    public float LifeTime = 2.5f;
    private Vector2 _direction;
    private float _damage;
    private bool _burn;
    private int _bouncesLeft;
    public void Init(Vector2 direction, float damage, bool burn, int bounces)
    {
        _direction = direction.normalized;
        _damage = damage;
        _burn = burn;
        _bouncesLeft = bounces;
        Destroy(gameObject, LifeTime);
    }
    private void Update()
    {
        transform.position += (Vector3)(_direction * Speed * Time.deltaTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Wall"))
        {
            if (_bouncesLeft > 0)
            {
                _bouncesLeft--;
                _direction = Vector2.Reflect(_direction, Vector2.up);
            }
            else
            {
                Destroy(gameObject);
            }
            return;
        }
        EnemyBase enemy = other.GetComponent<EnemyBase>();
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