using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float MoveSpeed = 6f;
    public float FireCooldown = 0.25f;
    public Projectile ProjectilePrefab;
    public Transform FirePoint;
    public float DamageMultiplier = 1f;
    public float FireRateMultiplier = 1f;
    public bool HasBurn = false;
    public int RicochetCount = 0;
    public int ExtraProjectiles = 0;
    private float _fireTimer;
    private Rigidbody2D _rb;
    private readonly List<ItemData> _inventory = new List<ItemData>();
    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        _rb.linearVelocity = move * MoveSpeed;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aimDir = (mouseWorld - transform.position);
        if (aimDir.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(aimDir.y, aimDir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
        _fireTimer -= Time.deltaTime;
        if (Input.GetMouseButton(0) && _fireTimer <= 0f)
        {
            FireBurst(aimDir.normalized);
            _fireTimer = FireCooldown / Mathf.Max(0.2f, FireRateMultiplier);
        }
    }
    private void FireBurst(Vector2 baseDir)
    {
        int totalShots = 1 + ExtraProjectiles;
        float spread = 12f;
        for (int i = 0; i < totalShots; i++)
        {
            float offset = (i - (totalShots - 1) * 0.5f) * spread;
            Vector2 dir = Quaternion.Euler(0f, 0f, offset) * baseDir;

            Projectile proj = Instantiate(ProjectilePrefab, FirePoint.position, Quaternion.identity);
            proj.Init(dir, 10f * DamageMultiplier, HasBurn, RicochetCount, false, gameObject);
        }
    }

    public void AddItem(ItemData item)
    {
        if (item == null)
        {
            return;
        }
        _inventory.Add(item);
        DamageMultiplier *= item.DamageMultiplier;
        FireRateMultiplier *= item.FireRateMultiplier;
        MoveSpeed += item.MoveSpeedBonus;
        if (item.AddsBurn)
        {
            HasBurn = true;
        }
        RicochetCount += item.AddsRicochet;
        ExtraProjectiles += item.ExtraProjectiles;

        PlayerHealth hp = GetComponent<PlayerHealth>();
        if (hp != null)
        {
            hp.AddMaxHp(item.MaxHpBonus);
            hp.EnemyDamageMultiplier *= item.EnemyDamageMultiplier;
        }
    }
}