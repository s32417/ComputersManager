using ComputersManager.Data;
using ComputersManager.DTOs;
using ComputersManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputersManager.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PcResponseDto>> GetAllAsync()
    {
        return await _context.PCs
            .Select(p => new PcResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
    }

    public async Task<PcDetailDto?> GetByIdWithComponentsAsync(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Type)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pc is null)
            return null;

        return new PcDetailDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(pcComp => new PcComponentDto
            {
                Amount = pcComp.Amount,
                Component = new ComponentDto
                {
                    Code = pcComp.Component.Code,
                    Name = pcComp.Component.Name,
                    Description = pcComp.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pcComp.Component.Manufacturer.Id,
                        Abbreviation = pcComp.Component.Manufacturer.Abbreviation,
                        FullName = pcComp.Component.Manufacturer.FullName,
                        FoundationDate = pcComp.Component.Manufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = pcComp.Component.Type.Id,
                        Abbreviation = pcComp.Component.Type.Abbreviation,
                        Name = pcComp.Component.Type.Name
                    }
                }
            })
        };
    }

    public async Task<PcResponseDto> CreateAsync(PcRequestDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<PcResponseDto?> UpdateAsync(int id, PcRequestDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null)
            return null;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();

        return new PcResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc is null)
            return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}
