namespace ItemProject;

public class SingleItem : Item
{
    public string UnitMeasure { get; set; }

    public SingleItem(int itemId, string name, decimal price, string unitMeasure)
        : base(itemId, name, price)
    {
        UnitMeasure = unitMeasure;
    }

    public override string GetDetails()
    {
        return $"{base.GetDetails()}, Единица измерения: {UnitMeasure}";
    }

    public decimal GetPricePerUnits(int count)
    {
        return Price * count;
    }
}
