public enum StatsType
{
    HP,
    SPEED,
    ATK,
    ATKSPD,
}

[System.Serializable]
public struct StatsModificatorElement
{
    public StatsType statsType;
    public int bonusAmount;
}