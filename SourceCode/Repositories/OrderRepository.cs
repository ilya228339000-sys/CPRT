using AutoPartsApp.Data;
using AutoPartsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsApp.Repositories;

public class OrderRepository : IRepository<Order>
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
        => await _context.Orders
            .Include(o => o.Supplier)
            .Include(o => o.Items)
                .ThenInclude(i => i.Part)
            .ToListAsync();

    public async Task<Order?> GetByIdAsync(int id)
        => await _context.Orders
            .Include(o => o.Supplier)
            .Include(o => o.Items)
                .ThenInclude(i => i.Part)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Order> AddAsync(Order entity)
    {
        _context.Orders.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Order entity)
    {
        _context.Orders.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order is not null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }
}
