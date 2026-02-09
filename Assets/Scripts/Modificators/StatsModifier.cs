using System.Collections;
using System.Collections.Generic;

public enum ColorForm { BLUE, GREEN, RED }

public enum ShapeForm { CUBE, SPHERE }

public enum SizeForm { BIG, SMALL }

[System.Serializable]
public abstract class StatsModifier<T>
{
    public T formType;
    public List<StatsModificatorElement> modificator;
}

[System.Serializable]
public class ColorModificator : StatsModifier<ColorForm> { }

[System.Serializable]
public class ShapeModificator : StatsModifier<ShapeForm> { }

[System.Serializable]
public class SizeModificator : StatsModifier<SizeForm> { }