using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataMapper
{
    public static readonly Dictionary<ColorForm, Color> Colors = new Dictionary<ColorForm, Color>()
    {
        { ColorForm.BLUE, Color.blue },
        { ColorForm.GREEN, Color.green },
        { ColorForm.RED, Color.red }
    };

    public static readonly Dictionary<ShapeForm, PrimitiveType> Shapes = new Dictionary<ShapeForm, PrimitiveType>()
    {
        { ShapeForm.CUBE, PrimitiveType.Cube },
        { ShapeForm.SPHERE, PrimitiveType.Sphere }
    };

    public static readonly Dictionary<SizeForm, float> SizeMultiplier = new Dictionary<SizeForm, float>()
    {
        { SizeForm.BIG, 1.25f },
        { SizeForm.SMALL, 0.75f }
    };

    public static Color GetColor(ColorForm colorEnum)
    {
        if (Colors.TryGetValue(colorEnum, out var color))
            return color;
        return Color.white;
    }

    public static PrimitiveType GetPrimitiveType(ShapeForm shapeEnum)
    {
        if (Shapes.TryGetValue(shapeEnum, out var color))
            return color;
        return PrimitiveType.Cube;
    }

    public static float GetSizeMultiplier(SizeForm sizeEnum)
    {
        if (SizeMultiplier.TryGetValue(sizeEnum, out var color))
            return color;
        return 1f;
    }
}