using AutoMapper;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Repositories;

public class UnitOfMeasureRepository : IUnitOfMeasureRepository
{
    private readonly IMapper _mapper;
    private readonly WarehouseDbContext _context;

    public UnitOfMeasureRepository(IMapper mapper, WarehouseDbContext context)
    {
        _mapper = mapper;
        _context = context;
    }

    public async Task<List<UnitOfMeasure>> GetAllAsync(bool archived = false)
    {
        var query = _context.UnitOfMeasures.AsQueryable();

        query = archived
            ? query.Where(u => u.Status == UnitOfMeasureStatus.Archived)
            : query.Where(u => u.Status == UnitOfMeasureStatus.Active);

        return _mapper.Map<List<UnitOfMeasure>>(await query.AsNoTracking().ToListAsync());
    }

    public async Task<UnitOfMeasure?> GetByIdAsync(long id)
    {
        var entity = await _context.UnitOfMeasures
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id);
        
        return entity == null ? null : _mapper.Map<UnitOfMeasure>(entity);
    }

    public async Task<Result<UnitOfMeasure>> UpdateAsync(UnitOfMeasure unitOfMeasure)
    {
        var existing = await _context.UnitOfMeasures
            .FirstOrDefaultAsync(c => c.Id == unitOfMeasure.Id);

        if (existing == null)
            return Result.Failure<UnitOfMeasure>($"Unit of measure with id {unitOfMeasure.Id} not found");

        if (existing.Name != unitOfMeasure.Name)
        {
            var nameExists = await _context.UnitOfMeasures
                .AnyAsync(u => u.Name == unitOfMeasure.Name && u.Id != unitOfMeasure.Id);

            if (nameExists)
                return Result.Failure<UnitOfMeasure>($"Unit of measure with name {unitOfMeasure.Name} already exists");
        }

        existing.Name = unitOfMeasure.Name;
        existing.Status = unitOfMeasure.Status;

        return Result.Success(_mapper.Map<UnitOfMeasure>(existing));
    }

    public async Task<UnitOfMeasure> DeleteAsync(long id)
    {
        var existing = await _context.UnitOfMeasures
            .AsNoTracking()
            .FirstAsync(r => r.Id == id);

        _context.UnitOfMeasures.Remove(existing);

        return _mapper.Map<UnitOfMeasure>(existing);
    }

    public async Task AddAsync(UnitOfMeasure unitOfMeasure)
    {
        var entity = _mapper.Map<UnitOfMeasureEntity>(unitOfMeasure);
        await _context.UnitOfMeasures.AddAsync(entity);
    }

    public async Task<UnitOfMeasure?> GetByNameAsync(string name)
    {
        var unit = await _context.UnitOfMeasures
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Name == name);
        
        return unit == null ? null : _mapper.Map<UnitOfMeasure>(unit);
    }

    public async Task<bool> FindUsageByIdAsync(long id)
    {
        var entity = await _context.UnitOfMeasures
            .AsNoTracking()
            .Include(u => u.Shipments)
            .Include(u => u.Balances)
            .Include(u => u.Receipts)
            .FirstAsync(u => u.Id == id);
        
        return entity.Balances.Count != 0 ||  entity.Shipments.Count != 0 || entity.Receipts.Count != 0;
    }
}