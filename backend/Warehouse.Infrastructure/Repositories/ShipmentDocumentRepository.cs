using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Repositories;

public class ShipmentDocumentRepository : IShipmentDocumentRepository
{
    private readonly WarehouseDbContext _context;
    private readonly IMapper _mapper;

    public ShipmentDocumentRepository(WarehouseDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ShipmentDocument?> GetByIdAsync(long id)
    {
        var entity = await _context.ShipmentDocuments
            .Include(s => s.Client)
            .Include(s => s.ShipmentResources)
            .ThenInclude(r => r.Resource)
            .Include(s => s.ShipmentResources)
            .ThenInclude(r => r.UnitOfMeasure)
            .FirstOrDefaultAsync(s => s.Id == id);

        return entity == null ? null : _mapper.Map<ShipmentDocument>(entity);
    }

    public async Task<ShipmentDocument?> GetByNumberAsync(string number)
    {
        var entity = await _context.ShipmentDocuments
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Number == number);

        return entity == null ? null : _mapper.Map<ShipmentDocument>(entity);
    }

    public async Task<ShipmentDocument?> GetWithResourcesByNumberAsync(string number)
    {
        var entity = await _context.ShipmentDocuments
            .Include(s => s.Client)
            .Include(s => s.ShipmentResources)
            .ThenInclude(r => r.Resource)
            .Include(s => s.ShipmentResources)
            .ThenInclude(r => r.UnitOfMeasure)
            .FirstOrDefaultAsync(s => s.Number == number);

        return entity == null ? null : _mapper.Map<ShipmentDocument>(entity);
    }

    public async Task UpdateAsync(ShipmentDocument shipmentDocument)
    {
        var entity = await _context.ShipmentDocuments.FirstAsync(d => d.Id == shipmentDocument.Id);

        var existingResources = _context.ShipmentResources
            .Where(r => r.ShipmentDocumentId == entity.Id);

        _context.ShipmentResources.RemoveRange(existingResources);

        var client = await _context.Clients.FirstAsync(c => c.Name == shipmentDocument.Client.Name);

        entity.Number = shipmentDocument.Number;
        entity.Date = shipmentDocument.Date;
        entity.Client = client;
        entity.ShipmentResources = _mapper.Map<List<ShipmentResourceEntity>>(shipmentDocument.Resources);

        _context.Entry(entity).State = EntityState.Modified;
    }

    public async Task AddAsync(ShipmentDocument shipmentDocument)
    {
        var entity = _mapper.Map<ShipmentDocumentEntity>(shipmentDocument);
        await _context.ShipmentDocuments.AddAsync(entity);
    }

    public async Task SetStatusAsync(string number, ShipmentStatus status)
    {
        var entity = await _context.ShipmentDocuments.FirstAsync(s => s.Number == number);
        entity.Status = status;
    }

    public async Task RemoveAsync(long id)
    {
        _context.ShipmentDocuments.Remove(
            await _context.ShipmentDocuments.FirstAsync(s => s.Id == id));
    }

    public async Task<List<ShipmentDocument>> GetAllAsync(DateTime? fromDate = null, DateTime? toDate = null,
        List<string>? numbers = null, List<string>? clientNames = null, List<string>? resourceNames = null,
        List<string>? unitOfMeasureNames = null)
    {
        var query = _context.ShipmentDocuments
            .Include(d => d.ShipmentResources)
            .ThenInclude(r => r.Resource)
            .Include(d => d.ShipmentResources)
            .ThenInclude(r => r.UnitOfMeasure)
            .Include(d => d.Client)
            .AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(d => d.Date >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(d => d.Date <= toDate.Value);
        if (numbers is { Count: > 0 })
            query = query.Where(d => numbers.Contains(d.Number));
        if (clientNames is { Count: > 0 })
            query = query.Where(d => clientNames.Contains(d.Client.Name));
        if (resourceNames is { Count: > 0 })
            query = query.Where(d =>
                d.ShipmentResources.Any(r => resourceNames.Contains(r.Resource.Name)));
        if (unitOfMeasureNames is { Count: > 0 })
            query = query.Where(d =>
                d.ShipmentResources.Any(r => unitOfMeasureNames.Contains(r.UnitOfMeasure.Name)));

        var entities = await query.AsNoTracking().ToListAsync();
        return _mapper.Map<List<ShipmentDocument>>(entities);
    }
}