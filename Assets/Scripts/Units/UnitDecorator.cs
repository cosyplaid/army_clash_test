using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitDecorator
{
    private Unit unit;

    public UnitDecorator(Unit unit, PoolType poolType)
    {
        this.unit = unit;
        this.unit.InitUnit(poolType);
    }

    public UnitDecorator ApplyShape(PrimitiveType primitiveType)
    {
        if (unit.unitShape != null)
        {
            GameObject.Destroy(unit.unitShape);
        }

        GameObject primitiveGO = GameObject.CreatePrimitive(primitiveType);

        primitiveGO.transform.parent = unit.transform;
        primitiveGO.transform.localScale = Vector3.one;
        primitiveGO.transform.localPosition = new Vector3(0, 0.5f, 0);

        unit.unitShape = primitiveGO;

        return this;
    }

    public UnitDecorator ApplySize(float size)
    {
        unit.transform.localScale = Vector3.one * size;
        return this;
    }

    private MaterialPropertyBlock _propBlock;

    public UnitDecorator ApplyColor(Color color)
    {
        if (_propBlock == null)
            _propBlock = new MaterialPropertyBlock();

        var renderer = unit.unitShape.GetComponent<MeshRenderer>();

        if (renderer != null)
        {
            renderer.GetPropertyBlock(_propBlock);
            _propBlock.SetColor("_BaseColor", color);
            renderer.SetPropertyBlock(_propBlock);
        }

        return this;
    }

    public UnitDecorator ApplyStats(List<StatsModificatorElement> mofificators)
    {
        foreach (var modificator in mofificators)
        {
            switch (modificator.statsType)
            {
                case StatsType.HP:
                    unit.HP += modificator.bonusAmount;
                    unit.CurrentHP.Value = unit.HP;
                    break;
                case StatsType.SPEED:
                    unit.SPEED += modificator.bonusAmount;
                    break;
                case StatsType.ATK:
                    unit.ATK += modificator.bonusAmount;
                    break;
                case StatsType.ATKSPD:
                    unit.ATKSPD += modificator.bonusAmount;
                    break;
            }
        }

        return this;
    }

    public Unit Build() => unit;
}