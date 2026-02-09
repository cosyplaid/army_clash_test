using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UniRx;

public class Unit : MonoBehaviour, IUpdatable
{ 
    public int HP = 100;
    public int SPEED = 10;
    public int ATK = 10;
    public int ATKSPD = 1;

    public ReactiveProperty<bool> IsAlive = new ReactiveProperty<bool>(true);

    private float attackTimer = 0f;
    public float attackRange = 2f;

    public Unit targetUnit;
    public ReactiveCollection<Unit> enemyUnits;

    public ReactiveProperty<int> CurrentHP = new ReactiveProperty<int>(100);

    public GameObject unitShape;
    public MeshRenderer unitShapeRenderer;
    private MaterialPropertyBlock _propBlock;

    public HealthBar healthBar;
    public event Action<PoolType, GameObject> onUnitDeath;
    private PoolType poolType;

    public bool canMove = false;

    private void Awake()
    {
        GameLoop.Instance.Register(this);
    }

    private void Start()
    {
        CurrentHP.Subscribe(currentHP =>
        {
            float fillAmount = (float)currentHP / HP;
            healthBar?.UpdateHealthBar(fillAmount);

            if(currentHP <= 0)
            {
                onUnitDeath?.Invoke(poolType, this.gameObject);
            }

        }).AddTo(this);
    }

    public void InitUnit(PoolType poolType)
    {
        HP = 100;
        SPEED = 10;
        ATK = 10;
        ATKSPD = 1;

        CurrentHP.Value = HP;
        IsAlive.Value = true;
        targetUnit = null;
        this.poolType = poolType;

        canMove = false;
    }

    private void Attack(Unit enemy)
    {
        if (enemy != null && enemy.CurrentHP.Value > 0)
        {
            enemy.TakeDamage(ATK);
        }
    }

    public void SetEnemies(ReactiveCollection<Unit> enemies) => enemyUnits = enemies;

    public void FindClosestTarget(ReactiveCollection<Unit> enemies)
    {
        float minDist = float.MaxValue;
        Unit closest = null;
        foreach (var enemy in enemies)
        {
            if (enemy == null || enemy.CurrentHP.Value <= 0) continue;
            float dist = Vector3.Distance(transform.position, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy;
            }
        }
        targetUnit = closest;
    }

    public void CustomUpdate()
    {
        if(IsAlive.Value && canMove)
        {
            if (targetUnit == null || targetUnit.CurrentHP.Value <= 0)
            {
                FindClosestTarget(enemyUnits);
            }

            if (targetUnit != null)
            {
                float distanceToTarget = Vector3.Distance(transform.position, targetUnit.transform.position);
                if (distanceToTarget > attackRange)
                {
                    Vector3 direction = (targetUnit.transform.position - transform.position).normalized;
                    transform.position += direction * SPEED * Time.deltaTime;
                }
                else
                {
                    attackTimer -= Time.deltaTime;
                    if (attackTimer <= 0f)
                    {
                        Attack(targetUnit);
                        attackTimer = ATKSPD;
                    }
                }
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (_propBlock == null)
        {
            _propBlock = new MaterialPropertyBlock();
        }

        CurrentHP.Value = Mathf.Clamp(CurrentHP.Value - damageAmount, 0, HP);

        IsAlive.Value = CurrentHP.Value <= 0 ? false : true;
    }
}