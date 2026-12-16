namespace ItemProject;

public class Item
{
    private int _itemId;
    private string _name;
    private decimal _price;

    public int ItemId
    {
        get => _itemId;
        set => _itemId = value;
    }

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Название не может быть пустым") : value;
    }

    public decimal Price
    {
        get => _price;
        protected set => _price = value < 0 ? throw new ArgumentException("Цена не может быть отрицательной") : value;
    }

    public Item(int itemId, string name, decimal price)
    {
        _itemId = itemId;
        _name = string.Empty;
        Name = name;
        Price = price;
    }

    public virtual string GetDetails()
    {
        return $"ID: {ItemId}, Название: {Name}, Цена: {Price:F2}";
    }

    public virtual decimal CalculateDiscount()
    {
        return Price * 0.05m;
    }

    public virtual void ApplyDiscount(decimal discount)
    {
        if (discount < 0 || discount > Price)
        {
            throw new ArgumentException("Некорректная скидка");
        }
        Price -= discount;
    }
}
