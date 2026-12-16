namespace DeliveryApp.Data.Interfaces;

public interface IDataService
{
    Task<IEnumerable<DeliveryOrder>> GetAllAsync();
    Task<DeliveryOrder?> GetOrderAsync(int id);
    Task SaveAsync(DeliveryOrder item);
    Task DeleteAsync(int id);
    Task UpdateStatusAsync(int id, string newStatus);
}
