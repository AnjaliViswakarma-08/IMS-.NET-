using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;

namespace IMS.Repositories;

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Order>> GetAllAsync(CancellationToken cancellationToken) =>
        _dbContext.Orders
            .AsNoTracking()
            .Include(order => order.User)
            .Include(order => order.OrderItems)
            .ThenInclude(orderItem => orderItem.Product)
            .OrderByDescending(order => order.OrderDate)
            .ToListAsync(cancellationToken);

    public Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken) =>
        _dbContext.Orders.AsNoTracking().FirstOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);

    public Task<Order?> GetByIdWithItemsAsync(int orderId, CancellationToken cancellationToken) =>
        _dbContext.Orders
            .Include(order => order.User)
            .Include(order => order.OrderItems)
            .ThenInclude(orderItem => orderItem.Product)
            .FirstOrDefaultAsync(order => order.OrderId == orderId, cancellationToken);

    public Task AddAsync(Order order, CancellationToken cancellationToken) => _dbContext.Orders.AddAsync(order, cancellationToken).AsTask();

    public void Update(Order order) => _dbContext.Orders.Update(order);

    public void Remove(Order order) => _dbContext.Orders.Remove(order);
}
