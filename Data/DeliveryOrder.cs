using System.ComponentModel.DataAnnotations;

namespace DeliveryApp.Data;

public enum DeliveryType
{
    Courier,    // Курьерская доставка
    Express,    // Экспресс-доставка
    Pickup      // Самовывоз
}

public class DeliveryOrder
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Укажите получателя")]
    public string ReceiverName { get; set; } = string.Empty;

    [Range(0.1, 1000, ErrorMessage = "Вес должен быть от 0.1 до 1000 кг")]
    public double PackageWeight { get; set; } = 1.0;

    [Range(0, 1000000, ErrorMessage = "Объявленная ценность не может быть отрицательной")]
    public decimal DeclaredValue { get; set; }

    public bool IsFragile { get; set; }

    public DeliveryType Type { get; set; } = DeliveryType.Courier;

    [Required(ErrorMessage = "Укажите трек-номер")]
    public string TrackingNumber { get; set; } = string.Empty;

    public string Status { get; set; } = "Создан";

    public string Details { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; } = DateTime.Now;

    public DateTime? FinishDate { get; set; }

    public decimal CalculateTotalCost()
    {
        decimal baseCost = Type switch
        {
            DeliveryType.Pickup => 100m,
            DeliveryType.Courier => 300m,
            DeliveryType.Express => 500m,
            _ => 250m
        };

        if (Type == DeliveryType.Pickup)
            return baseCost;

        decimal weightFee = PackageWeight > 1.0 ? (decimal)(PackageWeight - 1.0) * 50m : 0m;

        if (Type == DeliveryType.Express)
        {
            decimal insurance = DeclaredValue * 0.05m;
            return baseCost + weightFee + 200m + insurance;
        }

        decimal fragileFee = IsFragile ? 100m : 0m;
        return baseCost + weightFee + fragileFee;
    }

    public string GetTypeDisplayName() => Type switch
    {
        DeliveryType.Courier => "Курьерская доставка",
        DeliveryType.Express => "Экспресс-доставка",
        DeliveryType.Pickup => "Самовывоз (ПВЗ)",
        _ => "Стандарт"
    };
}
