using DeliveryApp.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Data.Services;

public class SqliteDataService(ApplicationDbContext context) : IDataService
{
    public async Task<IEnumerable<DeliveryOrder>> GetAllAsync()
    {
        return await context.DeliveryOrders.OrderByDescending(o => o.Id).ToListAsync();
    }

    public async Task<DeliveryOrder?> GetOrderAsync(int id)
    {
        return await context.DeliveryOrders.FindAsync(id);
    }

    public async Task SaveAsync(DeliveryOrder item)
    {
        if (item.Id == 0)
        {
            item.CreatedDate = DateTime.Now;
            await context.DeliveryOrders.AddAsync(item);
        }
        else
        {
            context.DeliveryOrders.Update(item);
        }
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var order = await context.DeliveryOrders.FindAsync(id);
        if (order != null)
        {
            context.DeliveryOrders.Remove(order);
            await context.SaveChangesAsync();
        }
    }

    public async Task UpdateStatusAsync(int id, string newStatus)
    {
        var order = await context.DeliveryOrders.FindAsync(id);
        if (order != null)
        {
            order.Status = newStatus;
            if (newStatus == "Доставлен" && order.FinishDate == null)
            {
                order.FinishDate = DateTime.Now;
            }
            await context.SaveChangesAsync();
        }
    }
}
