using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class BattleManager : MonoBehaviour
{
    //Основные настройки
    public ModificatorsData_SO testModificators;
    public PoolManager poolManager;
    public Transform army1_parentTransform;
    public Transform army2_parentTransform;
    public byte unitsAmount = 20;
    public float unitPositionStep = 1.25f;

    private UnitBuilder _unitBuilder;

    //Состояния
    private ReactiveCollection<Unit> _firstArmyUnits = new();
    private ReactiveProperty<int> _firstArmyAlive = new ReactiveProperty<int>(0);
    private IDisposable _firstArmyReactiveActions;

    private ReactiveCollection<Unit> _secondArmyUnits = new();
    private ReactiveProperty<int> _secondArmyAlive = new ReactiveProperty<int>(0);
    private IDisposable _secondArmyReactiveActions;

    //UI
    public UnitsCount _firstArmyCount;
    public UnitsCount _secondArmyCount;

    public GameObject startControls;
    public CustomButton randomArmy;
    public CustomButton startSimulation;

    public GameObject endControls;
    public CustomButton restartButton;

    //Другие настройки
    public int PerunAttackAmount = 100;

    void Start()
    {
        _unitBuilder = new UnitBuilder(poolManager);

        InitPools();
        BuildUnits();
    }

    private void InitPools()
    {
        poolManager.RegisterNewPool(PoolType.army_1, unitsAmount);
        poolManager.RegisterNewPool(PoolType.army_2, unitsAmount);
    }

    private void BuildUnits()
    {
        BuildNewArmy(PoolType.army_1, army1_parentTransform, _firstArmyReactiveActions, _firstArmyUnits, _firstArmyAlive, _firstArmyCount, () => PerunAttacks(_secondArmyUnits));
        BuildNewArmy(PoolType.army_2, army2_parentTransform, _secondArmyReactiveActions, _secondArmyUnits, _secondArmyAlive, _secondArmyCount, () => PerunAttacks(_firstArmyUnits));

        foreach (var unit in _firstArmyUnits)
        {
            unit.SetEnemies(_secondArmyUnits);
        }
        foreach (var unit in _secondArmyUnits)
        {
            unit.SetEnemies(_firstArmyUnits);
        }
    }

    private void OnEnable()
    {
        randomArmy.onClick += RebuildArmy;
        startSimulation.onClick += StartSimulation;

        restartButton.onClick += RestartGame;
    }

    private void OnDisable()
    {
        randomArmy.onClick -= RebuildArmy;
        startSimulation.onClick -= StartSimulation;

        restartButton.onClick -= RestartGame;
    }

    public void StartSimulation()
    {
        startControls.SetActive(false);

        foreach (var unit in _firstArmyUnits)
        {
            unit.canMove = true;
        }
        foreach (var unit in _secondArmyUnits)
        {
            unit.canMove = true;
        }
    }

    public void EndSimulation()
    {
        endControls.SetActive(true);
    }

    public void RebuildArmy()
    {
        Vector3 position = army1_parentTransform.position;

        for (byte i = 0; i < _firstArmyUnits.Count; i++)
        {
            position.x += unitPositionStep;
            _firstArmyUnits[i] = _unitBuilder.RebuildUnit(_firstArmyUnits[i], position, testModificators, PoolType.army_1);
        }

        position = army2_parentTransform.position;

        for (byte i = 0; i < _secondArmyUnits.Count; i++)
        {
            position.x += unitPositionStep;
            _secondArmyUnits[i] = _unitBuilder.RebuildUnit(_secondArmyUnits[i], position, testModificators, PoolType.army_2);
        }
    }

    public void RestartGame()
    {
        endControls.SetActive(false);
        startControls.SetActive(true);

        RebuildArmy();
    }

    private bool callbackCalled = false;

    private void BuildNewArmy(PoolType poolType, 
        Transform parentTransform,
        IDisposable subscription, 
        ReactiveCollection<Unit> collection, 
        ReactiveProperty<int> aliveCount,
        UnitsCount countText, 
        Action callback = null)
    {
        callbackCalled = false;

        if(subscription != null)
        {
            subscription.Dispose();
            subscription = null;
        }

        subscription = collection.ObserveAdd().Subscribe(addEvent =>
        {
            addEvent.Value.IsAlive.Subscribe(_ => UpdateAliveCount(collection, aliveCount)).AddTo(this);
        }).AddTo(this);

        Vector3 position = parentTransform.position;

        for (byte i = 0; i < unitsAmount; i++)
        {
            position.x += unitPositionStep;
            bool isInstantiated;

            Unit newUnit = _unitBuilder.BuildUnit(poolType, parentTransform, position, testModificators, out isInstantiated);

            newUnit.onUnitDeath += HandleUnitDeath;

            if (isInstantiated)
            {
                collection.Add(newUnit);
            }
        }

        subscription = aliveCount.Subscribe(count =>
        {
            if (count == 1 && !callbackCalled)
            {
                callbackCalled = true;
                callback?.Invoke();
            }

            if(count == 0)
            {
                EndSimulation();
            }

            countText.UpdateUnitsAmountText(count);

        }).AddTo(this);
    }

    private void HandleUnitDeath(PoolType poolType, GameObject unitGameObject) => poolManager.ReturnUnit(poolType, unitGameObject);

    private void UpdateAliveCount(ReactiveCollection<Unit> collection, ReactiveProperty<int> aliveCount)
    {
        int count = 0;
        foreach (var unit in collection)
        {
            if (unit.IsAlive.Value)
                count++;
        }
        aliveCount.Value = count;
    }

    public void PerunAttacks(ReactiveCollection<Unit> collection)
    {
        Debug.Log("Перун атакует");

        foreach (var unit in collection)
        {
            unit.TakeDamage(PerunAttackAmount);
        }
    }
}