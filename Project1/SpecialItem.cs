namespace ItemProject;

public class SpecialItem : Item
{
    public DateTime DiscountExpirationDate { get; set; }

    public SpecialItem(int itemId, string name, decimal price, DateTime discountExpirationDate)
        : base(itemId, name, price)
    {
        DiscountExpirationDate = discountExpirationDate;
    }

    public bool IsDiscountActive()
    {
        return DateTime.Now <= DiscountExpirationDate;
    }

    public override void ApplyDiscount(decimal discount)
    {
        if (!IsDiscountActive())
        {
            Console.WriteLine($"Скидка на \"{Name}\" истекла {DiscountExpirationDate:dd.MM.yyyy}, не применена.");
            return;
        }
        base.ApplyDiscount(discount);
        Console.WriteLine($"Скидка на \"{Name}\" применена. Действует до {DiscountExpirationDate:dd.MM.yyyy}.");
    }
}
