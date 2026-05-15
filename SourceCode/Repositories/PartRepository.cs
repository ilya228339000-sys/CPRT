using AutoPartsApp.Data;
using AutoPartsApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsApp.Repositories;

public class PartRepository : IRepository<Part>
{
    private readonly AppDbContext _context;

    public PartRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Part>> GetAllAsync()
        => await _context.Parts
            .Include(p => p.Supplier)
            .Include(p => p.Stock)
            .ToListAsync();

    public async Task<Part?> GetByIdAsync(int id)
        => await _context.Parts
            .Include(p => p.Supplier)
            .Include(p => p.Stock)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<Part> AddAsync(Part entity)
    {
        _context.Parts.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Part entity)
    {
        _context.Parts.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var part = await _context.Parts.FindAsync(id);
        if (part is not null)
        {
            _context.Parts.Remove(part);
            await _context.SaveChangesAsync();
        }
    }
}
