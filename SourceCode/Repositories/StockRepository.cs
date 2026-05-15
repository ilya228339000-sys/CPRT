using AutoPartsApp.Data;
using AutoPartsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsApp.Repositories;

public class StockRepository
{
    private readonly AppDbContext _context;

    public StockRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StockItem>> GetAllAsync()
        => await _context.Stock
            .Include(s => s.Part)
                .ThenInclude(p => p.Supplier)
            .OrderBy(s => s.Part.Name)
            .ToListAsync();

    public async Task UpdateQuantityAsync(int stockId, int newQuantity)
    {
        var item = await _context.Stock.FindAsync(stockId);
        if (item == null) return;
        item.Quantity = newQuantity;
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task UpdateLocationAsync(int stockId, string? location)
    {
        var item = await _context.Stock.FindAsync(stockId);
        if (item == null) return;
        item.Location = location;
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task AdjustQuantityAsync(int stockId, int delta)
    {
        var item = await _context.Stock.FindAsync(stockId);
        if (item == null) return;
        item.Quantity = Math.Max(0, item.Quantity + delta);
        item.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }
}
