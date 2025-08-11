using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Repositories;

public class BalanceRepository : IBalanceRepository
{
    private readonly WarehouseDbContext _context;
    private readonly IMapper _mapper;

    public BalanceRepository(WarehouseDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<Balance>> GetAllAsync(List<string>? resourceNames = null,
        List<string>? unitsOfMeasureNames = null)
    {
        var query = _context.Balances
            .Include(b => b.Resource)
            .Include(b => b.UnitOfMeasure)
            .AsQueryable();

        if (resourceNames is { Count: > 0 })
        {
            query = query.Where(b => resourceNames.Contains(b.Resource.Name));
        }

        if (unitsOfMeasureNames is { Count: > 0 })
        {
            query = query.Where(b => unitsOfMeasureNames.Contains(b.UnitOfMeasure.Name));
        }

        var balances = await query.AsNoTracking().ToListAsync();

        return _mapper.Map<List<Balance>>(balances);
    }

    public async Task IncreaseAsync(long resourceId, long unitOfMeasureId, float quantity)
    {
        var existing = await _context.Balances
            .FirstOrDefaultAsync(b => b.ResourceId == resourceId && b.UnitOfMeasureId == unitOfMeasureId);

        if (existing == null)
        {
            await _context.Balances.AddAsync(new BalanceEntity
            {
                ResourceId = resourceId,
                UnitOfMeasureId = unitOfMeasureId,
                Quantity = quantity
            });
            return;
        }

        existing.Quantity += quantity;
        _context.Entry(existing).State = EntityState.Modified;
    }

    public async Task<bool> TryDecreaseAsync(long resourceId, long unitOfMeasureId, float quantity)
    {
        var existing = await _context.Balances
            .FirstOrDefaultAsync(b => b.ResourceId == resourceId 
                                      && b.UnitOfMeasureId == unitOfMeasureId);

        if (existing == null)
        {
            return false;
        }

        if (existing.Quantity < quantity)
        {
            return false;
        }

        existing.Quantity -= quantity;
        
        _context.Entry(existing).State = EntityState.Modified;
        
        return true;
    }
}