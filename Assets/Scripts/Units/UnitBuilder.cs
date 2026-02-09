using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UnitBuilder
{
    private PoolManager poolManager;

    public UnitBuilder(PoolManager pool)
    {
        this.poolManager = pool;
    }

    public Unit BuildUnit(PoolType poolType, Transform parentTransform, Vector3 position, ModificatorsData_SO modificatorsData, out bool isInstantiated)
    {
        var go = poolManager.GetUnit(poolType, parentTransform, out isInstantiated);
        go.transform.position = position;
        Unit unit = go.GetComponent<Unit>();

        return ConfigUnit(unit, modificatorsData, poolType);
    }

    public Unit RebuildUnit(Unit unit, Vector3 position, ModificatorsData_SO modificatorsData, PoolType poolType)
    {
        var go = unit.gameObject;
        go.transform.position = position;
        go.SetActive(true);

        return ConfigUnit(unit, modificatorsData, poolType);
    }

    private Unit ConfigUnit(Unit unit, ModificatorsData_SO modificatorsData, PoolType poolType)
    {
        List<StatsModificatorElement> unitModificatorsList = new();

        ShapeForm selectedShapeForm = ShapeForm.CUBE;

        if (modificatorsData.shapeModificators != null && modificatorsData.shapeModificators.Count > 0)
        {
            var randomShapeMod = modificatorsData.shapeModificators[Random.Range(0, modificatorsData.shapeModificators.Count)];
            if (randomShapeMod.modificator != null && randomShapeMod.modificator.Count > 0)
            {
                selectedShapeForm = randomShapeMod.formType;
                unitModificatorsList.AddRange(randomShapeMod.modificator);
            }
        }

        ColorForm selectedColorForm = ColorForm.BLUE;

        if (modificatorsData.colorModificators != null && modificatorsData.colorModificators.Count > 0)
        {
            var randomColorMod = modificatorsData.colorModificators[Random.Range(0, modificatorsData.colorModificators.Count)];
            if (randomColorMod.modificator != null && randomColorMod.modificator.Count > 0)
            {
                selectedColorForm = randomColorMod.formType;
                unitModificatorsList.AddRange(randomColorMod.modificator);
            }
        }

        SizeForm selectedSizeForm = SizeForm.BIG;

        if (modificatorsData.sizeModificators != null && modificatorsData.sizeModificators.Count > 0)
        {
            var randomSizeMod = modificatorsData.sizeModificators[Random.Range(0, modificatorsData.sizeModificators.Count)];
            if (randomSizeMod.modificator != null && randomSizeMod.modificator.Count > 0)
            {
                selectedSizeForm = randomSizeMod.formType;
                unitModificatorsList.AddRange(randomSizeMod.modificator);
            }
        }

        // Получаем физические параметры из словарей
        Color unitColor = DataMapper.GetColor(selectedColorForm);
        PrimitiveType unitShape = DataMapper.GetPrimitiveType(selectedShapeForm);
        float unitSizeMultiplier = DataMapper.GetSizeMultiplier(selectedSizeForm);

        // Настраиваем юнит
        var decoratedUnit = new UnitDecorator(unit, poolType)
            .ApplySize(unitSizeMultiplier)
            .ApplyShape(unitShape)
            .ApplyColor(unitColor)
            .ApplyStats(unitModificatorsList);

        return decoratedUnit.Build();
    }

}
