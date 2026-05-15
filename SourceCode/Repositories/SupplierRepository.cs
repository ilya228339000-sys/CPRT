using AutoPartsApp.Data;
using AutoPartsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsApp.Repositories;

public class SupplierRepository : IRepository<Supplier>
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Supplier>> GetAllAsync()
        => await _context.Suppliers.ToListAsync();

    public async Task<Supplier?> GetByIdAsync(int id)
        => await _context.Suppliers.FindAsync(id);

    public async Task<Supplier> AddAsync(Supplier entity)
    {
        _context.Suppliers.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Supplier entity)
    {
        _context.Suppliers.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is not null)
        {
            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
        }
    }
}
