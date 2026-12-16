using ItemProject;

var items = new List<Item>
{
    new SingleItem(1, "Молоко", 450m, "литр"),
    new SingleItem(2, "Яблоки", 900m, "кг"),
    new PackageItem(3, "Карандаши", 1500m, 12),
    new PackageItem(4, "Бумага А4", 8000m, 500),
    new SpecialItem(5, "Наушники", 20000m, DateTime.Now.AddDays(10)),
    new SpecialItem(6, "Клавиатура", 15000m, DateTime.Now.AddDays(-3))
};

Console.WriteLine("=== Информация о товарах ===");
foreach (var item in items)
{
    Console.WriteLine(item.GetDetails());
}

Console.WriteLine();
Console.WriteLine("=== Расчет скидок ===");
foreach (var item in items)
{
    Console.WriteLine($"{item.Name}: скидка {item.CalculateDiscount():F2}");
}

Console.WriteLine();
Console.WriteLine("=== Применение скидок ===");
foreach (var item in items)
{
    decimal discount = item.CalculateDiscount();
    item.ApplyDiscount(discount);
    Console.WriteLine($"{item.Name}: новая цена {item.Price:F2}");
}

Console.WriteLine();
Console.WriteLine("=== Дополнительные методы ===");
if (items[0] is SingleItem single)
{
    Console.WriteLine($"{single.Name} x3 = {single.GetPricePerUnits(3):F2}");
}
if (items[2] is PackageItem package)
{
    Console.WriteLine($"{package.Name}: цена за штуку {package.GetPricePerUnit():F2}");
}
