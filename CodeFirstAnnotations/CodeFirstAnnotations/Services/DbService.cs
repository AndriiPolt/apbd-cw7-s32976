using CodeFirstAnnotations.Data;
using CodeFirstAnnotations.DTOs;
using CodeFirstAnnotations.Entities;
using CodeFirstAnnotations.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstAnnotations.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _context;

    public DbService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<GetPcDto>> GetPcsAsync()
    {
        return await _context.PCs
            .Select(pc => new GetPcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();
    }

    public async Task<IEnumerable<GetPcComponentsDto>> GetPcComponentsAsync(int id)
    {
        var pcExists = await _context.PCs.AnyAsync(pc => pc.Id == id);

        if (!pcExists)
        {
            throw new NotFoundException($"PC with id {id} was not found");
        }

        return await _context.PCComponents
            .Where(pcComponent => pcComponent.PCId == id)
            .Select(pcComponent => new GetPcComponentsDto
            {
                ComponentName = pcComponent.Component.Name,
                ComponentType = pcComponent.Component.ComponentType.Name,
                Manufacturer = pcComponent.Component.ComponentManufacturer.FullName,
                Amount = pcComponent.Amount
            })
            .ToListAsync();
    }

    public async Task<GetPcDto> CreatePcAsync(CreatePcDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        await _context.PCs.AddAsync(pc);
        await _context.SaveChangesAsync();

        return new GetPcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePcAsync(int id, UpdatePcDto dto)
    {
        var pc = await _context.PCs.FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
        {
            throw new NotFoundException($"PC with id {id} was not found");
        }

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
    }

    public async Task DeletePcAsync(int id)
    {
        var pc = await _context.PCs
            .Include(pc => pc.PCComponents)
            .FirstOrDefaultAsync(pc => pc.Id == id);

        if (pc is null)
        {
            throw new NotFoundException($"PC with id {id} was not found");
        }

        _context.PCComponents.RemoveRange(pc.PCComponents);
        _context.PCs.Remove(pc);

        await _context.SaveChangesAsync();
    }
}