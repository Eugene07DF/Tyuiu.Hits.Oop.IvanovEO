namespace ItemProject;

public class PackageItem : Item
{
    public int QuantityPerPackage { get; set; }

    public PackageItem(int itemId, string name, decimal price, int quantityPerPackage)
        : base(itemId, name, price)
    {
        QuantityPerPackage = quantityPerPackage;
    }

    public override decimal CalculateDiscount()
    {
        decimal rate = QuantityPerPackage switch
        {
            >= 100 => 0.20m,
            >= 50 => 0.15m,
            >= 10 => 0.10m,
            _ => 0.05m
        };
        return Price * rate;
    }

    public decimal GetPricePerUnit()
    {
        return QuantityPerPackage > 0 ? Price / QuantityPerPackage : Price;
    }
}
